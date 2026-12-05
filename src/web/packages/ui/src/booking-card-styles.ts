import type { SxProps, Theme } from '@mui/material/styles';

/** Shared presentation for booking summaries across Skedular applications. */
export const bookingCardSx: SxProps<Theme> = {
  position: 'relative',
  width: '100%',
  cursor: 'pointer',
  height: '100%',
  borderRadius: 3,
  border: 1,
  borderColor: 'divider',
  backgroundColor: 'background.paper',
  boxShadow: (theme) => (theme.palette.mode === 'light' ? '0 4px 18px rgba(15, 23, 42, 0.06)' : 'none'),
  transition: 'box-shadow 160ms ease, border-color 160ms ease',
  '&:hover': {
    boxShadow: (theme) => (theme.palette.mode === 'light' ? '0 10px 28px rgba(15, 23, 42, 0.11)' : theme.shadows[3]),
  },
};
