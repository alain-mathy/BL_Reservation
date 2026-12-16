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
                errorMessage: data.errorMessage ?? (response.ok ? null : 'Invalid email or password.'),
                requiresEmailVerification: data.requiresEmailVerification ?? false,
                isAccountDeleted: data.isAccountDeleted ?? false
            };
        }

        return {
            succeeded: response.ok,
            errorMessage: response.ok ? null : 'Invalid email or password.',
            requiresEmailVerification: false,
            isAccountDeleted: false
        };
    },
    logout: async function (url) {
        const response = await fetch(url, {
            method: 'POST',
            credentials: 'same-origin'
        });

        return response.ok;
    }
};
