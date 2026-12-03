// Verificación biométrica con WebAuthn (huella, rostro, Windows Hello o el celular).
// El navegador habla con el lector de huella; este archivo solo convierte los datos y los envía al servidor.
// La huella NUNCA sale del dispositivo: el servidor recibe solo una firma digital.
window.RutaWebAuthn = (function () {
    'use strict';

    // base64url <-> bytes (WebAuthn trabaja con bytes; el servidor con texto base64url)
    function toBytes(b64url) {
        var b64 = b64url.replace(/-/g, '+').replace(/_/g, '/');
        while (b64.length % 4) b64 += '=';
        var bin = atob(b64), bytes = new Uint8Array(bin.length);
        for (var i = 0; i < bin.length; i++) bytes[i] = bin.charCodeAt(i);
        return bytes.buffer;
    }
    function toB64url(buffer) {
        var bytes = new Uint8Array(buffer), bin = '';
        for (var i = 0; i < bytes.length; i++) bin += String.fromCharCode(bytes[i]);
        return btoa(bin).replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/, '');
    }

    // Token antiforgery de la página (todo POST lo necesita).
    function token() {
        var input = document.querySelector('input[name="__RequestVerificationToken"]');
        return input ? input.value : '';
    }

    async function post(url, body) {
        var response = await fetch(url, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': token() },
            body: JSON.stringify(body || {})
        });
        if (!response.ok) throw new Error('El servidor respondió ' + response.status + '.');
        return response.json();
    }

    // Mensajes claros para los errores típicos del navegador.
    function friendly(error) {
        if (error && error.name === 'NotAllowedError') return 'Se canceló o se agotó el tiempo. Vuelve a intentarlo y pon tu huella cuando el sistema lo pida (o usa tu contraseña).';
        if (error && error.name === 'NotSupportedError') return 'Este dispositivo no tiene lector de huella ni Windows Hello. Abre Ruta Europa en el navegador de tu celular y registra ahí tu huella.';
        if (error && error.name === 'InvalidStateError') return 'Este dispositivo ya está registrado en tu cuenta.';
        if (error && error.name === 'SecurityError') return 'El navegador bloqueó la operación: la huella solo funciona con https (o en localhost). En el celular, abre la app con la dirección https del túnel.';
        return (error && error.message) || 'No se pudo completar la verificación.';
    }

    function credentialList(list) {
        return (list || []).map(function (c) { return { type: c.type, id: toBytes(c.id) }; });
    }

    // Registrar una llave nueva (la huella de este dispositivo) en la cuenta del usuario.
    // mode: "device" (esta PC) o "phone" (el celular, escaneando un QR).
    async function register(deviceName, mode) {
        var o = await post('/Security/RegisterOptions?mode=' + encodeURIComponent(mode || 'device'));
        var credential = await navigator.credentials.create({
            publicKey: {
                challenge: toBytes(o.challenge),
                rp: o.rp,
                user: { id: toBytes(o.user.id), name: o.user.name, displayName: o.user.displayName },
                pubKeyCredParams: o.pubKeyCredParams,
                timeout: o.timeout,
                attestation: o.attestation,
                authenticatorSelection: o.authenticatorSelection,
                excludeCredentials: credentialList(o.excludeCredentials),
                hints: o.hints   // los navegadores que no lo conocen simplemente lo ignoran
            }
        });
        var r = credential.response;
        if (!r.getPublicKey || !r.getAuthenticatorData) throw new Error('Tu navegador es muy antiguo para registrar huellas. Actualiza Chrome, Edge, Safari o Firefox.');
        return post('/Security/RegisterComplete', {
            id: toB64url(credential.rawId),
            clientDataJson: toB64url(r.clientDataJSON),
            authenticatorData: toB64url(r.getAuthenticatorData()),
            publicKey: toB64url(r.getPublicKey()),
            publicKeyAlgorithm: r.getPublicKeyAlgorithm(),
            deviceName: deviceName
        });
    }

    // Poner la huella para entrar o para verificar (firma el desafío del servidor).
    async function assert(optionsUrl, completeUrl, extra) {
        var o = await post(optionsUrl, extra);
        var credential = await navigator.credentials.get({
            publicKey: {
                challenge: toBytes(o.challenge),
                rpId: o.rpId,
                timeout: o.timeout,
                userVerification: o.userVerification,
                allowCredentials: credentialList(o.allowCredentials)
            }
        });
        var r = credential.response;
        return post(completeUrl, {
            id: toB64url(credential.rawId),
            clientDataJson: toB64url(r.clientDataJSON),
            authenticatorData: toB64url(r.authenticatorData),
            signature: toB64url(r.signature),
            userHandle: r.userHandle ? toB64url(r.userHandle) : null
        });
    }

    // Conecta un botón: muestra "Esperando tu huella…", ejecuta la acción y muestra el resultado.
    function bind(button, statusEl, action) {
        if (!button) return;
        if (!window.PublicKeyCredential) {
            button.disabled = true;
            if (statusEl) statusEl.textContent = 'Este navegador no permite huella / llaves de acceso.';
            return;
        }
        button.addEventListener('click', async function () {
            button.disabled = true;
            if (statusEl) { statusEl.className = 'small text-muted'; statusEl.textContent = '👆 Esperando tu huella…'; }
            try {
                var result = await action();
                if (result.ok) {
                    if (statusEl) { statusEl.className = 'small text-success'; statusEl.textContent = result.message || '✔ Verificado.'; }
                    if (result.redirect) window.location.href = result.redirect;
                    else setTimeout(function () { window.location.reload(); }, 900);
                } else {
                    if (statusEl) { statusEl.className = 'small text-danger'; statusEl.textContent = result.message; }
                    button.disabled = false;
                }
            } catch (e) {
                if (statusEl) { statusEl.className = 'small text-danger'; statusEl.textContent = friendly(e); }
                button.disabled = false;
            }
        });
    }

    // ¿Este navegador/PC puede usar el celular por QR? El QR ("transporte híbrido") necesita BLUETOOTH en la PC:
    // así se comprueba que el celular está cerca. Sin Bluetooth el celular se queda "conectando" para siempre.
    // getClientCapabilities() existe en Chrome/Edge recientes; si no existe, devolvemos null (no se sabe).
    async function canUsePhone() {
        try {
            if (!window.PublicKeyCredential || !PublicKeyCredential.getClientCapabilities) return null;
            var caps = await PublicKeyCredential.getClientCapabilities();
            return typeof caps.hybridTransport === 'boolean' ? caps.hybridTransport : null;
        } catch (e) { return null; }
    }

    return {
        supported: !!window.PublicKeyCredential,
        canUsePhone: canUsePhone,
        // ¿Esta PC tiene Windows Hello (huella, rostro o PIN) listo? Es una función estándar de WebAuthn.
        canUseThisDevice: async function () {
            try { return window.PublicKeyCredential ? await PublicKeyCredential.isUserVerifyingPlatformAuthenticatorAvailable() : false; }
            catch (e) { return null; }
        },
        register: register,
        login: function (email) { return assert('/Access/BiometricOptions', '/Access/BiometricLogin', { email: email || null }); },
        verify: function (returnUrl) { return assert('/Security/VerifyOptions', '/Security/VerifyComplete?returnUrl=' + encodeURIComponent(returnUrl || '/'), {}); },
        bind: bind
    };
})();
