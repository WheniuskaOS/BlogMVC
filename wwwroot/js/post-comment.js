document.addEventListener("DOMContentLoaded", () => {

    const commentInput = document.getElementById("Content");

    const characterCounter = document.getElementById("comment-character-count");

    if (!commentInput || !characterCounter) {
        return;
    }

    const maxLength = commentInput.maxLength;

    function updateCharacterCount() {

        const currentLength = commentInput.value.length;

        characterCounter.textContent =
            `${currentLength} / ${maxLength} karakter`;
    }

    commentInput.addEventListener("input", updateCharacterCount);

    updateCharacterCount();

});