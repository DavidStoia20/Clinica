// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Dark Theme Toggle Functionality
document.addEventListener('DOMContentLoaded', function () {
    const themeToggle = document.getElementById('theme-toggle');
    const themeIcon = document.getElementById('theme-icon');
    const htmlElement = document.documentElement;

    // Check for saved theme preference or default to 'light'
    const savedTheme = localStorage.getItem('theme') || 'light';

    // Set initial theme
    setTheme(savedTheme);

    // Theme toggle click handler
    themeToggle.addEventListener('click', function () {
        const currentTheme = htmlElement.getAttribute('data-bs-theme');
        const newTheme = currentTheme === 'light' ? 'dark' : 'light';
        setTheme(newTheme);
    });

    function setTheme(theme) {
        htmlElement.setAttribute('data-bs-theme', theme);
        document.body.setAttribute('data-bs-theme', theme);
        localStorage.setItem('theme', theme);

        // Update icon and button styling
        if (theme === 'dark') {
            themeIcon.textContent = '☀️';
            themeToggle.className = 'btn btn-outline-light me-3';
            themeToggle.title = 'Switch to light theme';
        } else {
            themeIcon.textContent = '🌙';
            themeToggle.className = 'btn btn-outline-secondary me-3';
            themeToggle.title = 'Switch to dark theme';
        }

        // Update navbar classes for theme (using much darker background)
        const navbar = document.querySelector('.navbar');
        if (theme === 'dark') {
            // Use a much darker background (#1a1a1a instead of #2d2d2d)
            navbar.className = navbar.className.replace('navbar-light bg-white', 'navbar-dark');
            navbar.style.backgroundColor = '#1a1a1a';
        } else {
            navbar.className = navbar.className.replace('navbar-dark', 'navbar-light bg-white');
            navbar.style.backgroundColor = '';
        }
    }
});

