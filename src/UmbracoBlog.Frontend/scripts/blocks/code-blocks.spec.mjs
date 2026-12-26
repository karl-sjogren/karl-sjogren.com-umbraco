import { beforeEach, describe, expect, test, vi } from 'vitest';
import { fireEvent } from '@testing-library/dom';

const shikiMocks = vi.hoisted(() => {
  const codeToHtml = vi.fn();

  return {
    codeToHtml,
    createHighlighter: vi.fn(() => Promise.resolve({ codeToHtml }))
  };
});

vi.mock('shiki', () => ({
  createHighlighter: shikiMocks.createHighlighter
}));

vi.mock('@shikijs/transformers', () => ({
  transformerNotationFocus: vi.fn(() => 'focus-transformer'),
  transformerRenderLineNumber: vi.fn(() => 'line-number-transformer')
}));

/** @type {(rootElement?: HTMLElement) => Promise<void>} */
let codeBlocks;

describe('code-blocks', () => {
  beforeEach(async() => {
    // The highlighter is cached at module level, so each test needs a fresh module
    vi.resetModules();
    codeBlocks = (await import('./code-blocks.mjs')).default;

    document.body.innerHTML = '';
    shikiMocks.createHighlighter.mockClear();
    shikiMocks.codeToHtml.mockReset();
    shikiMocks.codeToHtml.mockReturnValue('<pre class="highlighted"><code>highlighted</code></pre>');
  });

  test('should not create a highlighter when there are no code blocks', async() => {
    await codeBlocks();

    expect(shikiMocks.createHighlighter).not.toHaveBeenCalled();
  });

  test('should create a highlighter for the supported themes and languages', async() => {
    document.body.innerHTML = `
      <div class="code-block-container">
        <pre><code data-lang="javascript">const answer = 42;</code></pre>
      </div>
    `;

    await codeBlocks();

    expect(shikiMocks.createHighlighter).toHaveBeenCalledWith({
      themes: ['github-dark-default'],
      langs: ['javascript', 'csharp', 'shell', 'bash', 'plain', 'xml', 'css', 'sass', 'json', 'html', 'razor', 'yaml'],
      engine: expect.any(Object)
    });
  });

  test('should only create the highlighter once', async() => {
    document.body.innerHTML = `
      <div class="code-block-container">
        <pre><code data-lang="javascript">const answer = 42;</code></pre>
      </div>
    `;

    await codeBlocks();
    await codeBlocks();

    expect(shikiMocks.createHighlighter).toHaveBeenCalledOnce();
  });

  test('should replace code blocks with highlighted HTML', async() => {
    document.body.innerHTML = `
      <div class="code-block-container">
        <pre><code data-lang="javascript">const answer = 42;</code></pre>
      </div>
    `;

    await codeBlocks();

    expect(shikiMocks.codeToHtml).toHaveBeenCalledWith('const answer = 42;', {
      lang: 'javascript',
      theme: 'github-dark-default',
      transformers: ['focus-transformer', 'line-number-transformer']
    });
    expect(document.querySelector('.highlighted')).not.toBeNull();
    expect(document.querySelector('.code-block-container pre:not(.highlighted)')).toBeNull();
  });

  test('should use plain highlighting when no language is provided', async() => {
    document.body.innerHTML = `
      <div class="code-block-container">
        <pre><code>some text</code></pre>
      </div>
    `;

    await codeBlocks();

    expect(shikiMocks.codeToHtml).toHaveBeenCalledWith('some text', expect.objectContaining({
      lang: 'plain'
    }));
  });

  test('should copy the original code to the clipboard', async() => {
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

    await codeBlocks();
    fireEvent.click(document.querySelector('.code-block-copy-code-button'));

    expect(writeText).toHaveBeenCalledWith('const answer = 42;');
  });
});
