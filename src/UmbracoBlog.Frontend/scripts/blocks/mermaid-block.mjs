/** @type {import('mermaid').Mermaid} */
let mermaidInstance;

const getLazyMermaid = async() => {
  if(!!mermaidInstance) {
    return mermaidInstance;
  }

  mermaidInstance = await import('mermaid').then(module => module.default);
  mermaidInstance.initialize({ theme: 'default' });

  return mermaidInstance;
};

export default async(rootElement = document.body) => {
  const mermaidBlocks = rootElement.querySelectorAll('.mermaid-block-container');

  if(mermaidBlocks.length === 0) {
    return;
  }

  const mermaid = await getLazyMermaid();

  mermaidBlocks.forEach(container => {
    const content = container.querySelector('.mermaid-block-content');

    const script = content.textContent;

    mermaid.render(
      '',
      script
    ).then(({ svg }) => {
      content.innerHTML = svg;
    });
  });
};
