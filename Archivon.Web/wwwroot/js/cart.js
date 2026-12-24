function showToast(message) {
    const toast = document.getElementById('cartToast');
    toast.querySelector('.toast-body').textContent = message;
    bootstrap.Toast.getOrCreateInstance(toast).show();
}

function updateCartCount(count) {
    document.querySelectorAll('.cart-count, .cart-count-text').forEach(el => {
        el.textContent = count;
    });
}

// Sends a cart request and returns the result, or null if it failed.
async function postCart(action, values) {
    const token = document.querySelector('input[name="__RequestVerificationToken"]').value;

    try {
        const response = await fetch(`/Cart/${action}`, {
            method: 'POST',
            headers: {
                'RequestVerificationToken': token,
                'X-Requested-With': 'XMLHttpRequest'
            },
            body: new URLSearchParams(values)
        });

        if (response.status === 401) {
            window.location.href = '/Account/Login';
            return null;
        }

        const isJson = response.headers.get('Content-Type')?.includes('application/json');
        const data = isJson ? await response.json() : null;

        if (!response.ok || !data) {
            showToast(data?.message ?? 'Something went wrong. Please refresh the page and try again.');
            return null;
        }

        updateCartCount(data.cartCount);
        showToast(data.message);
        return data;
    } catch {
        showToast('Network error. Please try again.');
        return null;
    }
}

document.addEventListener('click', async event => {
    const addButton = event.target.closest('.add-to-cart');
    const removeButton = event.target.closest('.remove-btn');

    if (addButton) {
        addButton.disabled = true;
        await postCart('Add', { bookId: addButton.dataset.id });
        addButton.disabled = false;
    }

    if (removeButton) {
        const item = removeButton.closest('.cart-item');
        removeButton.disabled = true;
        const data = await postCart('Remove', { bookId: item.dataset.bookId });
        removeButton.disabled = false;

        if (data) {
            item.remove();
            document.getElementById('cartTotal').textContent = data.cartTotal;

            if (data.cartCount === 0) {
                document.getElementById('cartContent').remove();
                document.getElementById('emptyCart').classList.remove('d-none');
            }
        }
    }
});

document.addEventListener('change', async event => {
    const input = event.target.closest('.quantity-input');
    if (!input) return;

    const item = input.closest('.cart-item');
    const data = await postCart('UpdateQuantity', { bookId: item.dataset.bookId, quantity: input.value });

    if (data) {
        input.defaultValue = input.value;
        item.querySelector('.item-subtotal').textContent = data.itemSubtotal;
        document.getElementById('cartTotal').textContent = data.cartTotal;
    } else {
        input.value = input.defaultValue;
    }
});
