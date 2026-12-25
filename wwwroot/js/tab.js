function switchToTab(tabId) {
  const tabDuThao = document.getElementById(tabId);
  const tab = new bootstrap.Tab(tabDuThao);
  tab.show();
}
