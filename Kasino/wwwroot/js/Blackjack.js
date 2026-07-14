document.addEventListener('DOMContentLoaded', () => {

    let deck = [];
    let playerHand = [];
    let dealerHand = [];
    let currentBet = 10;
    let gameActive = false;
    let dealerHidden = true;

    let totalGames = 0;
    let wins = 0;
    let losses = 0;
    let totalProfit = 0;

    const suits = ['♠', '♥', '♦', '♣'];
    const values = ['A', '2', '3', '4', '5', '6', '7', '8', '9', '10', 'J', 'Q', 'K'];

    function createDeck() {
        deck = [];
        for (let suit of suits) {
            for (let value of values) {
                deck.push({ suit, value });
            }
        }
        shuffleDeck();
    }

    function shuffleDeck() {
        for (let i = deck.length - 1; i > 0; i--) {
            const j = Math.floor(Math.random() * (i + 1));
            [deck[i], deck[j]] = [deck[j], deck[i]];
        }
    }

    function getCardValue(card) {
        if (card.value === 'A') return 11;
        if (['J', 'Q', 'K'].includes(card.value)) return 10;
        return parseInt(card.value);
    }

    function calculateScore(hand) {
        let score = 0;
        let aces = 0;

        for (let card of hand) {
            score += getCardValue(card);
            if (card.value === 'A') aces++;
        }

        while (score > 21 && aces > 0) {
            score -= 10;
            aces--;
        }

        return score;
    }

    function renderCard(card, isHidden = false) {
        const isRed = ['♥', '♦'].includes(card.suit);
        const colorClass = isRed ? 'card-red' : 'card-black';

        if (isHidden) return `<div class="card-item card-back">?</div>`;
        return `<div class="card-item ${colorClass}">${card.value}${card.suit}</div>`;
    }

    function renderHands() {
        const playerCardsEl = document.getElementById('playerCards');
        const dealerCardsEl = document.getElementById('dealerCards');
        const playerScoreEl = document.getElementById('playerScore');
        const dealerScoreEl = document.getElementById('dealerScore');

        if (!playerCardsEl || !dealerCardsEl || !playerScoreEl || !dealerScoreEl) return;

        playerCardsEl.innerHTML = playerHand.map(card => renderCard(card)).join('');

        if (dealerHidden && dealerHand.length > 0) {
            dealerCardsEl.innerHTML =
                renderCard(dealerHand[0]) +
                dealerHand.slice(1).map(() => renderCard({}, true)).join('');
        } else {
            dealerCardsEl.innerHTML = dealerHand.map(card => renderCard(card)).join('');
        }

        playerScoreEl.textContent = calculateScore(playerHand);
        dealerScoreEl.textContent = (dealerHidden && dealerHand.length > 0)
            ? getCardValue(dealerHand[0])
            : calculateScore(dealerHand);
    }

    function dealCard(hand) {
        if (deck.length === 0) createDeck();
        hand.push(deck.pop());
    }

    function startGame() {
        createDeck();
        playerHand = [];
        dealerHand = [];
        dealerHidden = true;
        gameActive = true;

        dealCard(playerHand);
        dealCard(dealerHand);
        dealCard(playerHand);
        dealCard(dealerHand);

        renderHands();

        document.getElementById('betControls')?.classList.add('d-none');
        document.getElementById('actionButtons')?.classList.add('d-none');
        document.getElementById('gameButtons')?.classList.remove('d-none');
        document.getElementById('gameButtons')?.classList.add('d-flex');
        document.getElementById('gameStatus').innerHTML = '<h4 class="text-white">Tvůj tah! Hit nebo Stand?</h4>';

        if (calculateScore(playerHand) === 21) checkWinner();
    }

    function hit() {
        if (!gameActive) return;
        dealCard(playerHand);
        renderHands();

        const playerScore = calculateScore(playerHand);
        if (playerScore > 21) endGame('bust');
        else if (playerScore === 21) stand();
    }

    function stand() {
        if (!gameActive) return;

        dealerHidden = false;
        gameActive = false;

        while (calculateScore(dealerHand) < 17) dealCard(dealerHand);

        renderHands();
        checkWinner();
    }

    function checkWinner() {
        gameActive = false;
        dealerHidden = false;
        renderHands();

        const playerScore = calculateScore(playerHand);
        const dealerScore = calculateScore(dealerHand);

        let result = '';
        let profit = 0;

        if (playerScore > 21) {
            result = 'Lose';
            profit = -currentBet;
            losses++;
        } else if (dealerScore > 21 || playerScore > dealerScore) {
            result = 'Win';
            profit = currentBet;
            wins++;
        } else if (dealerScore > playerScore) {
            result = 'Lose';
            profit = -currentBet;
            losses++;
        } else {
            result = 'Remíza';
            profit = 0;
        }

        totalGames++;
        totalProfit += profit;

        document.getElementById('gameStatus').innerHTML = `<h3 class="text-warning">${result}</h3>`;
        document.getElementById('gameButtons')?.classList.add('d-none');
        document.getElementById('newGameButton')?.classList.remove('d-none');
        document.getElementById('newGameButton')?.classList.add('d-flex');

        updateStats();

        ApplyGameResult(profit, '/Player/GetCurrentTokens/ApplyGameResult', '#tokenCount');
        saveGameHistoryAjax(3, currentBet, profit, result);
        saveBetAjax(3, currentBet, currentBet * 2, 'Finished');
    }

    function endGame(reason) {
        if (reason === 'bust') {
            losses++;
            totalGames++;
            totalProfit -= currentBet;

            document.getElementById('gameStatus').innerHTML = '<h3 class="text-danger">Lose</h3>';
            document.getElementById('gameButtons')?.classList.add('d-none');
            document.getElementById('newGameButton')?.classList.remove('d-none');
            document.getElementById('newGameButton')?.classList.add('d-flex');

            updateStats();

            ApplyGameResult(-currentBet, '/Player/GetCurrentTokens/ApplyGameResult', '#tokenCount');
            saveGameHistoryAjax(3, currentBet, -currentBet, 'Lose');
            saveBetAjax(3, currentBet, currentBet * 2, 'Finished');
        }
    }

    function resetGame() {
        playerHand = [];
        dealerHand = [];
        gameActive = false;
        dealerHidden = true;

        document.getElementById('playerCards').innerHTML = '';
        document.getElementById('dealerCards').innerHTML = '';
        document.getElementById('playerScore').textContent = '0';
        document.getElementById('dealerScore').textContent = '0';
        document.getElementById('gameStatus').innerHTML = '<h4 class="text-white">Nastav sázku a začni hru!</h4>';

        document.getElementById('betControls')?.classList.remove('d-none');
        document.getElementById('actionButtons')?.classList.remove('d-none');
        document.getElementById('gameButtons')?.classList.add('d-none');
        document.getElementById('newGameButton')?.classList.add('d-none');
    }

    function updateStats() {
        document.getElementById('totalGames').textContent = totalGames;
        document.getElementById('wins').textContent = wins;
        document.getElementById('losses').textContent = losses;
        const profitEl = document.getElementById('totalProfit');
        profitEl.textContent = totalProfit;
        profitEl.className = totalProfit >= 0 ? 'badge bg-success' : 'badge bg-danger';
    }

    const betRangeEl = document.getElementById('betRange');
    betRangeEl?.addEventListener('input', function () {
        currentBet = parseInt(this.value);
        document.getElementById('betAmount').textContent = currentBet;
    });

    document.getElementById('dealButton')?.addEventListener('click', startGame);
    document.getElementById('hitButton')?.addEventListener('click', hit);
    document.getElementById('standButton')?.addEventListener('click', stand);
    document.getElementById('playAgainButton')?.addEventListener('click', resetGame);

    createDeck();
});
