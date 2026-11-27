using FoodOrdering.Application;
using FoodOrdering.Application;
using FoodOrdering.Application.Interfaces;
using FoodOrdering.Application.Services;

using FoodOrdering.Infrastructure.Repositories;
using FoodOrdering.Infrastructure.Services;

IOrderRepository orderRepo = new InMemoryOrderRepository();
INotificationService notifier = new EmailNotificationService();
var orderService = new OrderService(orderRepo, notifier);

var order = orderService.CreateOrder("Nguyễn Văn A", 150000m, "vana@student.dthu.edu.vn");
Console.WriteLine($"Đã tạo đơn cho khách: {order.CustomerName} - Tổng tiền: {order.TotalAmount} VNĐ");