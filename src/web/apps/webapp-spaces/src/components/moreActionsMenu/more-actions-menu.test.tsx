import { act, fireEvent, render, screen } from '@testing-library/react';
import { describe, expect, it, vi } from 'vitest';
import MoreActionsMenu, { MoreActionsMenuOptionType } from './more-actions-menu';

describe('MoreActionsMenu', () => {
  it('keeps navigation links intact when selected', async () => {
    vi.useFakeTimers();
    const onMenuItemClick = vi.fn();
    const anchor = document.createElement('button');
    document.body.appendChild(anchor);
    render(
      <MoreActionsMenu
        anchorEl={anchor}
        open
        onMenuItemClick={onMenuItemClick}
        options={[{ id: MoreActionsMenuOptionType.ViewInvoice, label: 'View invoice', href: '/invoice.pdf', newTab: true }]}
      />,
    );
    const link = screen.getByRole('menuitem', { name: 'View invoice' });
    expect(link).toHaveAttribute('href', '/invoice.pdf');
    expect(link).toHaveAttribute('target', '_blank');
    expect(link).toHaveAttribute('rel', 'noopener noreferrer');
    fireEvent.click(link);
    expect(onMenuItemClick).not.toHaveBeenCalled();
    await act(async () => {
      vi.advanceTimersByTime(0);
    });
    expect(onMenuItemClick).toHaveBeenCalledWith(MoreActionsMenuOptionType.ViewInvoice);
    vi.useRealTimers();
    anchor.remove();
  });
});
