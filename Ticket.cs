using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RailwayManagementSystem
{
    public class Ticket
    {
        public Train Train { get; set; }
        public Carriage Carriage { get; set; }
        public Seat Seat { get; set; }
        public decimal Price { get; set; }
        public DateTime PurchaseDate { get; set; }
    }
}
