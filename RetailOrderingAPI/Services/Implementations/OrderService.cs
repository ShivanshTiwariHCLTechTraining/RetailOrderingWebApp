using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RetailOrdering.API.DTOs.Orders;
using RetailOrderingAPI.Models;
using RetailOrdering.API.Repositories.Interfaces;
using RetailOrdering.API.Services.Interfaces;

namespace RetailOrdering.API.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository orderRepo;

        private static readonly string[] ValidStatuses = new[]
        {
            "Confirmed",
            "Preparing",
            "OutForDelivery",
            "Delivered",
            "Cancelled"
        };

        public OrderService(IOrderRepository orderRepo)
        {
            this.orderRepo = orderRepo;
        }

        async Task<List<OrderResponseDTO>> IOrderService.GetAllOrders()
        {
            var orders = await orderRepo.GetAllOrders();
            return orders.Select(MapToDTO).ToList();
        }

        async Task<OrderResponseDTO?> IOrderService.GetOrderById(int id, int userId, string role)
        {
            var order = await orderRepo.GetOrderById(id);
            if (order == null)
            {
                return null;
            }

            if (role != "Admin" && order.UserId != userId)
            {
                return null;
            }

            return MapToDTO(order);
        }

        async Task<OrderResponseDTO?> IOrderService.PlaceOrder(int userId, PlaceOrderDTO data)
        {
            if (string.IsNullOrWhiteSpace(data.DeliveryAddress))
            {
                return null;
            }

            var order = await orderRepo.PlaceOrder(userId, data.DeliveryAddress.Trim());
            if (order == null)
            {
                return null;
            }

            var saved = await orderRepo.GetOrderById(order.OrderId);
            return saved != null ? MapToDTO(saved) : null;
        }

        async Task<OrderResponseDTO?> IOrderService.UpdateOrderStatus(int id, UpdateOrderStatusDTO data)
        {
            if (!ValidStatuses.Contains(data.Status))
            {
                return null;
            }

            var updated = await orderRepo.UpdateOrderStatus(id, data.Status);
            if (updated == null)
            {
                return null;
            }

            return MapToDTO(updated);
        }

        private OrderResponseDTO MapToDTO(Order order)
        {
            return new OrderResponseDTO
            {
                OrderId = order.OrderId,
                UserId = order.UserId,
                TotalAmount = order.TotalAmount,
                DeliveryAddress = order.DeliveryAddress,
                Status = order.Status,
                CreatedAt = order.CreatedAt,
                Items = order.OrderItems.Select(oi => new OrderItemDTO
                {
                    OrderItemId = oi.OrderItemId,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product.ProductName,
                    Size = oi.Product.Size,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    LineTotal = oi.UnitPrice * oi.Quantity
                }).ToList()
            };
        }
    }
}
