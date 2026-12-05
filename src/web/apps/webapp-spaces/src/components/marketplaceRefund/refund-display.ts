const formatNumber = (amount: number, minimumFractionDigits: number) => new Intl.NumberFormat('en-NZ', { maximumFractionDigits: 2, minimumFractionDigits }).format(amount);

const formatCurrencyPrefix = (currencyLabel?: string | null) => {
  const label = currencyLabel?.trim();
  if (!label || label === 'N/A') return null;

  const match = /^([A-Za-z]{3})(?:\s*-\s*(.+))?$/.exec(label);
  if (!match) return label;

  return match[1].toUpperCase();
};

const formatCurrencyAmount = (amount: number, currencyLabel?: string | null, minimumFractionDigits = 2) => {
  const prefix = formatCurrencyPrefix(currencyLabel);
  const formattedAmount = formatNumber(amount, minimumFractionDigits);
  return prefix ? `${prefix} ${formattedAmount}` : `${formattedAmount} (currency unavailable)`;
};

export const formatAmount = (amount: number | null | undefined, currencyToDisplay?: string | null) => {
  if (amount == null) return null;
  return formatCurrencyAmount(amount, currencyToDisplay);
};

export const hasDisplayCurrency = (_currencyType?: string | null, currencyToDisplay?: string | null) => formatCurrencyPrefix(currencyToDisplay) !== null;

export const formatRefundAmount = (amount?: number | null, currencyType?: string | null, currencyToDisplay?: string | null) => {
  if (amount == null) return null;
  return formatCurrencyAmount(amount, currencyToDisplay?.trim() ? currencyToDisplay : currencyType);
};
