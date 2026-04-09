using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DostavaHrane
{
    public class Restaurant
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class Order
    {
        public string Id { get; set; }
        public int RestaurantId { get; set; }
        public string Status { get; set; } // Created, Ready, Completed
        public string Courier { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
