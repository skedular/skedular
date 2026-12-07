'use client';

import { useState } from 'react';
import Alert from '@mui/material/Alert';
import Box from '@mui/material/Box';
import Button from '@mui/material/Button';
import Dialog from '@mui/material/Dialog';
import DialogActions from '@mui/material/DialogActions';
import DialogContent from '@mui/material/DialogContent';
import DialogTitle from '@mui/material/DialogTitle';
import Divider from '@mui/material/Divider';
import IconButton from '@mui/material/IconButton';
import Stack from '@mui/material/Stack';
import TextField from '@mui/material/TextField';
import { DateTimePicker } from '@mui/x-date-pickers/DateTimePicker';
import ContentCopyIcon from '@mui/icons-material/ContentCopy';
import { BodyIconTypography, LeadIconTypography, SmallIconTypography } from '@skedular/ui';
import type { Dayjs } from 'dayjs';

export type CustomerApiKeyItem = {
  id: string;
  label: string;
  createdAt: string;
  expiresAt: string | null;
  revokedAt: string | null;
};

type Props = {
  keys: CustomerApiKeyItem[];
  onCreate: (label: string, expiresAt: string | null) => Promise<{ key: CustomerApiKeyItem; secret: string }>;
  onRevoke: (id: string) => Promise<CustomerApiKeyItem>;
};

const formatDate = (value: string | null) => (value ? new Date(value).toLocaleString() : 'Never');

export const CustomerApiKeys = ({ keys, onCreate, onRevoke }: Props) => {
  const [label, setLabel] = useState('');
  const [expiresAt, setExpiresAt] = useState<Dayjs | null>(null);
  const [createdSecret, setCreatedSecret] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);

  const createKey = async () => {
    setBusy(true);
    setError(null);
    try {
      const result = await onCreate(label.trim(), expiresAt?.toISOString() ?? null);
      setCreatedSecret(result.secret);
      setLabel('');
      setExpiresAt(null);
    } catch {
      setError('The API key could not be created. Try again.');
    } finally {
      setBusy(false);
    }
  };

  const revokeKey = async (id: string) => {
    setBusy(true);
    setError(null);
    try {
      await onRevoke(id);
    } catch {
      setError('The API key could not be revoked. Try again.');
    } finally {
      setBusy(false);
    }
  };

  const closeSecret = () => setCreatedSecret(null);

  return (
    <Box
      sx={{
        maxWidth: 1200,
        width: '100%',
        borderRadius: 4,
        border: 1,
        borderColor: 'divider',
        bgcolor: 'background.paper',
        p: { xs: 2, md: 3 },
      }}
    >
      <Stack spacing={2}>
        <Box>
          <LeadIconTypography label="API keys" />
          <SmallIconTypography label="API keys identify your customer account and use the same permissions as your account." />
        </Box>
        <Divider />
        {error && <Alert severity="error">{error}</Alert>}
        <Box
          sx={{
            display: 'flex',
            flexDirection: { xs: 'column', sm: 'row' },
            alignItems: { sm: 'flex-end' },
            gap: 2,
          }}
        >
          <TextField label="Key label" value={label} onChange={(event) => setLabel(event.target.value)} slotProps={{ htmlInput: { maxLength: 100 } }} fullWidth />
          <DateTimePicker label="Expires at (optional)" value={expiresAt} onChange={setExpiresAt} format="MMM D, YYYY h:mm A" slotProps={{ textField: { fullWidth: true } }} />
          <Button variant="contained" onClick={createKey} disabled={busy || !label.trim()} sx={{ minWidth: 130 }}>
            Create key
          </Button>
        </Box>
        <Stack spacing={1}>
          {keys.length === 0 ? (
            <BodyIconTypography label="You have no API keys." />
          ) : (
            keys.map((key) => (
              <Box
                key={key.id}
                sx={{
                  display: 'flex',
                  flexDirection: { xs: 'column', sm: 'row' },
                  alignItems: { sm: 'center' },
                  gap: 1,
                  py: 1,
                }}
              >
                <Box sx={{ flexGrow: 1 }}>
                  <BodyIconTypography label={key.label} />
                  <SmallIconTypography
                    label={`Created ${formatDate(key.createdAt)} · Expires ${formatDate(key.expiresAt)}${key.revokedAt ? ` · Revoked ${formatDate(key.revokedAt)}` : ''}`}
                  />
                </Box>
                {!key.revokedAt && (
                  <Button color="error" disabled={busy} onClick={() => void revokeKey(key.id)}>
                    Revoke
                  </Button>
                )}
              </Box>
            ))
          )}
        </Stack>
      </Stack>
      <Dialog open={createdSecret !== null} onClose={closeSecret} fullWidth maxWidth="sm">
        <DialogTitle>Copy your API key</DialogTitle>
        <DialogContent>
          <Stack spacing={2}>
            <Alert severity="warning">This key is shown once. Copy it now and store it securely.</Alert>
            <TextField
              label="API key"
              value={createdSecret ?? ''}
              fullWidth
              slotProps={{
                input: {
                  readOnly: true,
                  endAdornment: (
                    <IconButton aria-label="Copy API key" onClick={() => createdSecret && void navigator.clipboard.writeText(createdSecret)}>
                      <ContentCopyIcon />
                    </IconButton>
                  ),
                },
              }}
            />
          </Stack>
        </DialogContent>
        <DialogActions>
          <Button onClick={closeSecret}>Done</Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
};
