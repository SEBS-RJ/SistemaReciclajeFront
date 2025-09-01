// wwwroot/js/site.js - Funcionalidades JavaScript personalizadas

document.addEventListener('DOMContentLoaded', function () {
    // Inicializar tooltips de Bootstrap
    initializeTooltips();

    // Inicializar efectos de animación
    initializeAnimations();

    // Configurar validaciones personalizadas
    setupCustomValidations();

    // Configurar efectos de tarjetas
    setupCardEffects();

    // Configurar alertas auto-dismiss
    setupAutoDismissAlerts();
});

// Inicializar todos los tooltips
function initializeTooltips() {
    var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    var tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });
}

// Efectos de animación
function initializeAnimations() {
    // Animar elementos al hacer scroll
    const observerOptions = {
        threshold: 0.1,
        rootMargin: '0px 0px -50px 0px'
    };

    const observer = new IntersectionObserver(function (entries) {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('slide-in-up');
            }
        });
    }, observerOptions);

    // Observar todas las tarjetas
    document.querySelectorAll('.card').forEach(card => {
        observer.observe(card);
    });
}

// Configurar validaciones personalizadas
function setupCustomValidations() {
    // Validación de email en tiempo real
    const emailInputs = document.querySelectorAll('input[type="email"]');
    emailInputs.forEach(input => {
        input.addEventListener('blur', function () {
            validateEmail(this);
        });
    });

    // Validación de números positivos
    const numberInputs = document.querySelectorAll('input[type="number"]');
    numberInputs.forEach(input => {
        input.addEventListener('input', function () {
            if (this.value < 0) {
                this.value = 0;
            }
        });
    });
}

// Validar formato de email
function validateEmail(input) {
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    const isValid = emailRegex.test(input.value);

    if (input.value && !isValid) {
        input.classList.add('is-invalid');
        showValidationMessage(input, 'Por favor ingrese un email válido');
    } else {
        input.classList.remove('is-invalid');
        hideValidationMessage(input);
    }
}

// Mostrar mensaje de validación
function showValidationMessage(input, message) {
    let feedback = input.nextElementSibling;
    if (!feedback || !feedback.classList.contains('invalid-feedback')) {
        feedback = document.createElement('div');
        feedback.classList.add('invalid-feedback');
        input.parentNode.insertBefore(feedback, input.nextSibling);
    }
    feedback.textContent = message;
}

// Ocultar mensaje de validación
function hideValidationMessage(input) {
    const feedback = input.nextElementSibling;
    if (feedback && feedback.classList.contains('invalid-feedback')) {
        feedback.remove();
    }
}

// Efectos de tarjetas
function setupCardEffects() {
    const cards = document.querySelectorAll('.card');
    cards.forEach(card => {
        card.addEventListener('mouseenter', function () {
            this.style.transform = 'translateY(-5px)';
        });

        card.addEventListener('mouseleave', function () {
            this.style.transform = 'translateY(0)';
        });
    });
}

// Auto-dismiss para alertas
function setupAutoDismissAlerts() {
    const successAlerts = document.querySelectorAll('.alert-success');
    successAlerts.forEach(alert => {
        if (alert.classList.contains('alert-dismissible')) {
            setTimeout(() => {
                const bsAlert = new bootstrap.Alert(alert);
                bsAlert.close();
            }, 5000); // 5 segundos
        }
    });
}

// Funciones utilitarias

// Copiar texto al portapapeles
function copyToClipboard(text) {
    navigator.clipboard.writeText(text).then(function () {
        showToast('Copiado al portapapeles', 'success');
    }).catch(function () {
        // Fallback para navegadores más antiguos
        const textArea = document.createElement('textarea');
        textArea.value = text;
        document.body.appendChild(textArea);
        textArea.select();
        document.execCommand('copy');
        document.body.removeChild(textArea);
        showToast('Copiado al portapapeles', 'success');
    });
}

// Mostrar notificación toast
function showToast(message, type = 'info') {
    // Crear el elemento toast si no existe
    let toastContainer = document.getElementById('toast-container');
    if (!toastContainer) {
        toastContainer = document.createElement('div');
        toastContainer.id = 'toast-container';
        toastContainer.className = 'toast-container position-fixed top-0 end-0 p-3';
        toastContainer.style.zIndex = '1080';
        document.body.appendChild(toastContainer);
    }

    const toastId = 'toast-' + Date.now();
    const toastHTML = `
        <div id="${toastId}" class="toast align-items-center text-white bg-${type} border-0" role="alert">
            <div class="d-flex">
                <div class="toast-body">
                    ${message}
                </div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
            </div>
        </div>
    `;

    toastContainer.insertAdjacentHTML('beforeend', toastHTML);
    const toastElement = document.getElementById(toastId);
    const toast = new bootstrap.Toast(toastElement);
    toast.show();

    // Eliminar el elemento después de que se oculte
    toastElement.addEventListener('hidden.bs.toast', function () {
        toastElement.remove();
    });
}

