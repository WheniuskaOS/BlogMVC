document.addEventListener("DOMContentLoaded", () => {

    const commentInput = document.getElementById("Content");

    const characterCounter = document.getElementById("comment-character-count");

    const validationMessage = document.getElementById("comment-validation-message");

    if (!commentInput || !characterCounter) {
        return;
    }

    const maxLength = commentInput.maxLength;

    const minLength = commentInput.minLength;

    function updateCharacterCount() {

        const currentLength = commentInput.value.length;

        // Karakter sayısını güncelle
        characterCounter.textContent =
            `${currentLength} / ${maxLength} karakter`;
        
        // Önce eski sayaç renklerini kaldır
        characterCounter.classList.remove("text-warning", "text-danger");

        // Sayaç rengini belirle
        if (currentLength >= maxLength) {

            characterCounter.classList.add("text-danger");

        } else if (currentLength >= 1800) {

            characterCounter.classList.add("text-warning");
        }

        if (!validationMessage) {
            return;
        }

        // Minimum karakter kontrolü
        if (currentLength > 0 && currentLength < minLength) {

            validationMessage.textContent =
                `Yorumunuz en az ${minLength} karakter olmalıdır.`;
            
            validationMessage.classList.remove("d-none");

        } else {

            validationMessage.textContent = "";

            validationMessage.classList.add("d-none");
        }
    }

    commentInput.addEventListener("input", updateCharacterCount);

    updateCharacterCount();
    
});