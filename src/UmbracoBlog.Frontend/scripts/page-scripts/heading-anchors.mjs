import { getHeadingId } from '../utils/heading-id.mjs';

export default (rootElement = document.body) => {
  const articles = rootElement.querySelectorAll('article[data-heading-anchors]');

  if(!articles.length) {
    return;
  }

  for(const article of articles) {
    addHeadingAnchors(article);
  }

  // Since we added heading anchors late, we need to scroll to the target
  // element if there's a hash in the URL.
  if(!!window.location.hash) {
    const targetId = window.location.hash.substring(1);
    const targetElement = document.getElementById(targetId);

    if(!!targetElement) {
      targetElement.scrollIntoView();
    }
  }
};

/**
 * Adds anchor links to all headings (h2, h3, h4) within the given blog post element.
 * @param {HTMLElement} blogPost - The blog post element containing the headings.
 */
function addHeadingAnchors(blogPost) {
  const headings = Array.from(blogPost
    .querySelectorAll('h2, h3, h4'))
    .filter(heading => heading.dataset.tocIgnore !== 'true');

  headings.forEach(heading => {
    const id = getHeadingId(heading);
    heading.id = id;

    const anchor = document.createElement('a');
    anchor.href = `#${id}`;
    anchor.textContent = '#';
    anchor.className = 'heading-anchor';

    heading.appendChild(anchor);
  });
}
