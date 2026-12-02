import { beforeEach, describe, expect, test, vi } from 'vitest';
import { fireEvent } from '@testing-library/dom';
import imageGalleryBlocks from './image-gallery-blocks.mjs';

describe('image-gallery-blocks', () => {
  beforeEach(() => {
    document.body.innerHTML = `
      <div class="image-gallery-block-container">
        <ol>
          <li><img src="https://example.com/first.jpg" alt="First"></li>
          <li><img src="https://example.com/second.jpg" alt="Second"></li>
          <li><img src="https://example.com/third.jpg" alt="Third"></li>
        </ol>
        <button class="navigation-button previous-image">Previous</button>
        <button class="navigation-button next-image">Next</button>
        <button class="open-image-button">Open</button>
      </div>
    `;

    document.querySelectorAll('li').forEach(image => {
      image.scrollIntoView = vi.fn();
    });
  });

  test('should show the first image and update navigation buttons', () => {
    imageGalleryBlocks();

    const images = document.querySelectorAll('li');
    expect(images[0].scrollIntoView).toHaveBeenCalledWith({
      behavior: 'smooth',
      container: 'nearest'
    });
    expect(document.querySelector('.previous-image').disabled).toBe(true);
    expect(document.querySelector('.next-image').disabled).toBe(false);
  });

  test('should navigate between images and disable buttons at the ends', () => {
    imageGalleryBlocks();

    const images = document.querySelectorAll('li');
    const nextButton = document.querySelector('.next-image');
    const previousButton = document.querySelector('.previous-image');

    fireEvent.click(nextButton);
    expect(images[1].scrollIntoView).toHaveBeenCalledOnce();
    expect(previousButton.disabled).toBe(false);

    fireEvent.click(nextButton);
    expect(images[2].scrollIntoView).toHaveBeenCalledOnce();
    expect(nextButton.disabled).toBe(true);

    fireEvent.click(previousButton);
    expect(images[1].scrollIntoView).toHaveBeenCalledTimes(2);
  });

  test('should navigate when swiping the gallery', () => {
    imageGalleryBlocks();

    const list = document.querySelector('ol');
    const images = document.querySelectorAll('li');

    fireEvent.touchStart(list, { touches: [{ clientX: 250 }] });
    fireEvent.touchMove(list, { touches: [{ clientX: 50 }] });
    fireEvent.touchEnd(list);

    expect(images[1].scrollIntoView).toHaveBeenCalledOnce();
  });

  test('should open the current image in a new tab', () => {
    const open = vi.spyOn(window, 'open').mockImplementation(() => null);
    imageGalleryBlocks();

    fireEvent.click(document.querySelector('.next-image'));
    fireEvent.click(document.querySelector('.open-image-button'));

    expect(open).toHaveBeenCalledWith('https://example.com/second.jpg', '_blank');
  });
});
