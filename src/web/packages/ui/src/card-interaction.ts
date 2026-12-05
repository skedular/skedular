import type { MouseEvent } from 'react';

/** Navigate from the non-interactive part of a card without interfering with controls or text selection. */
export const shouldNavigateCard = (event: MouseEvent<HTMLElement>): boolean => {
  const target = event.target;
  return (
    !event.defaultPrevented &&
    event.button === 0 &&
    !event.metaKey &&
    !event.ctrlKey &&
    !event.shiftKey &&
    !event.altKey &&
    target instanceof Element &&
    event.currentTarget.contains(target) &&
    !target.closest('a, button, input, textarea, select, [role="button"], [contenteditable="true"]') &&
    !window.getSelection()?.toString()
  );
};
