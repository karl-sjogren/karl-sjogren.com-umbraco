export default (rootElement = document.body) => {
  const galleryBlocks = rootElement.querySelectorAll('.image-gallery-block-container');

  galleryBlocks.forEach(container => {
    const list = container.querySelector('ol');

    const images = list.querySelectorAll('li');
    const imageCount = images.length;

    let currentIndex = 0;

    const showImage = index => {
      const targetImage = images[index];
      targetImage.scrollIntoView({ behavior: 'smooth', container: 'nearest' });
    };

    showImage(currentIndex);

    const nextImageButton = container.querySelector('.navigation-button.next-image');
    const prevImageButton = container.querySelector('.navigation-button.previous-image');

    const updateNavigationButtons = () => {
      nextImageButton.disabled = currentIndex >= imageCount - 1;
      prevImageButton.disabled = currentIndex <= 0;
    };

    updateNavigationButtons();

    nextImageButton.addEventListener('click', () => {
      const nextIndex = currentIndex + 1;
      if(nextIndex >= imageCount) {
        return;
      }

      currentIndex = nextIndex;
      showImage(nextIndex);
      updateNavigationButtons();
    });

    prevImageButton.addEventListener('click', () => {
      const prevIndex = currentIndex - 1;
      if(prevIndex < 0) {
        return;
      }

      currentIndex = prevIndex;
      showImage(prevIndex);
      updateNavigationButtons();
    });

    // Handle swiping
    let startX = 0;
    let endX = 0;

    list.addEventListener('touchstart', e => {
      startX = e.touches[0].clientX;
    });

    list.addEventListener('touchmove', e => {
      endX = e.touches[0].clientX;
    });

    list.addEventListener('touchend', () => {
      const diffX = startX - endX;
      if(diffX > 100) {
        nextImageButton.click();
      } else if(diffX < -100) {
        prevImageButton.click();
      }
    });

    const openImageButton = container.querySelector('.open-image-button');
    openImageButton.addEventListener('click', () => {
      const currentImage = images[currentIndex];
      const imgElement = currentImage.querySelector('img');
      if(imgElement) {
        window.open(imgElement.src, '_blank');
      }
    });
  });
};
