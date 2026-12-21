using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RetailOrderingAPI.Models;

namespace RetailOrdering.API.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order?> PlaceOrder(int userId, string deliveryAddress);
        Task<Order?> GetOrderById(int id);
        Task<List<Order>> GetAllOrders();
        Task<Order?> UpdateOrderStatus(int id, string status);
    }
}
