(function () {
    "use strict";

    var root = document.documentElement;

    function setLoading(button, loading) {
        if (!button) {
            return;
        }

        var label = button.querySelector(".nh-btn-label");

        if (loading) {
            if (label && button.dataset.loadingText) {
                button.dataset.originalText = label.textContent;
                label.textContent = button.dataset.loadingText;
            }
            button.classList.add("is-loading");
            button.setAttribute("aria-busy", "true");
            button.setAttribute("aria-disabled", "true");
        } else {
            if (label && button.dataset.originalText) {
                label.textContent = button.dataset.originalText;
            }
            button.classList.remove("is-loading");
            button.removeAttribute("aria-busy");
            button.removeAttribute("aria-disabled");
            button.disabled = false;
        }
    }

    function startPageLoading() {
        root.classList.add("nh-loading");
    }

    function stopPageLoading() {
        root.classList.remove("nh-loading");
    }

    var confirmDialog = document.getElementById("nh-confirm-dialog");
    var pendingConfirm = null;

    function openConfirm(options, onConfirm, trigger) {
        if (!confirmDialog || typeof confirmDialog.showModal !== "function") {
            if (window.confirm((options.title ? options.title + "\n\n" : "") + (options.message || ""))) {
                onConfirm();
            }
            return;
        }

        confirmDialog.querySelector("#nh-confirm-title").textContent = options.title || "Are you sure?";
        confirmDialog.querySelector("#nh-confirm-message").textContent = options.message || "";
        var confirmButton = confirmDialog.querySelector("[data-dialog-confirm]");
        confirmButton.textContent = options.button || "Confirm";
        confirmButton.classList.toggle("nh-btn-danger", options.danger === true);
        confirmButton.classList.toggle("nh-btn-primary", options.danger !== true);

        pendingConfirm = { run: onConfirm, trigger: trigger };
        confirmDialog.showModal();
        confirmDialog.querySelector("[data-dialog-cancel]").focus();
    }

    function closeConfirm(confirmed) {
        if (!confirmDialog || !pendingConfirm) {
            return;
        }

        var pending = pendingConfirm;
        pendingConfirm = null;
        confirmDialog.close();

        if (confirmed) {
            pending.run();
        } else if (pending.trigger && typeof pending.trigger.focus === "function") {
            pending.trigger.focus();
        }
    }

    function confirmOptions(element) {
        return {
            title: element.dataset.confirmTitle,
            message: element.dataset.confirm,
            button: element.dataset.confirmButton,
            danger: element.hasAttribute("data-confirm-danger")
        };
    }

    if (confirmDialog) {
        confirmDialog.addEventListener("click", function (event) {
            if (event.target.closest("[data-dialog-confirm]")) {
                closeConfirm(true);
            } else if (event.target.closest("[data-dialog-cancel]") || event.target === confirmDialog) {
                closeConfirm(false);
            }
        });

        confirmDialog.addEventListener("cancel", function (event) {
            event.preventDefault();
            closeConfirm(false);
        });
    }

    document.addEventListener("submit", function (event) {
        var form = event.target;
        if (!(form instanceof HTMLFormElement) || !form.hasAttribute("data-confirm")) {
            return;
        }

        if (form.dataset.confirmed === "true") {
            delete form.dataset.confirmed;
            return;
        }

        event.preventDefault();
        event.stopImmediatePropagation();
        var submitter = event.submitter || null;
        openConfirm(confirmOptions(form), function () {
            form.dataset.confirmed = "true";
            if (typeof form.requestSubmit === "function") {
                form.requestSubmit(submitter);
            } else {
                form.submit();
            }
        }, submitter);
    }, true);

    document.addEventListener("click", function (event) {
        var link = event.target.closest("a[data-confirm]");
        if (!link) {
            return;
        }

        event.preventDefault();
        openConfirm(confirmOptions(link), function () {
            startPageLoading();
            window.location.href = link.href;
        }, link);
    }, true);

    document.addEventListener("submit", function (event) {
        var form = event.target;
        if (!(form instanceof HTMLFormElement) || event.defaultPrevented) {
            return;
        }

        if (!form.hasAttribute("data-loading")) {
            return;
        }

        if (form.dataset.submitting === "true") {
            event.preventDefault();
            return;
        }

        form.dataset.submitting = "true";
        form.setAttribute("aria-busy", "true");
        startPageLoading();

        var button = event.submitter || form.querySelector("[type='submit']");
        setLoading(button, true);
        window.setTimeout(function () {
            if (button) {
                button.disabled = true;
            }
        }, 0);
    });

    document.addEventListener("click", function (event) {
        if (event.defaultPrevented || event.button !== 0 || event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) {
            return;
        }

        var link = event.target.closest("a[href]");
        if (!link || link.target === "_blank" || link.hasAttribute("download") || link.hasAttribute("data-confirm")) {
            return;
        }

        var url;
        try {
            url = new URL(link.href, window.location.href);
        } catch (e) {
            return;
        }

        if (url.origin !== window.location.origin || (url.pathname === window.location.pathname && url.hash)) {
            return;
        }

        startPageLoading();
    });

    window.addEventListener("pageshow", function () {
        stopPageLoading();
        document.querySelectorAll("form[data-loading]").forEach(function (form) {
            delete form.dataset.submitting;
            form.removeAttribute("aria-busy");
            form.querySelectorAll(".nh-btn.is-loading").forEach(function (button) {
                setLoading(button, false);
            });
        });
    });

    document.addEventListener("click", function (event) {
        var toggle = event.target.closest("[data-toggle-password]");
        if (!toggle) {
            return;
        }

        var input = document.getElementById(toggle.getAttribute("data-toggle-password"));
        if (!input) {
            return;
        }

        var show = input.type === "password";
        input.type = show ? "text" : "password";
        toggle.textContent = show ? "Hide" : "Show";
        toggle.setAttribute("aria-pressed", show ? "true" : "false");
        toggle.setAttribute("aria-label", show ? "Hide password" : "Show password");
        input.focus();
    });

    var passwordRules = {
        length: function (v) { return v.length >= 8; },
        upper: function (v) { return /[A-Z]/.test(v); },
        lower: function (v) { return /[a-z]/.test(v); },
        digit: function (v) { return /\d/.test(v); },
        symbol: function (v) { return /[^A-Za-z0-9]/.test(v); }
    };

    document.addEventListener("input", function (event) {
        var input = event.target;
        if (!(input instanceof HTMLInputElement) || !input.dataset.passwordRules) {
            return;
        }

        var list = document.getElementById(input.dataset.passwordRules);
        if (!list) {
            return;
        }

        list.querySelectorAll("[data-rule]").forEach(function (item) {
            var check = passwordRules[item.dataset.rule];
            item.classList.toggle("met", !!check && check(input.value));
        });
    });

    function dismissAlert(alert) {
        if (!alert || alert.classList.contains("is-hiding")) {
            return;
        }

        alert.classList.add("is-hiding");
        window.setTimeout(function () {
            alert.remove();
        }, 200);
    }

    document.addEventListener("click", function (event) {
        var close = event.target.closest("[data-dismiss-alert]");
        if (close) {
            dismissAlert(close.closest(".nh-alert"));
        }
    });

    document.querySelectorAll("[data-autodismiss]").forEach(function (alert) {
        var delay = parseInt(alert.dataset.autodismiss, 10);
        if (delay > 0) {
            window.setTimeout(function () {
                dismissAlert(alert);
            }, delay);
        }
    });

    function setNav(open, returnFocus) {
        var app = document.getElementById("nh-app");
        var toggle = document.querySelector("[data-nav-toggle]");
        if (!app) {
            return;
        }

        app.classList.toggle("nav-open", open);
        if (toggle) {
            toggle.setAttribute("aria-expanded", open ? "true" : "false");
            toggle.setAttribute("aria-label", open ? "Close menu" : "Open menu");
        }

        if (open) {
            var first = document.querySelector("#nh-sidebar a");
            if (first) {
                window.setTimeout(function () {
                    first.focus();
                }, 50);
            }
        } else if (returnFocus && toggle) {
            toggle.focus();
        }
    }

    var desktopQuery = window.matchMedia("(min-width: 992px)");
    var onBreakpoint = function (event) {
        if (event.matches) {
            setNav(false, false);
        }
    };
    if (typeof desktopQuery.addEventListener === "function") {
        desktopQuery.addEventListener("change", onBreakpoint);
    }

    document.addEventListener("click", function (event) {
        if (event.target.closest("[data-nav-toggle]")) {
            var app = document.getElementById("nh-app");
            setNav(!(app && app.classList.contains("nav-open")));
            return;
        }

        if (event.target.closest("[data-nav-close]")) {
            setNav(false, true);
        }
    });

    document.addEventListener("keydown", function (event) {
        if (event.key === "Escape") {
            var app = document.getElementById("nh-app");
            if (app && app.classList.contains("nav-open")) {
                setNav(false, true);
            }
        }
    });

    document.addEventListener("click", function (event) {
        var back = event.target.closest("[data-history-back]");
        if (!back) {
            return;
        }

        event.preventDefault();
        if (window.history.length > 1) {
            window.history.back();
        } else {
            window.location.href = "/";
        }
    });

    var sessionSeconds = parseInt(document.body.dataset.sessionTimeout || "0", 10);
    var sessionDialog = document.getElementById("nh-session-dialog");

    if (sessionSeconds > 0 && sessionDialog && typeof sessionDialog.showModal === "function") {
        var warnBefore = Math.min(120, Math.floor(sessionSeconds / 4));
        var expiresAt = 0;
        var warnTimer = null;
        var tickTimer = null;
        var countdown = sessionDialog.querySelector("[data-session-countdown]");
        var sessionForm = sessionDialog.querySelector("[data-session-form]");

        var expired = false;
        var expireSession = function () {
            if (expired) {
                return;
            }

            expired = true;
            window.clearTimeout(warnTimer);
            window.clearInterval(tickTimer);
            var returnUrl = window.location.pathname + window.location.search;
            var target = "/Login?expired=true&returnUrl=" + encodeURIComponent(returnUrl);
            var signout = document.querySelector("[data-signout-form]");
            var go = function () {
                window.location.href = target;
            };

            if (!signout || typeof fetch !== "function") {
                go();
                return;
            }

            fetch(signout.action, {
                method: "POST",
                body: new FormData(signout),
                credentials: "same-origin",
                redirect: "manual"
            }).then(go, go);
        };

        var formatRemaining = function (ms) {
            var total = Math.max(0, Math.ceil(ms / 1000));
            var minutes = Math.floor(total / 60);
            var seconds = total % 60;
            return minutes + ":" + (seconds < 10 ? "0" : "") + seconds;
        };

        var tick = function () {
            var remaining = expiresAt - Date.now();
            if (countdown) {
                countdown.textContent = formatRemaining(remaining);
            }
            if (remaining <= 0) {
                expireSession();
            }
        };

        var showWarning = function () {
            tick();
            if (!sessionDialog.open) {
                sessionDialog.showModal();
                var stay = sessionDialog.querySelector("[data-session-stay]");
                if (stay) {
                    stay.focus();
                }
            }
            tickTimer = window.setInterval(tick, 1000);
        };

        var startSessionTimer = function () {
            window.clearTimeout(warnTimer);
            window.clearInterval(tickTimer);
            expiresAt = Date.now() + sessionSeconds * 1000;
            warnTimer = window.setTimeout(showWarning, (sessionSeconds - warnBefore) * 1000);
        };

        sessionDialog.addEventListener("cancel", function (event) {
            event.preventDefault();
        });

        sessionForm.addEventListener("submit", function (event) {
            event.preventDefault();
            var stay = sessionDialog.querySelector("[data-session-stay]");
            setLoading(stay, true);

            fetch(sessionForm.action, {
                method: "POST",
                body: new FormData(sessionForm),
                credentials: "same-origin",
                headers: { "X-Requested-With": "XMLHttpRequest" },
                redirect: "manual"
            }).then(function (response) {
                setLoading(stay, false);
                if (response.status === 204) {
                    sessionDialog.close();
                    startSessionTimer();
                } else {
                    expireSession();
                }
            }).catch(function () {
                setLoading(stay, false);
                expireSession();
            });
        });

        sessionDialog.querySelector("[data-session-signout]").addEventListener("click", function () {
            var signout = document.querySelector("[data-signout-form]");
            if (signout) {
                signout.dataset.confirmed = "true";
                signout.submit();
            } else {
                expireSession();
            }
        });

        startSessionTimer();
    }

    function enhanceTables() {
        document.querySelectorAll("table.ac-table").forEach(function (table) {
            if (table.dataset.stackReady === "true") {
                return;
            }

            var headers = Array.prototype.map.call(table.querySelectorAll("thead th"), function (th) {
                return th.textContent.replace(/\s+/g, " ").trim();
            });

            table.setAttribute("role", "table");
            table.querySelectorAll("thead, tbody").forEach(function (group) {
                group.setAttribute("role", "rowgroup");
            });
            table.querySelectorAll("tr").forEach(function (row) {
                row.setAttribute("role", "row");
            });
            table.querySelectorAll("thead th").forEach(function (th) {
                th.setAttribute("role", "columnheader");
            });
            table.querySelectorAll("tbody tr").forEach(function (row) {
                Array.prototype.forEach.call(row.children, function (cell, index) {
                    cell.setAttribute("role", "cell");
                    if (!cell.hasAttribute("data-label")) {
                        cell.setAttribute("data-label", headers[index] || "");
                    }
                });
            });

            table.classList.add("nh-table-stack");
            table.dataset.stackReady = "true";
        });
    }

    function labelScrollRegions() {
        document.querySelectorAll(".ac-card-body, .map-view-container").forEach(function (region) {
            var scrolls = region.scrollWidth > region.clientWidth + 1;

            if (scrolls && !region.hasAttribute("tabindex")) {
                var heading = region.closest(".ac-card, .dash-card, .nh-panel");
                heading = heading ? heading.querySelector("h2") : null;
                region.setAttribute("tabindex", "0");
                region.setAttribute("role", "region");
                region.setAttribute("aria-label", (heading ? heading.textContent.trim() : "Content") + ", scrollable");
                region.dataset.scrollRegion = "true";
            } else if (!scrolls && region.dataset.scrollRegion === "true") {
                region.removeAttribute("tabindex");
                region.removeAttribute("role");
                region.removeAttribute("aria-label");
                delete region.dataset.scrollRegion;
            }
        });
    }

    enhanceTables();
    labelScrollRegions();

    var resizeTimer = null;
    window.addEventListener("resize", function () {
        window.clearTimeout(resizeTimer);
        resizeTimer = window.setTimeout(labelScrollRegions, 150);
    });

    window.NewtonHouseUI = {
        setLoading: setLoading,
        confirm: openConfirm,
        startPageLoading: startPageLoading,
        stopPageLoading: stopPageLoading
    };
})();
