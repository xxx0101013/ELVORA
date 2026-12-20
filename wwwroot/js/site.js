document.addEventListener("DOMContentLoaded", function () {
    const navToggle = document.getElementById("navToggle");
    const navLinks = document.getElementById("navLinks");

    if (navToggle && navLinks) {
        navToggle.addEventListener("click", function () {
            const isOpen = navLinks.classList.toggle("open");
            navToggle.setAttribute("aria-expanded", isOpen);
        });
    }

    // Проверка дат бронирования
    const checkIn = document.getElementById("CheckIn");
    const checkOut = document.getElementById("CheckOut");

    if (checkIn && checkOut) {
        checkIn.addEventListener("change", function () {
            checkOut.min = checkIn.value;

            if (checkOut.value && checkOut.value <= checkIn.value) {
                checkOut.value = "";
            }
        });
    }
});
