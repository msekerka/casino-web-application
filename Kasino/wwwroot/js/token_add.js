
document.addEventListener('DOMContentLoaded', () => {

    document.querySelectorAll('.quick-amount').forEach(button => {
        button.addEventListener('click', function (e) {
            e.preventDefault();
            const amount = this.getAttribute('data-amount');
            document.getElementById('Amount').value = amount;
            document.getElementById('Type').value = 'Deposit';
        });
    });

    const $form = $('#tokenAddForm');
    if ($form.length === 0) return;

    $form.on('submit', function (e) {
        e.preventDefault();

        const rawAmount = Number($('#Amount').val() || 0);
        const type = ($('#Type').val() || '').toString().toLowerCase();
        const userId = $('#UserId').val();
        const applyAmount = (type === 'withdraw') ? -Math.abs(rawAmount) : Math.abs(rawAmount);

        $.ajax({
            type: "POST",
            url: "/Player/GetCurrentTokens/ApplyGameResult",
            data: { amount: applyAmount, userId: userId },
            success: function () {
                if (window.updateTokenCount) window.updateTokenCount();
                $form.off('submit');
                $form.submit();
            },
            error: function () {
                $form.off('submit');
                $form.submit();
            }
        });
    });
});
