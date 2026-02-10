using ApiAngularProject.Data;
using ApiAngularProject.Interfaces;
using ApiAngularProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ProjectApi_Angular.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly StoreContext _context;
        public CartRepository(StoreContext context)
        {
            _context = context;
        }
        public async Task<Cart> CreateCartAsync(int userId)
        {
            var cart = new Cart
            {
                UserId = userId
            };
            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();
            return cart;
        }
        public async Task<Cart?> GetCartByIdAsync(int cartId)
        {
            return await _context.Carts
                .Include(c => c.Items)
                    .ThenInclude(i => i.Gift)
                .FirstOrDefaultAsync(c => c.Id == cartId);
        }
        public async Task<Cart?> GetCartByUserIdAsync(int userId)
        {
            return await _context.Carts
                .Include(c => c.Items)
                    .ThenInclude(i => i.Gift)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }
        public async Task AddItemToCartAsync(int cartId, int giftId, int quantity)
        {
            var item = await _context.CartItems
                .FirstOrDefaultAsync(i => i.CartId == cartId && i.GiftId == giftId);

            if (item != null)
            {
                item.Quantity += quantity;
            }
            else
            {
                var newItem = new CartItem
                {
                    CartId = cartId,
                    GiftId = giftId,
                    Quantity = quantity
                };
                _context.CartItems.Add(newItem);
            }

            await _context.SaveChangesAsync();
        }
        // הוסיפי או עדכני את הפונקציות האלו בתוך הקלאס CartRepository
        public async Task UpdateItemQuantityAsync(int cartItemId, int quantity)
        {
            var item = await _context.CartItems.FindAsync(cartItemId);
            if (item != null)
            {
                item.Quantity = quantity;
                _context.CartItems.Update(item); // הוספת עדכון מפורש (אופציונלי ב-EF אבל בריא)
                await _context.SaveChangesAsync();
            }
        }

        public async Task RemoveItemAsync(int cartItemId)
        {
            var item = await _context.CartItems.FindAsync(cartItemId);
            if (item != null)
            {
                _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        // פונקציית עזר שה-Service יצטרך
        public async Task<CartItem?> GetCartItemByIdAsync(int itemId)
        {
            return await _context.CartItems.FindAsync(itemId);
        }

        // פונקציה לעדכון כללי של אובייקט פריט
        public async Task UpdateCartItemAsync(CartItem item)
        {
            _context.CartItems.Update(item);
            await _context.SaveChangesAsync();
        }
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
