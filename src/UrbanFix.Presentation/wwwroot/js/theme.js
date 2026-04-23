/* ============================================
   UrbanFix — Theme Manager
   Light/Dark mode with localStorage persistence
   ============================================ */
(function () {
    'use strict';

    const THEME_KEY = 'urbanfix-theme';
    const DARK = 'dark';
    const LIGHT = 'light';

    function getSystemTheme() {
        return window.matchMedia('(prefers-color-scheme: dark)').matches ? DARK : LIGHT;
    }

    function getSavedTheme() {
        return localStorage.getItem(THEME_KEY);
    }

    function applyTheme(theme) {
        document.documentElement.setAttribute('data-theme', theme);
        localStorage.setItem(THEME_KEY, theme);
        updateToggleIcons(theme);
    }

    function updateToggleIcons(theme) {
        document.querySelectorAll('.theme-toggle').forEach(btn => {
            const icon = btn.querySelector('i');
            if (icon) {
                icon.className = theme === DARK ? 'bi bi-sun' : 'bi bi-moon';
            }
        });
    }

    function toggleTheme() {
        const current = document.documentElement.getAttribute('data-theme') || LIGHT;
        applyTheme(current === DARK ? LIGHT : DARK);
    }

    // Initialize theme on page load
    const savedTheme = getSavedTheme() || getSystemTheme();
    applyTheme(savedTheme);

    // Listen for system theme changes
    window.matchMedia('(prefers-color-scheme: dark)').addEventListener('change', e => {
        if (!getSavedTheme()) {
            applyTheme(e.matches ? DARK : LIGHT);
        }
    });

    // Expose toggle
    window.UrbanFix = window.UrbanFix || {};
    window.UrbanFix.toggleTheme = toggleTheme;

    // Bind click handlers after DOM ready
    document.addEventListener('DOMContentLoaded', () => {
        document.querySelectorAll('.theme-toggle').forEach(btn => {
            btn.addEventListener('click', toggleTheme);
        });
        updateToggleIcons(savedTheme);
    });
})();
