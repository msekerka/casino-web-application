function saveGameHistoryAjax(gameId, betAmount, winAmount, resultText) {
    $.ajax({
        type: "POST",
        url: "/Player/GameHistory/Add",
        data: { gameId: gameId, betAmount: betAmount, winAmount: winAmount, result: resultText },
        dataType: "text",
        success: function () {
            if (window.updateTokenCount) window.updateTokenCount();
        },
        error: function (xhr, status, err) {
            console.error("Cannot save game history:", status, err);
        }
    });
}

$(document).ready(function () {
});
