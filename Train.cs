using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RailwayManagementSystem
{
    // Базовий клас Поїзд
    public abstract class Train
    {
        public int Number { get; set; }
        public string Type { get; set; }
        public int Capacity { get; set; }
        public Route Route { get; set; }
        public List<Carriage> Carriages { get; set; } = new List<Carriage>();

        public abstract decimal CalculateTicketPrice(int carriageNumber, int seatNumber);
    }
}
