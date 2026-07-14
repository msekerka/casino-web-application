document.addEventListener('DOMContentLoaded', () => {

    let totalRolls = 0;
    let wins = 0;
    let losses = 0;
    let totalProfit = 0;

    const diceIcons = [
        'bi-dice-1',
        'bi-dice-2',
        'bi-dice-3',
        'bi-dice-4',
        'bi-dice-5',
        'bi-dice-6'
    ];

    const betRange = document.getElementById('betRange');
    const rollButton = document.getElementById('rollButton');

    if (betRange) {
        betRange.addEventListener('input', function () {
            document.getElementById('betAmount').textContent = this.value;
        });
    }

    if (rollButton) {
        rollButton.addEventListener('click', function () {
            const bet = parseInt(betRange.value);
            rollDice(bet);
        });
    }

    function rollDice(bet) {
        if (!rollButton) return;
        rollButton.disabled = true;

        const dice1Element = document.getElementById('dice1');
        const dice2Element = document.getElementById('dice2');

        dice1Element.classList.add('rolling');
        dice2Element.classList.add('rolling');

        let rollCount = 0;
        const rollInterval = setInterval(() => {
            const random1 = Math.floor(Math.random() * 6);
            const random2 = Math.floor(Math.random() * 6);

            dice1Element.className = `bi ${diceIcons[random1]} text-primary`;
            dice2Element.className = `bi ${diceIcons[random2]} text-primary`;

            rollCount++;
            if (rollCount > 10) {
                clearInterval(rollInterval);
                finishRoll(bet);
            }
        }, 100);
    }

    function finishRoll(bet) {
        const dice1 = Math.floor(Math.random() * 6) + 1;
        const dice2 = Math.floor(Math.random() * 6) + 1;
        const sum = dice1 + dice2;

        const dice1Element = document.getElementById('dice1');
        const dice2Element = document.getElementById('dice2');

        dice1Element.className = `bi ${diceIcons[dice1 - 1]} text-primary`;
        dice2Element.className = `bi ${diceIcons[dice2 - 1]} text-primary`;
        dice1Element.classList.remove('rolling');
        dice2Element.classList.remove('rolling');

        let winAmount = 0;
        let resultText = '';
        let resultClass = '';

        if (dice1 === 6 && dice2 === 6) {
            winAmount = bet * 5;
            resultText = 'Win';
            resultClass = 'text-danger';
            wins++;
        } else if (dice1 === dice2) {
            winAmount = bet * 2;
            resultText = 'Win';
            resultClass = 'text-success';
            wins++;
        } else if (sum === 7 || sum === 11) {
            winAmount = bet * 3;
            resultText = 'Win';
            resultClass = 'text-warning';
            wins++;
        } else {
            winAmount = -bet;
            resultText = 'Lose';
            resultClass = 'text-muted';
            losses++;
        }

        totalRolls++;
        totalProfit += winAmount;

        document.getElementById('resultDisplay').innerHTML = `<h3 class="${resultClass}">${resultText}</h3>`;

        updateStats();

        ApplyGameResult(winAmount, '/Player/GetCurrentTokens/ApplyGameResult', '#tokenCount');
        saveGameHistoryAjax(2, bet, winAmount, resultText);
        saveBetAjax(2, bet, bet * 5, 'Finished');

        rollButton.disabled = false;
    }

    function updateStats() {
        document.getElementById('totalRolls').textContent = totalRolls;
        document.getElementById('wins').textContent = wins;
        document.getElementById('losses').textContent = losses;
        const profitElement = document.getElementById('totalProfit');
        profitElement.textContent = totalProfit;
        profitElement.className = totalProfit >= 0 ? 'badge bg-success' : 'badge bg-danger';
    }

});
