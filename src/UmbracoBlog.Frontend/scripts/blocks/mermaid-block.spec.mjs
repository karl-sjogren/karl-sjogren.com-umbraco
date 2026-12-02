import { beforeEach, describe, expect, test, vi } from 'vitest';
import { waitFor } from '@testing-library/dom';

const mermaidMocks = vi.hoisted(() => {
  const state = {
    initializeOptions: null
  };

  return {
    state,
    initialize: vi.fn(options => {
      state.initializeOptions = options;
    }),
    render: vi.fn()
  };
});

vi.mock('mermaid', () => ({
  default: mermaidMocks
}));

import mermaidBlock from './mermaid-block.mjs';

describe('mermaid-block', () => {
  beforeEach(() => {
    document.body.innerHTML = '';
    mermaidMocks.render.mockReset();
  });

  test('should initialize mermaid with the default theme', () => {
    expect(mermaidMocks.state.initializeOptions).toEqual({ theme: 'default' });
  });

  test('should render mermaid blocks and replace their content with SVG', async() => {
    document.body.innerHTML = `
      <div class="mermaid-block-container">
        <div class="mermaid-block-content">graph TD; A--&gt;B;</div>
      </div>
    `;
    mermaidMocks.render.mockResolvedValue({ svg: '<svg><text>Rendered</text></svg>' });

    mermaidBlock();

    expect(mermaidMocks.render).toHaveBeenCalledWith('', 'graph TD; A-->B;');
    const content = document.querySelector('.mermaid-block-content');
    await waitFor(() => {
      expect(content.querySelector('svg')).not.toBeNull();
    });
  });

  test('should only render blocks within the provided root element', () => {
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

    mermaidBlock(document.querySelector('#root'));

    expect(mermaidMocks.render).toHaveBeenCalledOnce();
    expect(mermaidMocks.render).toHaveBeenCalledWith('', 'graph TD; A-->B;');
  });
});
