import { afterEach, beforeEach, describe, expect, test, vi } from 'vitest';
import { fireEvent } from '@testing-library/dom';
import blogPost from './blog-post.mjs';

describe('blog-post', () => {
  beforeEach(() => {
    document.title = 'Test post';
    document.body.innerHTML = `
      <article class="blog-post"></article>
      <section class="share-buttons">
        <a class="web-share" href="#">Share</a>
        <button class="copy-link" data-clipboard-text="https://example.com/post">Copy</button>
      </section>
    `;
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  test('should copy the canonical URL', () => {
    const writeText = vi.fn();
    Object.defineProperty(navigator, 'clipboard', {
      configurable: true,
      value: { writeText }
    });

    blogPost();
    fireEvent.click(document.querySelector('.copy-link'));

    expect(writeText).toHaveBeenCalledWith('https://example.com/post');
  });

  test('should share the page using the Web Share API', async() => {
    const share = vi.fn().mockResolvedValue();
    Object.defineProperty(navigator, 'share', {
      configurable: true,
      value: share
    });

    blogPost();
    fireEvent.click(document.querySelector('.web-share'));

    expect(share).toHaveBeenCalledWith({
      title: 'Test post',
      url: window.location.href
    });
  });

  test('should remove the web share button when the Web Share API is unavailable', () => {
    Object.defineProperty(navigator, 'share', {
      configurable: true,
      value: undefined
    });

    blogPost();

    expect(document.querySelector('.web-share')).toBeNull();
  });

  test('should log errors from the Web Share API', async() => {
    const error = new Error('Sharing failed');
    Object.defineProperty(navigator, 'share', {
      configurable: true,
      value: vi.fn().mockRejectedValue(error)
    });
    const consoleError = vi.spyOn(console, 'error').mockImplementation(() => {});

    blogPost();
    fireEvent.click(document.querySelector('.web-share'));

    await vi.waitFor(() => {
      expect(consoleError).toHaveBeenCalledWith('Error sharing:', error);
    });
  });

  test('should do nothing when no blog post is present', () => {
    document.querySelector('.blog-post').remove();
    const addEventListener = vi.spyOn(document.querySelector('.copy-link'), 'addEventListener');

    blogPost();

    expect(addEventListener).not.toHaveBeenCalled();
  });
});
