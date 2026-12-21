using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RetailOrdering.API.DTOs.Orders;

namespace RetailOrdering.API.Services.Interfaces
{
    public interface IOrderService
    {
        Task<OrderResponseDTO?> PlaceOrder(int userId, PlaceOrderDTO data);
        Task<OrderResponseDTO?> GetOrderById(int id, int userId, string role);
        Task<List<OrderResponseDTO>> GetAllOrders();
        Task<OrderResponseDTO?> UpdateOrderStatus(int id, UpdateOrderStatusDTO data);
    }
}
