function saveBetAjax(gameId, amount, potentialWin, status) {
    $.ajax({
        type: "POST",
        url: "/Player/Bet/Save",
        data: {
            gameId: gameId,
            amount: amount,
            potentialWin: potentialWin || 0,
            status: status || 'Finished'
        },
        dataType: "text",
        success: function () {
            if (window.updateTokenCount) window.updateTokenCount();
        },
        error: function () {
            console.error('Cannot save bet');
        }
    });
}
