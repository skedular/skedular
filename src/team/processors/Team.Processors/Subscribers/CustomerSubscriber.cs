using Api.Shared.Clients.Events.Skedular.Customer.V1;
using Enterprise.Shared.Messaging;
using Team.Processors.Mappers;
using Team.Shared.Publishers;
using Team.Shared.Repositories;
using Team.Shared.Services.Cache;
using Customer = Team.Shared.Models.Customer;
using Identity = Team.Shared.Database.Entities.Identity;
using Type = Api.Shared.Clients.Events.Skedular.Customer.V1.Type;

namespace Team.Processors.Subscribers;

public class CustomerSubscriber(
    ILogger<CustomerSubscriber> logger,
    IEventMapper eventMapper,
    IRepositoryFactory repositoryFactory,
    ICachedCustomerService cachedCustomerService,
    ICustomerReadinessPublisher customerReadinessPublisher)
    : IEventSubscriber<Key, Event>
{
    public async Task<EventSubscriberResult> HandleAsync(EventContext eventContext, Key key, Event @event, CancellationToken cancellationToken)
    {
        switch (@event.Metadata.Type)
        {
            case Type.CustomerUpserted:
                {
                    var customer = eventMapper.MapTo(@event);
                    var existingCustomer = await repositoryFactory.CustomerRepository.UpsertNakedAsync(customer.Id, cancellationToken);
                    if (existingCustomer.EventRaisedAt > customer.EventRaisedAt)
                    {
                        logger.LogInformation("Ignoring Customer event. Event timestamp is older that what is already processed.");

                        return EventSubscriberResults.Success;
                    }

                    await HandleCustomerUpsertedEventAsync(customer, existingCustomer, cancellationToken);
                    logger.LogInformation("Customer upsert event processed for customer {CustomerId}", customer.Id);
                    await customerReadinessPublisher.PublishProvisionedAsync(customer.Id, @event.Metadata.CorrelationId, cancellationToken);
                }
                break;

            case Type.CustomerDeleted:
                {
                    var customer = eventMapper.MapTo(@event);
                    var existingCustomer = await repositoryFactory.CustomerRepository.GetByIdAsync(customer.Id, cancellationToken);
                    if (existingCustomer is not null && existingCustomer.EventRaisedAt > customer.EventRaisedAt)
                    {
                        logger.LogInformation("Ignoring Customer event. Event timestamp is older that what is already processed.");

                        return EventSubscriberResults.Success;
                    }

                    if (existingCustomer is null)
                    {
                        logger.LogInformation("Customer delete event skipped because customer {CustomerId} does not exist", customer.Id);
                        return EventSubscriberResults.Success;
                    }

                    await HandleCustomerDeletedEventAsync(existingCustomer, cancellationToken);
                    logger.LogInformation("Customer delete event processed for customer {CustomerId}", customer.Id);
                }
                break;
        }

        return EventSubscriberResults.Success;
    }

    private async Task HandleCustomerUpsertedEventAsync(
        Customer customer,
        Shared.Database.Entities.Customer existingCustomer,
        CancellationToken cancellationToken)
    {
        var removedIdentityIds = existingCustomer.Identities
            .Where(identity => customer.Identities.All(item => item.Id != identity.Id))
            .Select(identity => identity.Id)
            .ToArray();
        var removedApiKeyPublicIds = existingCustomer.Identities
            .Where(identity => identity.ApiKeyCredential is not null &&
                               customer.Identities.All(item => item.Id != identity.Id || item.ApiKeyCredential is null))
            .Select(identity => identity.ApiKeyCredential!.PublicKeyId)
            .ToArray();
        _ = RebuildIdentities(customer, existingCustomer);
        existingCustomer =
            repositoryFactory.CustomerRepository.Update(eventMapper.MergeToEntity(customer, existingCustomer, existingCustomer.Identities));

        await LinkInvitationsToNewCustomerAsync(existingCustomer, cancellationToken);
        await repositoryFactory.UnitOfWork.SaveChangesAsync(cancellationToken);

        await cachedCustomerService.RemoveAsync([existingCustomer], cancellationToken);
        foreach (var removedIdentityId in removedIdentityIds)
        {
            await cachedCustomerService.RemoveByVerifiableTokenAsync(removedIdentityId, cancellationToken);
        }

        foreach (var publicKeyId in removedApiKeyPublicIds)
        {
            await cachedCustomerService.RemoveApiKeyCredentialAsync(publicKeyId, cancellationToken);
        }
    }

    private async Task HandleCustomerDeletedEventAsync(Shared.Database.Entities.Customer existingCustomer, CancellationToken cancellationToken)
    {
        existingCustomer = repositoryFactory.CustomerRepository.Remove(existingCustomer);
        await repositoryFactory.UnitOfWork.SaveChangesAsync(cancellationToken);

        await cachedCustomerService.RemoveAsync([existingCustomer], cancellationToken);
    }

    private Shared.Database.Entities.Customer RebuildIdentities(Customer customer, Shared.Database.Entities.Customer existingCustomer)
    {
        var itemsToRemove = existingCustomer.Identities.Where(identity => customer.Identities.All(item => item.Id != identity.Id)).ToList();
        var credentialsToRemove = itemsToRemove
            .Where(identity => identity.ApiKeyCredential is not null)
            .Select(identity => identity.ApiKeyCredential!)
            .ToList();
        repositoryFactory.ApiKeyCredentialRepository.RemoveRange(credentialsToRemove);

        var updatedItems = new List<Identity>();
        foreach (var identity in existingCustomer.Identities.Where(identity => customer.Identities.Any(item => item.Id == identity.Id)))
        {
            var existingCredential = identity.ApiKeyCredential;
            var source = customer.Identities.First(item => item.Id == identity.Id);
            var mergedIdentity = eventMapper.MergeToEntity(source, identity, existingCustomer);
            if (mergedIdentity.ApiKeyCredential is null)
            {
                if (existingCredential is not null)
                {
                    repositoryFactory.ApiKeyCredentialRepository.RemoveRange([existingCredential]);
                }
            }
            else if (existingCredential is null)
            {
                repositoryFactory.ApiKeyCredentialRepository.Add(mergedIdentity.ApiKeyCredential);
            }
            else
            {
                repositoryFactory.ApiKeyCredentialRepository.Update(mergedIdentity.ApiKeyCredential);
            }

            updatedItems.Add(repositoryFactory.IdentityRepository.Update(mergedIdentity));
        }

        var addedItems = new List<Identity>();
        foreach (var identity in customer.Identities.Where(identity => existingCustomer.Identities.All(item => item.Id != identity.Id)))
        {
            var addedIdentity = repositoryFactory.IdentityRepository.Add(eventMapper.MapToEntity(identity, existingCustomer));
            if (addedIdentity.ApiKeyCredential is not null)
            {
                repositoryFactory.ApiKeyCredentialRepository.Add(addedIdentity.ApiKeyCredential);
            }

            addedItems.Add(addedIdentity);
        }

        repositoryFactory.IdentityRepository.RemoveRange(itemsToRemove);
        existingCustomer.Identities = [.. addedItems, .. updatedItems];

        return existingCustomer;
    }

    private async Task LinkInvitationsToNewCustomerAsync(Shared.Database.Entities.Customer customer, CancellationToken cancellationToken)
    {
        // Step 1: get all pending invitations that don't have an invitee yet
        var emails = customer.Identities.Where(item => !string.IsNullOrWhiteSpace(item.Email)).Select(item => item.Email!).ToList();
        var pendingInvitations = await repositoryFactory.JoinInvitationRepository.GetPendingInvitationsWithoutInviteeMatchingEmailsAsync(
            emails,
            cancellationToken);
        if (pendingInvitations.Count == 0)
        {
            return;
        }

        // Step 2: Link the matched invitations to the customer
        foreach (var invitation in pendingInvitations)
        {
            invitation.Invitee = customer;
            repositoryFactory.JoinInvitationRepository.Update(invitation);
        }
    }
}
