document.addEventListener("DOMContentLoaded", () => {

    // Form gönderme olayını dinle
    document.addEventListener("submit", (event) => {

        const form = event.target;

        // Sadece blog yazısı silme formunu kontrol et
        if (!form.matches(".js-delete-post-form")) {
            return;
        }

        // Silme işlemi için kullanıcıdan onay iste
        const confirmed = confirm(
            "Bu blog yazısını kalıcı olarak silmek istediğinize emin misiniz?"
        );

        // Kullanıcı onaylamazsa form gönderimini durdur
        if (!confirmed) {
            event.preventDefault();
        }
    });

});