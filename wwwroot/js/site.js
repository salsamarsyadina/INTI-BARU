// INTI (Inventaris Aset Teknologi Informasi) Client Script

document.addEventListener('DOMContentLoaded', function () {
    // 1. Mobile Sidebar Toggle
    const menuToggleBtn = document.getElementById('menuToggleBtn');
    const appSidebar = document.getElementById('appSidebar');
    if (menuToggleBtn && appSidebar) {
        menuToggleBtn.addEventListener('click', function () {
            appSidebar.classList.toggle('open');
        });
    }

    // 2. Password Visibility Toggle
    document.querySelectorAll('.toggle-password-btn').forEach(btn => {
        btn.addEventListener('click', function () {
            const targetId = this.getAttribute('data-target');
            const targetInput = document.getElementById(targetId);
            if (targetInput) {
                if (targetInput.type === 'password') {
                    targetInput.type = 'text';
                    this.setAttribute('aria-label', 'Sembunyikan kata sandi');
                } else {
                    targetInput.type = 'password';
                    this.setAttribute('aria-label', 'Tampilkan kata sandi');
                }
            }
        });
    });

    // 3. Modal Handlers
    document.querySelectorAll('[data-modal-open]').forEach(btn => {
        btn.addEventListener('click', function () {
            const modalId = this.getAttribute('data-modal-open');
            const modal = document.getElementById(modalId);
            if (modal) modal.style.display = 'flex';
        });
    });

    document.querySelectorAll('[data-modal-close]').forEach(btn => {
        btn.addEventListener('click', function () {
            const modal = this.closest('.modal-backdrop');
            if (modal) modal.style.display = 'none';
        });
    });

    window.addEventListener('click', function (e) {
        if (e.target.classList.contains('modal-backdrop')) {
            e.target.style.display = 'none';
        }
    });

    // 4. Auto dismiss toast
    document.querySelectorAll('.toast').forEach(toast => {
        setTimeout(() => {
            toast.style.transition = 'opacity 300ms ease';
            toast.style.opacity = '0';
            setTimeout(() => toast.remove(), 300);
        }, 4000);
    });
});
