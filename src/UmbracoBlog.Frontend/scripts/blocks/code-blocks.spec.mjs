import { beforeEach, describe, expect, test, vi } from 'vitest';
import { fireEvent } from '@testing-library/dom';

const shikiMocks = vi.hoisted(() => {
  const state = {
    options: null
  };
  const codeToHtml = vi.fn();

  return {
    state,
    codeToHtml,
    createHighlighter: vi.fn(options => {
      state.options = options;
      return Promise.resolve({ codeToHtml });
    })
  };
});

vi.mock('shiki', () => ({
  createHighlighter: shikiMocks.createHighlighter
}));

vi.mock('@shikijs/transformers', () => ({
  transformerNotationFocus: vi.fn(() => 'focus-transformer'),
  transformerRenderLineNumber: vi.fn(() => 'line-number-transformer')
}));

import codeBlocks from './code-blocks.mjs';

describe('code-blocks', () => {
  beforeEach(() => {
    document.body.innerHTML = '';
    shikiMocks.codeToHtml.mockReset();
    shikiMocks.codeToHtml.mockReturnValue('<pre class="highlighted"><code>highlighted</code></pre>');
  });

  test('should create a highlighter for the supported themes and languages', () => {
    expect(shikiMocks.state.options).toEqual({
      themes: ['github-dark-default'],
      langs: ['javascript', 'csharp', 'shell', 'bash', 'plain', 'xml', 'css', 'sass', 'json', 'html', 'razor'],
      engine: expect.any(Object)
    });
  });

  test('should replace code blocks with highlighted HTML', () => {
    document.body.innerHTML = `
      <div class="code-block-container">
        <pre><code data-lang="javascript">const answer = 42;</code></pre>
      </div>
    `;

    codeBlocks();

    expect(shikiMocks.codeToHtml).toHaveBeenCalledWith('const answer = 42;', {
      lang: 'javascript',
      theme: 'github-dark-default',
      transformers: ['focus-transformer', 'line-number-transformer']
    });
    expect(document.querySelector('.highlighted')).not.toBeNull();
    expect(document.querySelector('.code-block-container pre:not(.highlighted)')).toBeNull();
  });

  test('should use plain highlighting when no language is provided', () => {
    document.body.innerHTML = `
      <div class="code-block-container">
        <pre><code>some text</code></pre>
      </div>
    `;

    codeBlocks();

    expect(shikiMocks.codeToHtml).toHaveBeenCalledWith('some text', expect.objectContaining({
      lang: 'plain'
    }));
  });

  test('should copy the original code to the clipboard', () => {
    const writeText = vi.fn();
    Object.defineProperty(navigator, 'clipboard', {
      configurable: true,
      value: { writeText }
    });
    document.body.innerHTML = `
      <div class="code-block-container">
        <button class="code-block-copy-code-button">Copy</button>
        <pre><code>const answer = 42;</code></pre>
      </div>
    `;

    codeBlocks();
    fireEvent.click(document.querySelector('.code-block-copy-code-button'));

    expect(writeText).toHaveBeenCalledWith('const answer = 42;');
  });
});