// Confirmar acción
function confirmAction(message, callback) {
    if (confirm(message)) {
        callback();
    }
}

// Mostrar loading spinner
function showLoading(element) {
    const originalContent = element.innerHTML;
    element.innerHTML = '<span class="loading-spinner me-2"></span>Cargando...';
    element.disabled = true;

    return function () {
        element.innerHTML = originalContent;
        element.disabled = false;
    };
}

// Formatear números
function formatNumber(num) {
    return new Intl.NumberFormat('es-BO').format(num);
}

// Formatear fechas
function formatDate(date) {
    return new Intl.DateTimeFormat('es-BO', {
        year: 'numeric',
        month: '2-digit',
        day: '2-digit'
    }).format(new Date(date));
}

// Validar conexión API
async function checkAPIConnection() {
    try {
        const response = await fetch('/api/usuarios', {
            method: 'HEAD'
        });
        return response.ok;
    } catch (error) {
        console.error('Error conectando con API:', error);
        return false;
    }
}

// Funciones específicas para el sistema de reciclaje

// Calcular puntos automáticamente
function calculatePoints() {
    const materialSelect = document.getElementById('Registro_Id_Material');
    const cantidadInput = document.getElementById('Registro_CantidadKg');
    const puntosInput = document.getElementById('puntosCalculados');

    if (materialSelect && cantidadInput && puntosInput) {
        const selectedOption = materialSelect.options[materialSelect.selectedIndex];
        if (selectedOption && selectedOption.dataset.puntos && cantidadInput.value) {
            const puntosPorKg = parseFloat(selectedOption.dataset.puntos);
            const cantidad = parseFloat(cantidadInput.value);
            const puntosTotal = Math.floor(cantidad * puntosPorKg);
            puntosInput.value = formatNumber(puntosTotal) + ' puntos';
        } else {
            puntosInput.value = '0 puntos';
        }
    }
}

// Validar puntos suficientes para canje
function validatePointsForExchange() {
    const usuarioSelect = document.getElementById('Canje_Id_Usuario');
    const beneficioSelect = document.getElementById('Canje_Id_Beneficio');

    if (usuarioSelect && beneficioSelect) {
        const puntosUsuario = parseInt(usuarioSelect.options[usuarioSelect.selectedIndex]?.dataset.puntos || 0);
        const puntosBeneficio = parseInt(beneficioSelect.options[beneficioSelect.selectedIndex]?.dataset.puntos || 0);

        return puntosUsuario >= puntosBeneficio;
    }

    return false;
}

// Obtener ubicación actual
function getCurrentLocation() {
    return new Promise((resolve, reject) => {
        if (!navigator.geolocation) {
            reject(new Error('Geolocalización no soportada'));
            return;
        }

        navigator.geolocation.getCurrentPosition(
            position => {
                resolve({
                    latitude: position.coords.latitude,
                    longitude: position.coords.longitude
                });
            },
            error => {
                reject(error);
            },
            {
                enableHighAccuracy: true,
                timeout: 10000,
                maximumAge: 300000
            }
        );
    });
}

// Abrir ubicación en Google Maps
function openInGoogleMaps(lat, lng) {
    const url = `https://www.google.com/maps?q=${lat},${lng}`;
    window.open(url, '_blank');
}

// Exportar datos a CSV (función básica)
function exportToCSV(data, filename) {
    const csv = data.map(row =>
        Object.values(row).map(field =>
            typeof field === 'string' ? `"${field}"` : field
        ).join(',')
    ).join('\n');

    const blob = new Blob([csv], { type: 'text/csv' });
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = filename;
    a.click();
    window.URL.revokeObjectURL(url);
}

// Función para imprimir reportes
function printReport() {
    window.print();
}

// Detectar cuando el usuario está offline
window.addEventListener('online', function () {
    showToast('Conexión restaurada', 'success');
});

window.addEventListener('offline', function () {
    showToast('Sin conexión a internet', 'warning');
});

// auth-helper.js - Versión corregida
class AuthHelper {
    static getToken() {
        return localStorage.getItem('token');
    }

    static getUserRole() {
        return localStorage.getItem('userRole') || 'Invitado';
    }

    static getUserName() {
        return localStorage.getItem('userName') || 'Usuario';
    }

    static getUserId() {
        return localStorage.getItem('userId');
    }

    static isLoggedIn() {
        return this.getToken() !== null;
    }

    static isAdmin() {
        const role = this.getUserRole();
        return role === 'Administrador' || role === '1';
    }

    static isCajero() {
        const role = this.getUserRole();
        return role === 'Cajero' || role === '2';
    }

    static isSupervisor() {
        const role = this.getUserRole();
        return role === 'Supervisor' || role === '3';
    }

    static isGuest() {
        return this.getUserRole() === 'Invitado' || !this.isLoggedIn();
    }

