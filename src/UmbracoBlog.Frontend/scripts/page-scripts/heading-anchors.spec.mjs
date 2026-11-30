import { describe, test, expect } from 'vitest';
import headingAnchors from './heading-anchors.mjs';

describe('heading-anchors', () => {
  const templateHtml = `
    <div class="root">
      <article data-heading-anchors>
        <h2>Heading 1</h2>
        <h3>Heading 2</h3>
        <h4>Heading 3</h4>
      </article>
    </div>
  `;

  test('should add heading anchors', () => {
    document.body.innerHTML = templateHtml;

    headingAnchors();

    const article = document.querySelector('article[data-heading-anchors]');
    const headings = article.querySelectorAll('h2, h3, h4');
    headings.forEach((heading) => {
      expect(heading.querySelector('a')).not.toBeNull();
    });
  });

  test('should set heading id', () => {
    document.body.innerHTML = templateHtml;

    headingAnchors();

    const article = document.querySelector('article[data-heading-anchors]');
    const headings = article.querySelectorAll('h2, h3, h4');
    headings.forEach((heading) => {
      expect(heading.id).not.toBe('');
    });
  });
});
