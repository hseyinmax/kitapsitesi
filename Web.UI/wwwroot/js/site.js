document.querySelectorAll(".alert").forEach(function (alertBox) {
    setTimeout(function () { alertBox.remove(); }, 6000);
});
