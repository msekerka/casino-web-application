let totalSpins = 0;
let wins = 0;
let losses = 0;
let totalProfit = 0;
let currentBet = 10;
let selectedBetType = null;
let selectedNumber = null;

const redNumbers = [1, 3, 5, 7, 9, 12, 14, 16, 18, 19, 21, 23, 25, 27, 30, 32, 34, 36];
const blackNumbers = [2, 4, 6, 8, 10, 11, 13, 15, 17, 20, 22, 24, 26, 28, 29, 31, 33, 35];

document.addEventListener('DOMContentLoaded', () => {
    const betRange = document.getElementById('betRange');
    const spinButton = document.getElementById('spinButton');

    betRange.addEventListener('input', function () {
        currentBet = parseInt(this.value);
        document.getElementById('betAmount').textContent = currentBet;
    });

    document.querySelectorAll('.bet-type-btn').forEach(btn => {
        btn.addEventListener('click', function () {
            document.querySelectorAll('.bet-type-btn').forEach(b => b.classList.remove('active'));
            this.classList.add('active');
            selectedBetType = this.getAttribute('data-type');

            if (selectedBetType === 'number') {
                document.getElementById('numberSelection').classList.remove('d-none');
                spinButton.disabled = true;
            } else {
                document.getElementById('numberSelection').classList.add('d-none');
                selectedNumber = null;
                document.querySelectorAll('.number-btn').forEach(b => b.classList.remove('selected'));
                spinButton.disabled = false;
            }
        });
    });

    document.querySelectorAll('.number-btn').forEach(btn => {
        btn.addEventListener('click', function () {
            document.querySelectorAll('.number-btn').forEach(b => b.classList.remove('selected'));
            this.classList.add('selected');
            selectedNumber = parseInt(this.getAttribute('data-number'));
            spinButton.disabled = false;
        });
    });

    spinButton.addEventListener('click', spinWheel);
});

function spinWheel() {
    if (!selectedBetType) return;

    const wheel = document.getElementById('rouletteWheel');
    const winningNumberDisplay = document.getElementById('winningNumber');
    const spinButton = document.getElementById('spinButton');

    spinButton.disabled = true;
    const result = Math.floor(Math.random() * 37);
    const rotations = 5 + Math.random() * 3;
    const degrees = rotations * 360 + (result * (360 / 37));
    wheel.style.transform = `rotate(${degrees}deg)`;

    winningNumberDisplay.textContent = '?';
    document.getElementById('gameStatus').innerHTML = '<h4 class="text-warning"> Kolo se točí...</h4>';

    setTimeout(() => {
        winningNumberDisplay.textContent = result;
        checkWin(result);
        wheel.style.transform = 'rotate(0deg)';
        spinButton.disabled = false;
    }, 4000);
}

function checkWin(result) {
    totalSpins++;
    let won = false;
    let multiplier = 0;
    let resultText = '';

    if (selectedBetType === 'red') {
        won = redNumbers.includes(result);
        multiplier = 2;
    } else if (selectedBetType === 'black') {
        won = blackNumbers.includes(result);
        multiplier = 2;
    } else if (selectedBetType === 'green') {
        won = result === 0;
        multiplier = 35;
    } else if (selectedBetType === 'even') {
        won = result !== 0 && result % 2 === 0;
        multiplier = 2;
    } else if (selectedBetType === 'odd') {
        won = result !== 0 && result % 2 === 1;
        multiplier = 2;
    } else if (selectedBetType === 'number') {
        won = result === selectedNumber;
        multiplier = 35;
    }

    resultText = won ? 'Win' : 'Lose';
    wins += won ? 1 : 0;
    losses += won ? 0 : 1;
    totalProfit += won ? (currentBet * multiplier - currentBet) : -currentBet;

    const resultColor = won ? 'text-success' : 'text-danger';
    document.getElementById('gameStatus').innerHTML = `<h4 class="${resultColor}">${resultText}</h4>`;

    const winAmount = won ? currentBet * multiplier : -currentBet;

    ApplyGameResult(winAmount, '/Player/GetCurrentTokens/ApplyGameResult', '#tokenCount');
    saveGameHistoryAjax(1, currentBet, winAmount, resultText);
    saveBetAjax(1, currentBet, currentBet * 35, 'Finished');
}
