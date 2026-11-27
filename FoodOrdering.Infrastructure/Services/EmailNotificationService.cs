using FoodOrdering.Application.Interfaces;

namespace FoodOrdering.Infrastructure.Services;

public class EmailNotificationService : INotificationService
{
    public void Send(string recipient, string message)
    {
        Console.WriteLine($"[EMAIL -> {recipient}]: {message}");
    }
}