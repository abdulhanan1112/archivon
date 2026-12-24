const searchInput = document.getElementById('searchInput');
const booksContainer = document.getElementById('booksContainer');
let searchTimer;

searchInput.addEventListener('input', () => {
    clearTimeout(searchTimer);
    searchTimer = setTimeout(searchBooks, 250);
});

async function searchBooks() {
    const term = searchInput.value.trim();

    try {
        const response = await fetch(`/Home/SearchBooks?searchTerm=${encodeURIComponent(term)}`, {
            headers: { 'X-Requested-With': 'XMLHttpRequest' }
        });

        if (response.status === 401) {
            window.location.href = '/Account/Login';
            return;
        }
        if (!response.ok) {
            throw new Error('Search failed');
        }

        const html = await response.text();

        // Ignore a slow response if the user has typed something new.
        if (term === searchInput.value.trim()) {
            booksContainer.innerHTML = html;
        }
    } catch {
        showToast('Search is not available right now. Please try again.');
    }
}
