using HotChocolate.Types;

namespace Api.Shared.Services.Models;

/// <summary>GraphQL descriptions for the system day-of-week enum used by product pricing.</summary>
public sealed class DayOfWeekGraphType : EnumType<DayOfWeek>
{
    protected override void Configure(IEnumTypeDescriptor<DayOfWeek> descriptor)
    {
        descriptor.Name("DayOfWeek");
        descriptor.Description("Days of the week on which a product pricing option can be available.");
        descriptor.Value(DayOfWeek.Sunday).Description("Sunday.");
        descriptor.Value(DayOfWeek.Monday).Description("Monday.");
        descriptor.Value(DayOfWeek.Tuesday).Description("Tuesday.");
        descriptor.Value(DayOfWeek.Wednesday).Description("Wednesday.");
        descriptor.Value(DayOfWeek.Thursday).Description("Thursday.");
        descriptor.Value(DayOfWeek.Friday).Description("Friday.");
        descriptor.Value(DayOfWeek.Saturday).Description("Saturday.");
    }
}
