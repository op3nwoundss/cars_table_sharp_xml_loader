using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace l3
{
    public class Ship : auto
    {
        public override string NameMarka { get; set; }
        public override string NameModel { get; set; }
        public override int Power { get; set; }
        public override int MaxSpeed { get; set; }
        public override string Type { get; set; }
        public override string RegNumber { get; set; }

        public int Length { get; set; }  // Длина корабля
        public int PassengerCapacity { get; set; }  // Вместимость пассажиров

        public Ship() { }

        public Ship(string nameMarka, string nameModel, int power, int maxSpeed)
        {
            this.NameMarka = nameMarka;
            this.NameModel = nameModel;
            this.Power = power;
            this.MaxSpeed = maxSpeed;
            this.Type = "Корабль";

        }

        public Ship(auto auto)
        {
            this.NameMarka = auto.NameMarka;
            this.NameModel = auto.NameModel;
            this.Power = auto.Power;
            this.MaxSpeed = auto.MaxSpeed;
            this.Type = auto.Type;
            this.RegNumber = auto.RegNumber;
        }
    }
}

