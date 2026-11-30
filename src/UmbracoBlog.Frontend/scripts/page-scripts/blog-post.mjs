export default (rootElement = document.body) => {
  const blogPost = rootElement.querySelector('.blog-post');

  if(!blogPost) {
    return;
  }

  const shareButtons = rootElement.querySelector('.share-buttons');
  if(!!shareButtons) {
    const copyButton = shareButtons.querySelector('.copy-link');
    if(copyButton) {
      copyButton.addEventListener('click', () => {
        navigator.clipboard.writeText(copyButton.dataset.clipboardText);
      });
    }

    const webShareButton = shareButtons.querySelector('.web-share');
    if(!!webShareButton) {
      if(!!navigator.share) {
        webShareButton.addEventListener('click', async() => {
          try {
            await navigator.share({
              title: document.title,
              url: window.location.href
            });
          } catch(err) {
            console.error('Error sharing:', err);
          }
        });
      } else {
        webShareButton.parentElement.removeChild(webShareButton);
      }
    }
  }
};
