document.addEventListener("DOMContentLoaded", function () {

    // #region Mobil yönetim menüsü
    const sidebar = document.getElementById("adminSidebar");
    const overlay = document.getElementById("adminSidebarOverlay");

    const openButton = document.getElementById("adminSidebarOpen");
    const closeButton = document.getElementById("adminSidebarClose");

    function openSidebar() {
        sidebar?.classList.add("is-open");
        overlay?.classList.add("is-open");
        openButton?.setAttribute("aria-expanded", "true");
        document.body.classList.add("admin-sidebar-open");
    }

    function closeSidebar() {
        sidebar?.classList.remove("is-open");
        overlay?.classList.remove("is-open");
        openButton?.setAttribute("aria-expanded", "false");
        document.body.classList.remove("admin-sidebar-open");
    }

    openButton?.addEventListener("click", openSidebar);
    closeButton?.addEventListener("click", closeSidebar);
    overlay?.addEventListener("click", closeSidebar);

    document.addEventListener("keydown", function (event) {
        if (event.key === "Escape") {
            closeSidebar();
        }
    });
    // #endregion

});