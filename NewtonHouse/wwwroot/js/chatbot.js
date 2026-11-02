document.addEventListener("DOMContentLoaded", () => {
    const toggleBtn = document.getElementById("nh-chatbot-toggle");
    const closeBtn = document.getElementById("nh-chatbot-close");
    const panel = document.getElementById("nh-chatbot-panel");
    const form = document.getElementById("nh-chatbot-form");
    const input = document.getElementById("nh-chatbot-input");
    const messages = document.getElementById("nh-chatbot-messages");

    if (!toggleBtn || !panel || !form || !input || !messages) return;

    toggleBtn.addEventListener("click", () => {
        const isHidden = panel.style.display === "none" || panel.style.display === "";
        panel.style.display = isHidden ? "flex" : "none";
        if (isHidden) {
            input.focus();
        }
    });

    if (closeBtn) {
        closeBtn.addEventListener("click", () => {
            panel.style.display = "none";
        });
    }

    function appendMessage(text, isUser, suggestedRoute, actionLabel) {
        const wrapper = document.createElement("div");
        wrapper.style.marginBottom = "10px";
        wrapper.style.textAlign = isUser ? "right" : "left";

        const bubble = document.createElement("div");
        bubble.style.display = "inline-block";
        bubble.style.padding = "8px 12px";
        bubble.style.borderRadius = "12px";
        bubble.style.maxWidth = "85%";
        bubble.style.fontSize = "0.9rem";
        bubble.style.backgroundColor = isUser ? "#1b365d" : "#f1f3f5";
        bubble.style.color = isUser ? "#ffffff" : "#212529";
        bubble.textContent = text;

        wrapper.appendChild(bubble);

        if (!isUser && suggestedRoute) {
            const btnWrap = document.createElement("div");
            btnWrap.style.marginTop = "6px";

            const link = document.createElement("a");
            link.href = suggestedRoute;
            link.className = "btn btn-sm btn-outline-primary";
            link.textContent = actionLabel || `Go to ${suggestedRoute}`;
            btnWrap.appendChild(link);
            wrapper.appendChild(btnWrap);
        }

        messages.appendChild(wrapper);
        messages.scrollTop = messages.scrollHeight;
    }

    form.addEventListener("submit", async (e) => {
        e.preventDefault();
        const query = input.value.trim();
        if (!query) return;

        appendMessage(query, true);
        input.value = "";

        // Add thinking indicator
        const typingWrapper = document.createElement("div");
        typingWrapper.id = "nh-chatbot-typing";
        typingWrapper.style.marginBottom = "10px";
        typingWrapper.style.textAlign = "left";

        const typingBubble = document.createElement("div");
        typingBubble.style.display = "inline-block";
        typingBubble.style.padding = "6px 12px";
        typingBubble.style.borderRadius = "12px";
        typingBubble.style.fontSize = "0.85rem";
        typingBubble.style.backgroundColor = "#f1f3f5";
        typingBubble.style.color = "#6c757d";
        typingBubble.innerHTML = "<em>Thinking...</em>";
        typingWrapper.appendChild(typingBubble);
        messages.appendChild(typingWrapper);
        messages.scrollTop = messages.scrollHeight;

        try {
            const response = await fetch("/api/chatbot", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({ message: query })
            });

            typingWrapper.remove();

            if (!response.ok) {
                appendMessage("Could not process your request right now. Please try again.", false);
                return;
            }

            const result = await response.json();
            const botData = (result && result.data) ? result.data : result;

            appendMessage(
                botData?.reply || "I can help you navigate across the portal.",
                false,
                botData?.suggestedRoute,
                botData?.actionLabel
            );
        } catch {
            typingWrapper.remove();
            appendMessage("Assistant is momentarily unavailable. Please check the side navigation menu.", false);
        }
    });
});
