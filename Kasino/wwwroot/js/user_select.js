document.addEventListener('DOMContentLoaded', () => {

    const searchInput = document.getElementById('searchInput');
    const sortSelect = document.getElementById('sortSelect');
    const usersTable = document.getElementById('usersTable');

    if (searchInput && usersTable) {
        searchInput.addEventListener('input', function () {
            const searchTerm = this.value.toLowerCase();
            const rows = document.querySelectorAll('#usersTable tbody tr');

            rows.forEach(row => {
                const username = row.cells[1].textContent.toLowerCase();
                const email = row.cells[2].textContent.toLowerCase();

                row.style.display = (username.includes(searchTerm) || email.includes(searchTerm)) ? '' : 'none';
            });
        });
    }

    if (sortSelect && usersTable) {
        sortSelect.addEventListener('change', function () {
            const tbody = usersTable.querySelector('tbody');
            const rows = Array.from(tbody.querySelectorAll('tr'));

            rows.sort((a, b) => {
                switch (this.value) {
                    case 'name':
                        return a.cells[1].textContent.localeCompare(b.cells[1].textContent);
                    case 'tokens-high':
                        return parseInt(b.cells[3].textContent) - parseInt(a.cells[3].textContent);
                    case 'tokens-low':
                        return parseInt(a.cells[3].textContent) - parseInt(b.cells[3].textContent);
                    case 'id':
                        const idA = parseInt(a.cells[0].textContent.replace('#', ''));
                        const idB = parseInt(b.cells[0].textContent.replace('#', ''));
                        return idA - idB;
                    default:
                        return 0;
                }
            });

            rows.forEach(row => tbody.appendChild(row));
        });
    }

});
