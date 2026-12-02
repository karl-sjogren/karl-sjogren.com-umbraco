export default (rootElement = document.body) => {
  const sidebar = rootElement.querySelector('.sidebar');

  if(!sidebar) {
    return;
  }

  const sidebarToggleButtons = rootElement.querySelectorAll('.sidebar-toggle, .sidebar-close');
  if(sidebarToggleButtons) {
    sidebarToggleButtons.forEach(button => {
      button.addEventListener('click', () => {
        sidebar.classList.toggle('open');
      });
    });
  }

  const sidebarOverlay = rootElement.querySelector('.sidebar ~ .overlay');
  if(sidebarOverlay) {
    sidebarOverlay.addEventListener('click', () => {
      sidebar.classList.remove('open');
    });
  }
};
