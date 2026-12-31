/** @type {import('shiki').Highlighter} */
let highlighterInstance;
/** @type {import('@shikijs/transformers').Transformers} */
let transformers;

const getLazyHighlighter = async() => {
  if(!!highlighterInstance) {
    return highlighterInstance;
  }

  const createHighlighter = await import('shiki').then(module => module.createHighlighter);
  const createJavaScriptRegexEngine = await import('shiki/engine/javascript').then(module => module.createJavaScriptRegexEngine);

  highlighterInstance = await createHighlighter({
    themes: ['github-dark-default'],
    langs: ['javascript', 'csharp', 'shell', 'bash', 'plain', 'xml', 'css', 'sass', 'json', 'html', 'razor', 'yaml'],
    engine: createJavaScriptRegexEngine()
  });

  return highlighterInstance;
};

const getLazyTransformers = async() => {
  if(!!transformers) {
    return transformers;
  }

  transformers = await import('@shikijs/transformers').then(module => ({
    transformerNotationFocus: module.transformerNotationFocus,
    transformerRenderLineNumber: module.transformerRenderLineNumber
  }));

  return transformers;
};

export default async(rootElement = document.body) => {
  const codeBlocks = rootElement.querySelectorAll('.code-block-container');

  if(codeBlocks.length === 0) {
    return;
  }

  const highlighter = await getLazyHighlighter();
  const { transformerNotationFocus, transformerRenderLineNumber } = await getLazyTransformers();

  codeBlocks.forEach(container => {
    const block = container.querySelector('code');

    const language = block.dataset.lang || 'plain';
    const code = block.textContent;

    const html = highlighter.codeToHtml(code, {
      lang: language,
      theme: 'github-dark-default',
      transformers: [
        transformerNotationFocus(),
        transformerRenderLineNumber()
      ]
    });

    const htmlFragment = document.createRange().createContextualFragment(html);
    block.parentElement.replaceWith(htmlFragment);

    const button = container.querySelector('.code-block-copy-code-button');
    if(button) {
      button.addEventListener('click', () => {
        navigator.clipboard.writeText(code);
      });
    }
  });
};
