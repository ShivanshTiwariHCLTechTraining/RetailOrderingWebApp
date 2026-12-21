using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RetailOrdering.API.DTOs.Cart;

namespace RetailOrdering.API.Services.Interfaces
{
    public interface ICartService
    {
        Task<List<CartItemDTO>> GetMyCart(int userId);
        Task<CartItemDTO?> AddToCart(int userId, AddToCartDTO data);
        Task<CartItemDTO?> UpdateCartItemQty(int userId, int cartItemId, UpdateCartQtyDTO data);
        Task<bool> RemoveCartItem(int userId, int cartItemId);
        Task<bool> ClearCart(int userId);
    }
}