    static logout() {
        localStorage.removeItem('token');
        localStorage.removeItem('userRole');
        localStorage.removeItem('userName');
        localStorage.removeItem('userId');
        window.location.href = '/login.html';
    }

    static makeAuthenticatedRequest(url, options = {}) {
        const token = this.getToken();
        if (token) {
            options.headers = {
                ...options.headers,
                'Authorization': `Bearer ${token}`,
                'Content-Type': 'application/json'
            };
        }
        return fetch(url, options);
    }

    static showHideByRole(elementId, allowedRoles) {
        const element = document.getElementById(elementId);
        if (element) {
            const userRole = this.getUserRole();
            const isAdmin = this.isAdmin();

            // Si es admin, mostrar todo
            if (isAdmin || allowedRoles.includes(userRole) || allowedRoles.includes('Administrador')) {
                element.style.display = '';
            } else {
                element.style.display = 'none';
            }
        }
    }

    static checkPageAccess(requiredRoles) {
        const userRole = this.getUserRole();
        const isAdmin = this.isAdmin();

        if (!isAdmin && !requiredRoles.includes(userRole)) {
            alert('No tienes permisos para acceder a esta página');
            window.location.href = '/Index';
        }
    }

    static updateNavbarWithUser() {
        const userName = this.getUserName();
        const userRole = this.getUserRole();
        const isLoggedIn = this.isLoggedIn();

        console.log('Updating navbar - User:', userName, 'Role:', userRole, 'LoggedIn:', isLoggedIn);

        // Elementos para invitados
        const guestOnly = document.getElementById('guest-only');
        const guestAlert = document.getElementById('guest-alert');

        // Elementos para usuarios autenticados  
        const userMenu = document.getElementById('user-menu');
        const authOnly = document.getElementById('auth-only');
        const authOnly2 = document.getElementById('auth-only-2');

        // Elementos solo para administradores
        const adminOnly = document.getElementById('admin-only');
        const adminUserMenu = document.getElementById('admin-user-menu');
        const adminDivider = document.getElementById('admin-divider');

        if (isLoggedIn) {
            // Ocultar elementos de invitado
            if (guestOnly) guestOnly.style.display = 'none';
            if (guestAlert) guestAlert.style.display = 'none';

            // Mostrar elementos de usuario autenticado
            if (userMenu) userMenu.style.display = 'block';
            if (authOnly) authOnly.style.display = 'block';
            if (authOnly2) authOnly2.style.display = 'block';

            // Actualizar información del usuario
            const currentUser = document.getElementById('currentUser');
            if (currentUser) {
                currentUser.innerHTML = `
                    <i class="fas fa-user"></i> ${userName}
                    <small class="badge bg-secondary ms-1">${userRole}</small>
                `;
            }

            // Mostrar elementos de administrador
            if (this.isAdmin()) {
                if (adminOnly) adminOnly.style.display = 'block';
                if (adminUserMenu) adminUserMenu.style.display = 'block';
                if (adminDivider) adminDivider.style.display = 'block';

                console.log('Admin elements should be visible now');
            }
        } else if (userRole === 'Invitado') {
            // Mostrar alerta de invitado
            if (guestAlert) guestAlert.style.display = 'block';
            if (guestOnly) guestOnly.style.display = 'block';

            // Ocultar elementos de usuario autenticado
            if (userMenu) userMenu.style.display = 'none';
            if (authOnly) authOnly.style.display = 'none';
            if (authOnly2) authOnly2.style.display = 'none';
            if (adminOnly) adminOnly.style.display = 'none';
        }
    }
}

// Función para verificar autenticación al cargar la página
document.addEventListener('DOMContentLoaded', function () {
    console.log('DOM loaded, initializing auth...');

    // Verificar si estamos en una página que requiere autenticación
    const currentPath = window.location.pathname;

    // Actualizar navbar con información del usuario
    setTimeout(() => {
        AuthHelper.updateNavbarWithUser();
    }, 100);

    // Debug: mostrar información del usuario
    console.log('Current user info:', {
        token: AuthHelper.getToken() ? 'Present' : 'None',
        role: AuthHelper.getUserRole(),
        name: AuthHelper.getUserName(),
        isAdmin: AuthHelper.isAdmin(),
        isLoggedIn: AuthHelper.isLoggedIn()
    });
});

// Función para cambiar contraseña
function cambiarPassword() {
    const passwordActual = prompt('Contraseña actual:');
    const passwordNueva = prompt('Nueva contraseña:');

    if (passwordActual && passwordNueva) {
        AuthHelper.makeAuthenticatedRequest('https://localhost:7211/api/auth/cambiar-password', {
            method: 'PUT',
            body: JSON.stringify({
                passwordActual: passwordActual,
                passwordNueva: passwordNueva
            })
        })
            .then(response => response.text())
            .then(data => {
                alert('Contraseña actualizada exitosamente');
            })
            .catch(error => {
                alert('Error al cambiar contraseña');
            });
    }
}