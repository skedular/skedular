export const getMarketplaceBookingDetailsHeading = (isCancelled: boolean, paymentStatusType: string) => {
  if (isCancelled) {
    return 'Booking cancelled';
  }

  return paymentStatusType === 'CONFIRMED' || paymentStatusType === 'NO_PAYMENT_REQUIRED' ? 'Your booking is confirmed' : 'Booking details';
};
