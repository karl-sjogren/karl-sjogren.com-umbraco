import { beforeEach, describe, expect, test, vi } from 'vitest';
import { waitFor } from '@testing-library/dom';

const mermaidMocks = vi.hoisted(() => ({
  initialize: vi.fn(),
  render: vi.fn()
}));

vi.mock('mermaid', () => ({
  default: mermaidMocks
}));

/** @type {(rootElement?: HTMLElement) => Promise<void>} */
let mermaidBlock;

describe('mermaid-block', () => {
  beforeEach(async() => {
    // Mermaid is cached at module level, so each test needs a fresh module
    vi.resetModules();
    mermaidBlock = (await import('./mermaid-block.mjs')).default;

    document.body.innerHTML = '';
    mermaidMocks.initialize.mockClear();
    mermaidMocks.render.mockReset();
  });

  test('should not initialize mermaid when there are no mermaid blocks', async() => {
    await mermaidBlock();

    expect(mermaidMocks.initialize).not.toHaveBeenCalled();
  });

  test('should initialize mermaid once with the default theme', async() => {
    document.body.innerHTML = `
      <div class="mermaid-block-container">
        <div class="mermaid-block-content">graph TD; A--&gt;B;</div>
      </div>
    `;
    mermaidMocks.render.mockResolvedValue({ svg: '<svg></svg>' });

    await mermaidBlock();
    await mermaidBlock();

    expect(mermaidMocks.initialize).toHaveBeenCalledOnce();
    expect(mermaidMocks.initialize).toHaveBeenCalledWith({ theme: 'default' });
  });

  test('should render mermaid blocks and replace their content with SVG', async() => {
    document.body.innerHTML = `
      <div class="mermaid-block-container">
        <div class="mermaid-block-content">graph TD; A--&gt;B;</div>
      </div>
    `;
    mermaidMocks.render.mockResolvedValue({ svg: '<svg><text>Rendered</text></svg>' });

    await mermaidBlock();

    expect(mermaidMocks.render).toHaveBeenCalledWith('', 'graph TD; A-->B;');
    const content = document.querySelector('.mermaid-block-content');
    await waitFor(() => {
      expect(content.querySelector('svg')).not.toBeNull();
    });
  });

  test('should only render blocks within the provided root element', async() => {
    document.body.innerHTML = `
      <div id="root">
        <div class="mermaid-block-container">
          <div class="mermaid-block-content">graph TD; A--&gt;B;</div>
        </div>
      </div>
      <div class="mermaid-block-container">
        <div class="mermaid-block-content">graph TD; C--&gt;D;</div>
      </div>
    `;
    mermaidMocks.render.mockResolvedValue({ svg: '<svg></svg>' });

    await mermaidBlock(document.querySelector('#root'));

    expect(mermaidMocks.render).toHaveBeenCalledOnce();
    expect(mermaidMocks.render).toHaveBeenCalledWith('', 'graph TD; A-->B;');
  });
});
