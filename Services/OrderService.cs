using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using wherer_house_managment_system.Models;

namespace wherer_house_managment_system.Services
{
    public class OrderService
    {
        public string GenerateInvoice(Order order)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("*******************************");
            sb.AppendLine("* WAREHOUSE INVOICE     *");
            sb.AppendLine("*******************************");
            sb.AppendLine($"Order ID: {order.OrderID}");
            sb.AppendLine($"Date: {order.OrderDate}");
            sb.AppendLine($"Customer: {order.CustomerName}");
            sb.AppendLine("-------------------------------");
            foreach (var p in order.Products)
            {
                sb.AppendLine($"{p.Name} x{p.Quantity} \t {p.Price * p.Quantity}$");
            }
            sb.AppendLine("-------------------------------");
            sb.AppendLine($"TOTAL: {order.TotalAmount}$");
            return sb.ToString();
        }
    }
}
