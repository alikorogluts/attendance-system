<script>
    document.addEventListener("DOMContentLoaded", function () {
        var currentPath = window.location.pathname;
    var menuItems = document.querySelectorAll('.menu a'); // Menü öğelerinize uygun seçici

    menuItems.forEach(function (menuItem) {
            if (menuItem.getAttribute('href') === currentPath) {
        menuItem.classList.add('active-menu-item');
            }
        });
    });
</script>
