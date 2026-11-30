import { getHeadingId } from '../utils/heading-id.mjs';

export default (rootElement = document.body) => {
  const tocContainer = rootElement.querySelector('article[data-toc-container]');
  const tocTarget = rootElement.querySelector('.table-of-contents');

  if(!tocContainer) {
    if(!!tocTarget) {
      tocTarget.parentElement.removeChild(tocTarget);
    }

    return;
  }

  if(tocTarget) {
    const toc = generateTableOfContents(tocContainer);
    if(!!toc) {
      tocTarget.appendChild(toc);
    } else {
      tocTarget.parentElement.removeChild(tocTarget);
    }
  }
};

/**
 * Generates a table of contents for the given blog post element.
 * @param {HTMLElement} blogPost - The blog post element containing the headings.
 * @returns {HTMLElement|null} The generated table of contents as an unordered list, or null if there are fewer than 2 headings.
 */
function generateTableOfContents(blogPost) {
  const headings = Array.from(blogPost
    .querySelectorAll('h2, h3, h4'))
    .filter(heading => heading.dataset.tocIgnore !== 'true');

  if(headings.length < 2) {
    return null;
  }

  const toc = document.createElement('ol');

  headings.forEach(heading => {
    const headingClone = heading.cloneNode(true);
    headingClone.querySelector('.heading-anchor')?.remove();

    const id = getHeadingId(headingClone);

    const li = document.createElement('li');
    const a = document.createElement('a');
    a.href = `#${id}`;
    a.textContent = headingClone.textContent;
    li.appendChild(a);
    toc.appendChild(li);
  });

  return toc;
}
