document.addEventListener('DOMContentLoaded', () => {

    const imageInput = document.getElementById('imageInput');
    const imagePreview = document.getElementById('imagePreview');
    const previewImg = document.getElementById('previewImg');

    if (imageInput) {
        imageInput.addEventListener('input', function () {
            const url = this.value.trim();
            if (url) {
                previewImg.src = url;
                imagePreview.classList.remove('d-none');

                previewImg.onerror = function () {
                    imagePreview.classList.add('d-none');
                };
            } else {
                imagePreview.classList.add('d-none');
            }
        });
    }

    document.querySelectorAll('.preset-btn').forEach(button => {
        button.addEventListener('click', function (e) {
            e.preventDefault();

            const minBet = this.getAttribute('data-min');
            const maxBet = this.getAttribute('data-max');

            const minInput = document.getElementById('MinBet');
            const maxInput = document.getElementById('MaxBet');

            if (minInput) minInput.value = minBet;
            if (maxInput) maxInput.value = maxBet;

            this.classList.add('active');
            setTimeout(() => this.classList.remove('active'), 300);
        });
    });

});
