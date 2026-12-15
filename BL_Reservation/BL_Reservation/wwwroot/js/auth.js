window.authHelper = {
    login: async function (url, payload) {
        const response = await fetch(url, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            credentials: 'same-origin',
            body: JSON.stringify(payload)
        });

        let data = null;
        try {
            data = await response.json();
        } catch {
            // Ignore if response body is empty
        }

        if (typeof data === 'object' && data !== null) {
            return {
                succeeded: data.succeeded ?? response.ok,
                errorMessage: data.errorMessage ?? (response.ok ? null : 'Invalid email or password.')
            };
        }

        return {
            succeeded: response.ok,
            errorMessage: response.ok ? null : 'Invalid email or password.'
        };
    },
    logout: async function (url) {
        const response = await fetch(url, {
            method: 'POST',
            credentials: 'same-origin'
        });

        return response.ok;
    },
    updateProfile: async function (url, data) {
        const response = await fetch(url, {
            method: 'PUT',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(data)
        });
        return response.ok;
    }
};
