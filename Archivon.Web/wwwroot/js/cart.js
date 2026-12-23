// Cart AJAX functionality for Archivon

class CartManager {
    constructor() {
        this.toastContainer = document.getElementById('cartToast');
        this.toastBody = this.toastContainer?.querySelector('.toast-body');
        this.bootstrapToast = this.toastContainer ? new bootstrap.Toast(this.toastContainer) : null;
        
        this.init();
    }

    init() {
        this.bindAddToCartButtons();
        this.bindRemoveButtons();
        this.bindQuantityInputs();
    }

    // Get antiforgery token
    getAntiforgeryToken() {
        const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
        if (!token) {
            const metaToken = document.querySelector('meta[name="antiforgery-token"]');
            if (metaToken) return metaToken.content;
        }
        return token;
    }

    // Update all cart count displays
    updateCartCount(count) {
        document.querySelectorAll('.cart-count').forEach(el => {
            el.textContent = count;
        });
    }

    // Show toast notification
    showToast(message) {
        if (this.toastBody && this.bootstrapToast) {
            this.toastBody.textContent = message;
            this.bootstrapToast.show();
        }
    }

    // Handle AJAX errors
    handleError(response, defaultMessage) {
        if (response.status === 401) {
            this.showToast('Please log in to manage your cart.');
            setTimeout(() => window.location.href = '/Account/Login', 2000);
            return;
        }
        if (response.status === 400) {
            this.showToast('Invalid request. Please try again.');
            return;
        }
        this.showToast(defaultMessage || 'An error occurred. Please try again.');
    }

    // Bind Add to Cart buttons
    bindAddToCartButtons() {
        document.addEventListener('click', async (e) => {
            const btn = e.target.closest('.add-to-cart');
            if (!btn) return;
            
            const bookId = btn.dataset.id;
            const title = btn.dataset.title;
            
            if (!bookId) return;

            try {
                const token = this.getAntiforgeryToken();
                const headers = {
                    'Content-Type': 'application/x-www-form-urlencoded'
                };
                if (token) headers['RequestVerificationToken'] = token;

                const response = await fetch('/Cart/Add', {
                    method: 'POST',
                    headers,
                    body: `bookId=${bookId}`
                });

                const data = await response.json();

                if (!response.ok) {
                    this.handleError(response, 'Failed to add book to cart.');
                    return;
                }

                if (data.success) {
                    this.updateCartCount(data.cartCount);
                } else {
                    this.showToast(data.message || 'Failed to add book to cart.');
                }
            } catch (err) {
                console.error('Add to cart error:', err);
                this.showToast('Network error. Please try again.');
            }
        });
    }

    // Bind Remove buttons
    bindRemoveButtons() {
        document.addEventListener('click', async (e) => {
            const btn = e.target.closest('.remove-btn');
            if (!btn) return;
            
            e.preventDefault();
            
            const form = btn.closest('.remove-form') || btn.closest('form');
            if (!form) return;

            const bookId = form.dataset.bookId || form.querySelector('input[name="bookId"]')?.value;
            if (!bookId) return;

            try {
                const token = this.getAntiforgeryToken();
                const headers = {
                    'Content-Type': 'application/x-www-form-urlencoded'
                };
                if (token) headers['RequestVerificationToken'] = token;

                const response = await fetch('/Cart/Remove', {
                    method: 'POST',
                    headers,
                    body: `bookId=${bookId}`
                });

                const data = await response.json();

                if (!response.ok) {
                    this.handleError(response, 'Failed to remove book from cart.');
                    return;
                }

                if (data.success) {
                    // Remove the row from the table
                    const row = form.closest('tr');
                    if (row) row.remove();

                    this.updateCartCount(data.cartCount);
                    this.showToast('Book removed from cart');

                    // Update cart total if on cart page
                    this.updateCartTotal();
                    
                    // Show empty cart message if no items left
                    this.checkEmptyCart();
                } else {
                    this.showToast(data.message || 'Failed to remove book from cart.');
                }
            } catch (err) {
                console.error('Remove from cart error:', err);
                this.showToast('Network error. Please try again.');
            }
        });
    }

    // Bind quantity inputs (if implemented)
    bindQuantityInputs() {
        document.addEventListener('change', async (e) => {
            const input = e.target.closest('.quantity-input');
            if (!input) return;

            const bookId = input.dataset.bookId;
            const quantity = parseInt(input.value);
            
            if (!bookId || isNaN(quantity) || quantity < 1) return;

            try {
                const token = this.getAntiforgeryToken();
                const headers = {
                    'Content-Type': 'application/x-www-form-urlencoded'
                };
                if (token) headers['RequestVerificationToken'] = token;

                const response = await fetch('/Cart/UpdateQuantity', {
                    method: 'POST',
                    headers,
                    body: `bookId=${bookId}&quantity=${quantity}`
                });

                const data = await response.json();

                if (!response.ok) {
                    this.handleError(response, 'Failed to update quantity.');
                    // Reset input to previous value
                    input.value = input.dataset.previousValue || 1;
                    return;
                }

                if (data.success) {
                    this.updateCartCount(data.cartCount);
                    this.showToast('Quantity updated');
                    this.updateCartTotal();
                } else {
                    this.showToast(data.message || 'Failed to update quantity.');
                    input.value = input.dataset.previousValue || 1;
                }
            } catch (err) {
                console.error('Update quantity error:', err);
                this.showToast('Network error. Please try again.');
                input.value = input.dataset.previousValue || 1;
            }
        });

        // Store previous value on focus
        document.addEventListener('focus', (e) => {
            const input = e.target.closest('.quantity-input');
            if (input) {
                input.dataset.previousValue = input.value;
            }
        }, true);
    }

    // Update cart total on cart page
    updateCartTotal() {
        const totalEl = document.querySelector('p.fw-bold');
        if (!totalEl) return;

        let total = 0;
        document.querySelectorAll('tbody tr').forEach(row => {
            const qtyCell = row.cells[1];
            const priceCell = row.cells[2];
            if (qtyCell && priceCell) {
                const qty = parseInt(qtyCell.textContent) || 0;
                const price = parseFloat(priceCell.textContent.replace('PKR ', '')) || 0;
                total += price;
            }
        });
        totalEl.textContent = 'Total: PKR ' + total;
    }

    // Check if cart is empty and show message
    checkEmptyCart() {
        const tbody = document.querySelector('tbody');
        if (!tbody) return;

        const rows = tbody.querySelectorAll('tr');
        if (rows.length === 0) {
            tbody.innerHTML = '<tr><td colspan="4" class="text-center text-muted py-4">Your cart is empty.</td></tr>';
            const totalEl = document.querySelector('p.fw-bold');
            if (totalEl) totalEl.textContent = 'Total: PKR 0';
        }
    }
}

// Initialize when DOM is ready
document.addEventListener('DOMContentLoaded', () => {
    window.cartManager = new CartManager();
});