using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RailwayManagementSystem
{
    public class Carriage
    {
        public int Number { get; set; }
        public string Type { get; set; }
        public int SeatCount { get; set; }
        public List<Seat> Seats { get; set; } = new List<Seat>();

        public Carriage(int number, string type, int seatCount)
        {
            Number = number;
            Type = type;
            SeatCount = seatCount;

            for (int i = 1; i <= seatCount; i++)
            {
                Seats.Add(new Seat { Number = i, IsOccupied = false });
            }
        }
    }
}
