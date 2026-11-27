using FoodOrdering.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FoodOrdering.Application.Interfaces;
namespace FoodOrdering.Application.Services;

public class OrderService(IOrderRepository orderRepo, INotificationService notifier)
{
    public Order CreateOrder(string customerName, decimal amount, string email)
    {
        var order = Order.Create(customerName, amount);
        orderRepo.Add(order);
        notifier.Send(email, $"Đơn hàng #{order.Id} đã được tạo thành công.");
        return order;
    }
}
