function addAccordionTo(rootId) {
  const root = document.getElementById(rootId);

  const accordionItem = document.createElement("div");
  const header = document.createElement("h2");

  const accordionCollapse = document.createElement("div");
  const accordionBody = document.createElement("div");

  accordionItem.classList.add("accordion-item");
  header.classList.add("accordion-header");
  accordionCollapse.classList.add("accordion-collapse collapse");
  accordionBody.classList.add("accordion-body text-danger");

  accordionCollapse.setAttribute("data-bs-parent", "#" + rootId);

  accordionCollapse.append(accordionBody);

  accordionItem.append(header);
  accordionItem.append(accordionCollapse);

  root.append(accordionItem);
}
