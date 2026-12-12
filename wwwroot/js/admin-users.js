document.addEventListener("DOMContentLoaded", () => {

    // Form gönderme olayını dinle
    document.addEventListener("submit", (event) => {

        const form = event.target;

        // Sadece kullanıcı silme formlarını kontrol et
        if (!form.matches(".js-delete-user-form")) {
            return;
        }

        // Silme işlemi için onay iste
        const confirmed = confirm(
            "Bu kullanıcı hesabını kalıcı olarak silmek istediğinize emin misiniz?"
        );

        // Kullanıcı onaylamazsa form gönderimini durdur
        if (!confirmed) {
            event.preventDefault();
        }
    });

});