using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace FoodOrdering.Application.Interfaces;

public interface INotificationService
{
    void Send(string recipient, string message);
}