import { describe, test, expect } from 'vitest';
import { fireEvent } from '@testing-library/dom';
import sidebarToggle from './sidebar-toggle.mjs';

describe('sidebar-toggle', () => {
  const templateHtml = `
    <div class="root">
      <button class="sidebar-toggle"></button>

      <aside class="sidebar" aria-label="Sidebar">
          <button class="sidebar-close"></button>
      </aside>
    </div>
  `;

  test('should toggle sidebar open and closed', () => {
    document.body.innerHTML = templateHtml;

    sidebarToggle();

    const sidebar = document.querySelector('.sidebar');
    expect(sidebar.classList).not.toContain('open');

    const toggleButton = document.querySelector('.sidebar-toggle');
    fireEvent.click(toggleButton);
    expect(sidebar.classList).toContain('open');

    const closeButton = document.querySelector('.sidebar-close');
    fireEvent.click(closeButton);
    expect(sidebar.classList).not.toContain('open');
  });
});
