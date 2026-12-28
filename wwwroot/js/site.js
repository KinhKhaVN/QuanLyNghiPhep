// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

function copyTextContent(des, src) {
  des.textContent = src.textContent;
}

function resetBadgeCount(badgeCount) {
  badgeCount.textContent = 0;
  badgeCount.classList.toggle("d-none");
}

function uncheck(checks) {
  checks.forEach((check) => {
    check.checked = false;
  });
}

function openAllDetails(detailsSelector)
{
  Array.from(document.querySelectorAll(detailsSelector)).forEach(detail => {
    detail.setAttribute("open", "");
  });
}

function closeAllDetails(detailsSelector)
{
  Array.from(document.querySelectorAll(detailsSelector)).forEach(detail => {
    detail.removeAttribute("open");
  });
}
