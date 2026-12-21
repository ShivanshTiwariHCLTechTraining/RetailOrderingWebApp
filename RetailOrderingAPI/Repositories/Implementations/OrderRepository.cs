using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RetailOrdering.API.Repositories.Interfaces;
using RetailOrderingAPI.Models;

namespace RetailOrdering.API.Repositories.Implementations
{
    public class OrderRepository : IOrderRepository
    {
        private readonly RetailOrderingDbContext dbctxt;

        public OrderRepository(RetailOrderingDbContext dbctxt)
        {
            this.dbctxt = dbctxt;
        }

        async Task<List<Order>> IOrderRepository.GetAllOrders()
        {
            return await dbctxt.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .ToListAsync();
        }

        async Task<Order?> IOrderRepository.GetOrderById(int id)
        {
            return await dbctxt.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);
        }

        async Task<Order?> IOrderRepository.PlaceOrder(int userId, string deliveryAddress)
        {
            var cartItems = await dbctxt.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            if (cartItems.Count == 0)
            {
                return null;
            }

            decimal totalAmount = 0;
            var orderItems = new List<OrderItem>();

            foreach (var item in cartItems)
            {
                if (!item.Product.IsActive || item.Product.StockQuantity < item.Quantity)
                {
                    return null;
                }

                item.Product.StockQuantity -= item.Quantity;
                totalAmount += item.Product.Price * item.Quantity;

                orderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product.Price
                });
            }

            var order = new Order
            {
                UserId = userId,
                TotalAmount = totalAmount,
                DeliveryAddress = deliveryAddress,
                Status = "Confirmed",
                CreatedAt = DateTime.Now,
                OrderItems = orderItems
            };

            await dbctxt.Orders.AddAsync(order);
            dbctxt.CartItems.RemoveRange(cartItems);
            await dbctxt.SaveChangesAsync();

            return order;
        }

        async Task<Order?> IOrderRepository.UpdateOrderStatus(int id, string status)
        {
            var res = await dbctxt.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (res != null)
            {
                if (res.Status != "Cancelled" && status == "Cancelled")
                {
                    foreach (var item in res.OrderItems)
                    {
                        item.Product.StockQuantity += item.Quantity;
                    }
                }

                res.Status = status;
                await dbctxt.SaveChangesAsync();
                return res;
            }
            return null;
        }
    }
}
