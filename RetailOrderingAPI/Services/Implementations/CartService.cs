using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RetailOrdering.API.DTOs.Cart;
using RetailOrderingAPI.Models;
using RetailOrdering.API.Repositories.Interfaces;
using RetailOrdering.API.Services.Interfaces;

namespace RetailOrdering.API.Services.Implementations
{
    public class CartService : ICartService
    {
        private readonly ICartRepository cartRepo;
        private readonly IProductRepository productRepo;

        public CartService(ICartRepository cartRepo, IProductRepository productRepo)
        {
            this.cartRepo = cartRepo;
            this.productRepo = productRepo;
        }

        async Task<CartItemDTO?> ICartService.AddToCart(int userId, AddToCartDTO data)
        {
            if (data.Quantity <= 0)
            {
                return null;
            }

            var product = await productRepo.GetProductById(data.ProductId);
            if (product == null || !product.IsActive)
            {
                return null;
            }

            var existing = await cartRepo.GetCartItemByUserAndProduct(userId, data.ProductId);
            if (existing != null)
            {
                var newQty = existing.Quantity + data.Quantity;
                if (newQty > product.StockQuantity)
                {
                    return null;
                }

                var updated = await cartRepo.UpdateCartItemQty(existing.CartItemId, newQty);
                return updated != null ? MapToDTO(updated) : null;
            }

            if (data.Quantity > product.StockQuantity)
            {
                return null;
            }

            var cartItem = new CartItem
            {
                UserId = userId,
                ProductId = data.ProductId,
                Quantity = data.Quantity
            };

            var added = await cartRepo.AddCartItem(cartItem);
            var loaded = await cartRepo.GetCartItemById(added.CartItemId);
            return loaded != null ? MapToDTO(loaded) : null;
        }

        async Task<bool> ICartService.ClearCart(int userId)
        {
            return await cartRepo.ClearCart(userId);
        }

        async Task<List<CartItemDTO>> ICartService.GetMyCart(int userId)
        {
            var items = await cartRepo.GetCartByUserId(userId);
            return items.Select(MapToDTO).ToList();
        }

        async Task<bool> ICartService.RemoveCartItem(int userId, int cartItemId)
        {
            var existing = await cartRepo.GetCartItemById(cartItemId);
            if (existing == null || existing.UserId != userId)
            {
                return false;
            }

            return await cartRepo.RemoveCartItem(cartItemId);
        }

        async Task<CartItemDTO?> ICartService.UpdateCartItemQty(int userId, int cartItemId, UpdateCartQtyDTO data)
        {
            if (data.Quantity <= 0)
            {
                return null;
            }

            var existing = await cartRepo.GetCartItemById(cartItemId);
            if (existing == null || existing.UserId != userId)
            {
                return null;
            }

            if (!existing.Product.IsActive || data.Quantity > existing.Product.StockQuantity)
            {
                return null;
            }

            var updated = await cartRepo.UpdateCartItemQty(cartItemId, data.Quantity);
            return updated != null ? MapToDTO(updated) : null;
        }

        private CartItemDTO MapToDTO(CartItem item)
        {
            return new CartItemDTO
            {
                CartItemId = item.CartItemId,
                ProductId = item.ProductId,
                ProductName = item.Product.ProductName,
                Size = item.Product.Size,
                Price = item.Product.Price,
                StockQuantity = item.Product.StockQuantity,
                Quantity = item.Quantity,
                LineTotal = item.Product.Price * item.Quantity,
                ImageUrl = item.Product.ImageUrl
            };
        }
    }
}
