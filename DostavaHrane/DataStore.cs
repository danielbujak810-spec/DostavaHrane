using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DostavaHrane
{
    public static class DataStore
    {
        public static List<Restaurant> Restaurants = new List<Restaurant>
        {
            new Restaurant { Id = 1, Name = "Bella Italia" },
            new Restaurant { Id = 2, Name = "Berlin Burger Co." },
            new Restaurant { Id = 3, Name = "Dragon Wok" }
        };

        public static List<Order> Orders = new List<Order>();

        public static string CreateOrder(int restaurantId)
        {
            var order = new Order
            {
                Id = Guid.NewGuid().ToString().Substring(0, 8),
                RestaurantId = restaurantId,
                Status = "Created",
                Courier = null,
                CreatedAt = DateTime.Now
            };
            Orders.Add(order);
            return order.Id;
        }

        public static bool SetOrderReady(string orderId)
        {
            var order = Orders.FirstOrDefault(o => o.Id == orderId);
            if (order != null && order.Status == "Created")
            {
                order.Status = "Ready";
                order.Courier = "Assigned";
                return true;
            }
            return false;
        }

        public static bool CompleteOrder(string orderId)
        {
            var order = Orders.FirstOrDefault(o => o.Id == orderId);
            if (order != null && order.Status == "Ready")
            {
                order.Status = "Completed";
                return true;
            }
            return false;
        }

        public static List<Order> GetOrdersByStatus(string status)
        {
            return Orders.Where(o => o.Status == status).ToList();
        }
    }
}
