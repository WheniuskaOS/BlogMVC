document.addEventListener("DOMContentLoaded", () => {
    const table = document.getElementById("comments-table");
    const alertContainer = document.getElementById("alert-container");

    // Sayfada tablo yoksa (hiç yorum yoksa) kodu çalıştırma
    if (!table) return;

    // 1. EVENT DELEGATION (Olay Delegasyonu)
    // Her butona ayrı ayrı click eventi bağlamak yerine, tüm tabloyu dinliyoruz.
    table.addEventListener("click", async (event) => {
        // Tıklanan element veya ebeveyni '.btn-delete-comment' sınıfına sahip mi?
        const deleteBtn = event.target.closest(".btn-delete-comment");
        if (!deleteBtn) return;

        // Butonun üzerindeki data-id değerini al
        const commentId = deleteBtn.dataset.id;

        if (!confirm("Bu yorumu silmek istediğinize emin misiniz?")) {
            return;
        }

        await deleteCommentAsync(commentId, deleteBtn);
    });

    // 2. SUNUCUYA ASENKRON İSTEK ATAN FONKSİYON
    async function deleteCommentAsync(commentId, buttonElement) {
        // Sayfadaki AntiForgeryToken değerini oku
        const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
        const token = tokenInput ? tokenInput.value : "";

        // Kullanıcı çift tıklamasın diye butonu kilitle ve yükleniyor durumu ver
        const originalText = buttonElement.textContent;
        buttonElement.disabled = true;
        buttonElement.textContent = "Siliniyor...";

        try {
            const response = await fetch(`/Admin/Comments/Delete/${commentId}`, {
                method: "POST",
                headers: {
                    // ASP.NET Core [ValidateAntiForgeryToken] bu başlığı kontrol eder
                    "RequestVerificationToken": token,
                    "X-Requested-With": "XMLHttpRequest"
                }
            });

            const data = await response.json();

            if (response.ok && data.success) {
                // 3. DOM MANİPÜLASYONU: Satırı animasyonla kaldır
                const row = document.getElementById(`comment-row-${commentId}`);
                if (row) {
                    row.style.transition = "opacity 0.3s ease, transform 0.3s ease";
                    row.style.opacity = "0";
                    row.style.transform = "translateX(20px)";

                    setTimeout(() => {
                        row.remove();
                        checkIfTableEmpty();
                    }, 300);
                }

                showAlert(data.message, "success");
            } else {
                showAlert(data.message || "Silme işlemi başarısız oldu.", "danger");
                resetButton(buttonElement, originalText);
            }
        } catch (error) {
            console.error("Hata:", error);
            showAlert("Sunucu ile iletişim kurulurken bir hata oluştu.", "danger");
            resetButton(buttonElement, originalText);
        }
    }

    // 4. YARDIMCI FONKSİYONLAR
    function resetButton(button, text) {
        button.disabled = false;
        button.textContent = text;
    }

    function showAlert(message, type) {
        alertContainer.innerHTML = `
            <div class="alert alert-${type} alert-dismissible fade show" role="alert">
                ${message}
                <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Kapat"></button>
            </div>
        `;
    }

    // Son yorum da silindiyse boş durum mesajını göster
    function checkIfTableEmpty() {
        const tbody = table.querySelector("tbody");
        if (tbody && tbody.children.length === 0) {
            const wrapper = document.getElementById("comments-table-wrapper");
            wrapper.innerHTML = `
                <p class="text-muted text-center my-3">
                    Henüz herhangi bir yorum bulunmuyor.
                </p>
            `;
        }
    }
});
