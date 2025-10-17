// Mobile menu toggle
const menuToggle = document.getElementById('menu-toggle');
const menu = document.getElementById('menu');

menuToggle.addEventListener('click', () => {
  menu.classList.toggle('show');
});

// Tabs for about section
function openTab(event, tabName) {
  let tabLinks = document.querySelectorAll('.tab-links');
  let tabContents = document.querySelectorAll('.tab-content');

  tabLinks.forEach(link => link.classList.remove('active-link'));
  tabContents.forEach(tab => tab.classList.remove('active-tab'));

  event.currentTarget.classList.add('active-link');
  document.getElementById(tabName).classList.add('active-tab');
}

// Typing effect for intro text
const typingText = document.getElementById("typing");
const texts = [
  "I'm a Fullstack Web Developer.",
  "App Developer.",
  "Building App Systems.",
  "Dedicated to learning and growing.",
  "Striving to make my family proud."
];

let index = 0;

function type() {
  typingText.textContent = texts[index];
  index = (index + 1) % texts.length;
}

// Change text every 6 seconds
setInterval(type, 6000);
type();
function openTab(event, tabName) {
  // Hide all tab contents
  const tabContents = document.querySelectorAll('.tab-content');
  tabContents.forEach(content => content.classList.remove('active-tab'));

  // Remove active class from all links
  const tabLinks = document.querySelectorAll('.tab-links');
  tabLinks.forEach(link => link.classList.remove('active-link'));

  // Show selected tab and mark link active
  document.getElementById(tabName).classList.add('active-tab');
  event.currentTarget.classList.add('active-link');
}
