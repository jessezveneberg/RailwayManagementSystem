using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RailwayManagementSystem
{
    // Клас Пасажирський поїзд
    public class PassengerTrain : Train
    {
        public PassengerTrain()
        {
            Type = "Пасажирський";
        }

        public override decimal CalculateTicketPrice(int carriageNumber, int seatNumber)
        {
            // Логіка розрахунку ціни для пасажирського поїзда
            return 500 + (carriageNumber * 10) + (seatNumber * 0.1m);
        }
    }
}
