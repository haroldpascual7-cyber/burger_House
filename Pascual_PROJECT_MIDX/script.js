// script.js
// Interactive behaviors: mobile nav toggle, smooth highlight, project modal, contact form validation

document.addEventListener('DOMContentLoaded', () => {
  // Update footer year
  document.getElementById('year').textContent = new Date().getFullYear();

  // Mobile nav
  const burger = document.getElementById('burger');
  const mainNav = document.getElementById('main-nav');
  burger.addEventListener('click', () => {
    const shown = mainNav.style.display === 'flex';
    mainNav.style.display = shown ? 'none' : 'flex';
    mainNav.style.flexDirection = 'column';
  });

  // Close mobile nav when clicking a link (improves UX)
  document.querySelectorAll('.main-nav .nav-link').forEach(a => {
    a.addEventListener('click', () => {
      if (window.innerWidth <= 720) mainNav.style.display = 'none';
    });
  });

  // Smooth section highlighting while scrolling
  const sections = document.querySelectorAll('section, header');
  const navLinks = document.querySelectorAll('.nav-link');

  window.addEventListener('scroll', () => {
    let current = '';
    sections.forEach(section => {
      const top = section.offsetTop - 80;
      if (pageYOffset >= top) current = section.id || 'home';
    });
    navLinks.forEach(link => {
      link.classList.remove('active');
      if (link.getAttribute('href') === `#${current}`) link.classList.add('active');
    });
  });

  // Project modal logic
  const modal = document.getElementById('modal');
  const modalTitle = document.getElementById('modal-title');
  const modalDesc = document.getElementById('modal-desc');
  const modalTech = document.getElementById('modal-tech');
  const modalLink = document.getElementById('modal-link');
  const modalClose = document.getElementById('modal-close');

  document.querySelectorAll('[data-project]').forEach(btn => {
    btn.addEventListener('click', () => {
      try {
        const data = JSON.parse(btn.getAttribute('data-project'));
        modalTitle.textContent = data.title || 'Project';
        modalDesc.textContent = data.desc || '';
        modalTech.textContent = data.tech || '';
        modalLink.href = data.link || '#';
        modal.style.display = 'flex';
        modal.setAttribute('aria-hidden', 'false');
      } catch (e) {
        console.error('Invalid project data', e);
      }
    });
  });

  modalClose.addEventListener('click', closeModal);
  modal.addEventListener('click', (e) => {
    if (e.target === modal) closeModal();
  });
  function closeModal(){
    modal.style.display = 'none';
    modal.setAttribute('aria-hidden', 'true');
  }

  // Contact form validation (interactive feature)
  const form = document.getElementById('contact-form');
  const result = document.getElementById('form-result');
  const resetBtn = document.getElementById('reset-btn');

  form.addEventListener('submit', (e) => {
    e.preventDefault();
    result.textContent = '';

    const name = form.name.value.trim();
    const email = form.email.value.trim();
    const message = form.message.value.trim();

    // Basic validation
    if (name.length < 2) {
      result.textContent = 'Please enter your full name.';
      form.name.focus();
      return;
    }
    if (!validateEmail(email)) {
      result.textContent = 'Please enter a valid email address.';
      form.email.focus();
      return;
    }
    if (message.length < 10) {
      result.textContent = 'Message should be at least 10 characters.';
      form.message.focus();
      return;
    }

    // Simulate send (replace with real API call / email sending for production)
    result.textContent = 'Sending...';
    setTimeout(() => {
      result.textContent = 'Thanks — your message has been sent (demo).';
      form.reset();
    }, 900);
  });

  resetBtn.addEventListener('click', () => {
    form.reset();
    result.textContent = '';
  });

  function validateEmail(email){
    // basic email regex
    return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email);
  }
});
