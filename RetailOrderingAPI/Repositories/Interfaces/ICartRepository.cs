using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RetailOrderingAPI.Models;

namespace RetailOrdering.API.Repositories.Interfaces
{
    public interface ICartRepository
    {
        Task<List<CartItem>> GetCartByUserId(int userId);
        Task<CartItem?> GetCartItemById(int cartItemId);
        Task<CartItem?> GetCartItemByUserAndProduct(int userId, int productId);
        Task<CartItem> AddCartItem(CartItem item);
        Task<CartItem?> UpdateCartItemQty(int cartItemId, int quantity);
        Task<bool> RemoveCartItem(int cartItemId);
        Task<bool> ClearCart(int userId);
    }
}
