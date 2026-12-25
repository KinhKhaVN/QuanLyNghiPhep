const toastRoot = document.getElementById("toast-container");

function showToast(type, message) {
  if (!toastRoot) return;

  const toast = document.createElement("div");
  toast.className = "toast toast-slide-in";
  toast.setAttribute("role", "alert");
  toast.setAttribute("aria-live", "assertive");
  toast.setAttribute("aria-atomic", "true");

  const header = document.createElement("div");
  header.className = `toast-header bg-${type} bg-opacity-25`;
  header.innerHTML = `
    <strong class="me-auto">${message.header}</strong>
    <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
  `;

  const body = document.createElement("div");
  body.className = "toast-body";
  body.innerHTML = message.body;

  toast.append(header, body);
  toastRoot.prepend(toast);

  const toastInstance = bootstrap.Toast.getOrCreateInstance(toast, {
    autohide: true,
    delay: 2000,
  });

  toastInstance.show();

  toast.addEventListener("hidden.bs.toast", () => {
    toast.remove();
  });
}
