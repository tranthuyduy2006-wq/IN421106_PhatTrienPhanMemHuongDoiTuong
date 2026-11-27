using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FoodOrdering.Domain.Entities;
namespace FoodOrdering.Domain.Enums;

public enum OrderStatus
{
    Pending,
    Confirmed,
    Preparing,
    Delivered,
    Cancelled
}