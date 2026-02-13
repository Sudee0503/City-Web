function showSidebar() {
  const sidebar = document.getElementById('sidebar');
  if (sidebar) {
    sidebar.style.display = 'flex';
  }
}

function hideSidebar() {
  const sidebar = document.getElementById('sidebar');
  if (sidebar) {
    sidebar.style.display = 'none';
  }
}

document.addEventListener("DOMContentLoaded", () => {
  const filterBtn = document.getElementById("filter-button");
  const filterPanel = document.getElementById("filter-panel");

  // Product filter mobilde buton ile açma
  if (filterBtn && filterPanel) {
    filterBtn.addEventListener("click", () => {
      filterPanel.classList.toggle("show");
    });
  }

  // Sidebar ve filtre kodların aynı kalsın...

  // SADECE id'si "contact-form" olan formda çalış
  const contactForm = document.getElementById("contact-form");

  if (contactForm) {
    contactForm.addEventListener("submit", function (e) {
      e.preventDefault(); // sayfa yenilemeyi engeller

      const name = document.getElementById("name")?.value;
      const subject = document.getElementById("subject")?.value;
      const email = document.getElementById("email")?.value;
      const message = document.getElementById("message")?.value;

      if (name && subject && email && message) {
        alert("Your message has been sent (simulated).");
      } else {
        alert("Please fill out all fields.");
      }
    });
  }
});