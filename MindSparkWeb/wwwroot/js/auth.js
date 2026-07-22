window.msAuth = {
    login: async function(model) {
        const response = await fetch('/api/account/login', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            credentials: 'same-origin',
            body: JSON.stringify(model)
        });
        if (response.ok) return { success: true };
        const err = await response.json().catch(() => ({ error: 'Login failed' }));
        return { success: false, error: err.error || 'Login failed' };
    },
    register: async function(model) {
        const response = await fetch('/api/account/register', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            credentials: 'same-origin',
            body: JSON.stringify(model)
        });
        if (response.ok) return { success: true };
        const err = await response.json().catch(() => ({ error: 'Registration failed' }));
        return { success: false, error: err.error || 'Registration failed' };
    },
    logout: async function() {
        await fetch('/api/account/logout', {
            method: 'POST',
            credentials: 'same-origin'
        });
    }
};
