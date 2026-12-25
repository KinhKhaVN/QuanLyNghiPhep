function showModal(modal) {
  const modalInstance = new bootstrap.Modal(modal);
  modalInstance.show();
}

function hideModal(modal) {
  const modalInstance = bootstrap.Modal.getInstance(modal);
  if (modalInstance) modalInstance.hide();
}
