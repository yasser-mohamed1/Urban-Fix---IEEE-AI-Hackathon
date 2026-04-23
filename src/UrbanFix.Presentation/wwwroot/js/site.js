/* ============================================
   UrbanFix — Site JavaScript
   Sidebar, Toasts, OTP, Utilities
   ============================================ */
(function () {
    'use strict';

    document.addEventListener('DOMContentLoaded', () => {
        initSidebar();
        initOtpInputs();
    });

    /* === Sidebar Toggle (mobile) === */
    function initSidebar() {
        const toggle = document.querySelector('.navbar-toggle');
        const sidebar = document.querySelector('.sidebar');
        const overlay = document.querySelector('.sidebar-overlay');

        if (!toggle || !sidebar) return;

        toggle.addEventListener('click', () => {
            sidebar.classList.toggle('open');
            overlay?.classList.toggle('active');
        });

        overlay?.addEventListener('click', () => {
            sidebar.classList.remove('open');
            overlay.classList.remove('active');
        });
    }

    /* === OTP Input Auto-Focus === */
    function initOtpInputs() {
        const inputs = document.querySelectorAll('.otp-input');
        if (inputs.length === 0) return;

        inputs.forEach((input, index) => {
            input.addEventListener('input', (e) => {
                const val = e.target.value;
                if (val && index < inputs.length - 1) {
                    inputs[index + 1].focus();
                }
                updateHiddenOtp(inputs);
            });

            input.addEventListener('keydown', (e) => {
                if (e.key === 'Backspace' && !e.target.value && index > 0) {
                    inputs[index - 1].focus();
                }
            });

            input.addEventListener('paste', (e) => {
                e.preventDefault();
                const pasted = (e.clipboardData || window.clipboardData).getData('text').trim();
                if (/^\d{6}$/.test(pasted)) {
                    inputs.forEach((inp, i) => { inp.value = pasted[i] || ''; });
                    inputs[inputs.length - 1].focus();
                    updateHiddenOtp(inputs);
                }
            });
        });
    }

    function updateHiddenOtp(inputs) {
        const hidden = document.querySelector('#otp-hidden');
        if (hidden) {
            hidden.value = Array.from(inputs).map(i => i.value).join('');
        }
    }

    /* === Toast System === */
    window.UrbanFix = window.UrbanFix || {};
    window.UrbanFix.showToast = function (title, message, type = 'info', duration = 4000) {
        let container = document.querySelector('.toast-container');
        if (!container) {
            container = document.createElement('div');
            container.className = 'toast-container';
            document.body.appendChild(container);
        }

        const icons = { success: 'bi-check-circle-fill', danger: 'bi-x-circle-fill', warning: 'bi-exclamation-triangle-fill', info: 'bi-info-circle-fill' };
        const colors = { success: 'var(--color-success)', danger: 'var(--color-danger)', warning: 'var(--color-warning)', info: 'var(--color-info)' };

        const toast = document.createElement('div');
        toast.className = 'toast';
        toast.innerHTML = `
            <i class="bi ${icons[type] || icons.info} toast-icon" style="color: ${colors[type] || colors.info}"></i>
            <div class="toast-body">
                <div class="toast-title">${title}</div>
                <div class="toast-message">${message}</div>
            </div>
            <button class="toast-close" onclick="this.closest('.toast').remove()"><i class="bi bi-x"></i></button>
        `;
        container.appendChild(toast);

        setTimeout(() => {
            toast.classList.add('hiding');
            setTimeout(() => toast.remove(), 300);
        }, duration);
    };
})();
