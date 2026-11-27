using FoodOrdering.Domain;
using FoodOrdering.Domain.Entities;
using FoodOrdering.Application.Interfaces;
using FoodOrdering.Domain.Entities;

namespace FoodOrdering.Infrastructure.Repositories;

public class InMemoryOrderRepository : IOrderRepository
{
    private readonly List<Order> _orders = [];

    public void Add(Order order) => _orders.Add(order);

    public Order? GetById(Guid id) => _orders.FirstOrDefault(o => o.Id == id);

    public IReadOnlyList<Order> GetAll() => _orders.AsReadOnly();
}