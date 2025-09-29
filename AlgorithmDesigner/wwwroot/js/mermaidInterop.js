let initialized = false;

function ensureInitialized() {
    if (initialized) {
        return;
    }

    if (window.mermaid) {
        window.mermaid.initialize({ startOnLoad: false, securityLevel: "loose" });
        initialized = true;
    } else {
        console.error("Mermaid kütüphanesi yüklenemedi.");
    }
}

export async function renderMermaid(container, definition, uniqueId) {
    ensureInitialized();

    if (!window.mermaid) {
        return;
    }

    const renderId = uniqueId || `mermaid-${Date.now()}`;

    try {
        const { svg } = await window.mermaid.render(renderId, definition);
        container.innerHTML = svg;
    } catch (error) {
        container.innerHTML = `<pre class="error">Mermaid hatası: ${error}</pre>`;
    }
}
