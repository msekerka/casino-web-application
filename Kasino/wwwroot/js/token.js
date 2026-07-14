function ApplyGameResult(amount, urlAction, outElementId, userId) {
    $.ajax({
        type: "POST",
        url: urlAction,
        data: { amount: amount, userId: userId },
        dataType: "text",
        success: function () {
            UpdateTokenCount('/Player/GetCurrentTokens/GetCurrent', outElementId);
        },
        error: function () {
            $(outElementId).text('0');
        }
    });
}

function UpdateTokenCount(urlAction, outElementId) {
    $.ajax({
        type: "GET",
        url: urlAction,
        dataType: "json",
        success: function (data) {
            ChangeTokenInfo(outElementId, data.tokens);
        },
        error: function () {
            $(outElementId).text('0');
        }
    });
}

function ChangeTokenInfo(outElementId, tokens) {
    $(outElementId).text(tokens);
}

$(document).ready(function () {
    UpdateTokenCount('/Player/GetCurrentTokens/GetCurrent', '#tokenCount');
});
