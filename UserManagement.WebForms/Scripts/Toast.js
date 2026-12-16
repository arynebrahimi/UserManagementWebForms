(function (window) {
    "use strict";

    window.showToast = function (message, type) {

        const allowedTypes = ["success", "error", "warning"];

        type = allowedTypes.includes(type) ? type : "success";

        const toastConfig = {
            success: {
                title: "Success",
                icon: "✓"
            },
            error: {
                title: "Error",
                icon: "✕"
            },
            warning: {
                title: "Warning",
                icon: "⚠"
            }
        };

        // Remove previous toast
        const previousToast = document.querySelector(".toast-message");

        if (previousToast) {
            previousToast.remove();
        }

        // Create toast container
        const toast = document.createElement("div");
        toast.className = "toast-message toast-" + type;
        toast.setAttribute("role", type === "error" ? "alert" : "status");
        toast.setAttribute("aria-live", "polite");

        // Create icon
        const icon = document.createElement("div");
        icon.className = "toast-icon";
        icon.textContent = toastConfig[type].icon;

        // Create content
        const content = document.createElement("div");
        content.className = "toast-content";

        const title = document.createElement("span");
        title.className = "toast-title";
        title.textContent = toastConfig[type].title;

        const description = document.createElement("span");
        description.className = "toast-description";
        description.textContent = message;

        content.appendChild(title);
        content.appendChild(description);

        // Create close button
        const closeButton = document.createElement("button");
        closeButton.className = "toast-close";
        closeButton.type = "button";
        closeButton.textContent = "×";
        closeButton.setAttribute("aria-label", "Close notification");

        toast.appendChild(icon);
        toast.appendChild(content);
        toast.appendChild(closeButton);

        document.body.appendChild(toast);

        let timeout;

        function hideToast() {
            clearTimeout(timeout);

            toast.classList.add("toast-hide");

            toast.addEventListener("animationend", function () {
                toast.remove();
            }, { once: true });
        }

        closeButton.addEventListener("click", hideToast);

        timeout = setTimeout(hideToast, 4500);
    };

})(window);
