using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RailwayManagementSystem
{
    public class Route
    {
        public string Name { get; set; }
        public List<string> Stations { get; set; } = new List<string>();
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
    }
}
