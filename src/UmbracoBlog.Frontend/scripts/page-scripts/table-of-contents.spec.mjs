import { describe, test, expect } from 'vitest';
import tableOfContents from './table-of-contents.mjs';

describe('table-of-contents', () => {
  const templateHtml = `
    <div class="root">
      <article data-toc-container>
        <h2>Heading 1</h2>
        <h3>Heading 2</h3>
        <h4>Heading 3</h4>
      </article>

      <div class="table-of-contents">
      </div>
    </div>
  `;

  test('should generate table of contents', () => {
    document.body.innerHTML = templateHtml;

    tableOfContents();

    const toc = document.querySelector('.table-of-contents');
    expect(toc).not.toBeNull();
    expect(toc.querySelectorAll('a').length).toBe(3);
  });

  test('should generate correct links in table of contents', () => {
    document.body.innerHTML = templateHtml;

    tableOfContents();

    const toc = document.querySelector('.table-of-contents');
    const links = toc.querySelectorAll('a');

    expect(links[0].textContent).toBe('Heading 1');
    expect(links[0].getAttribute('href')).toBe('#heading-1');

    expect(links[1].textContent).toBe('Heading 2');
    expect(links[1].getAttribute('href')).toBe('#heading-2');

    expect(links[2].textContent).toBe('Heading 3');
    expect(links[2].getAttribute('href')).toBe('#heading-3');
  });

  test('should remove table of contents element if less then two headings', () => {
    document.body.innerHTML = `
      <div class="root">
        <article data-toc-container>
        <h2>Heading 1</h2>
        </article>
        <div class="table-of-contents">
        </div>
      </div>
    `;

    tableOfContents();

    const toc = document.querySelector('.table-of-contents');
    expect(toc).toBeNull();
  });

  test('should remove table of contents element if no data-toc-container', () => {
    document.body.innerHTML = `
      <div class="root">
        <article>
          <h2>Heading 1</h2>
          <h3>Heading 2</h3>
        </article>
        <div class="table-of-contents">
        </div>
      </div>
    `;

    tableOfContents();

    const toc = document.querySelector('.table-of-contents');
    expect(toc).toBeNull();
  });
});
