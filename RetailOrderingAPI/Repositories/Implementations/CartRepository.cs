using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RetailOrdering.API.Repositories.Interfaces;
using RetailOrderingAPI.Models;

namespace RetailOrdering.API.Repositories.Implementations
{
    public class CartRepository : ICartRepository
    {
        private readonly RetailOrderingDbContext dbctxt;
        

        public CartRepository(RetailOrderingDbContext dbctxt)
        {
            this.dbctxt = dbctxt;
        }

        async Task<CartItem> ICartRepository.AddCartItem(CartItem item)
        {
            await dbctxt.CartItems.AddAsync(item);
            await dbctxt.SaveChangesAsync();
            return item;
        }

        async Task<bool> ICartRepository.ClearCart(int userId)
        {
            var items = await dbctxt.CartItems.Where(c => c.UserId == userId).ToListAsync();
            if (items.Count > 0)
            {
                dbctxt.CartItems.RemoveRange(items);
                await dbctxt.SaveChangesAsync();
                return true;
            }
            return false;
        }

        async Task<List<CartItem>> ICartRepository.GetCartByUserId(int userId)
        {
            return await dbctxt.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToListAsync();
        }

        async Task<CartItem?> ICartRepository.GetCartItemById(int cartItemId)
        {
            return await dbctxt.CartItems
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.CartItemId == cartItemId);
        }

        async Task<CartItem?> ICartRepository.GetCartItemByUserAndProduct(int userId, int productId)
        {
            return await dbctxt.CartItems
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);
        }

        async Task<bool> ICartRepository.RemoveCartItem(int cartItemId)
        {
            var res = await dbctxt.CartItems.FindAsync(cartItemId);
            if (res != null)
            {
                dbctxt.CartItems.Remove(res);
                await dbctxt.SaveChangesAsync();
                return true;
            }
            return false;
        }

        async Task<CartItem?> ICartRepository.UpdateCartItemQty(int cartItemId, int quantity)
        {
            var res = await dbctxt.CartItems
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.CartItemId == cartItemId);

            if (res != null)
            {
                res.Quantity = quantity;
                await dbctxt.SaveChangesAsync();
                return res;
            }
            return null;
        }
    }
}
