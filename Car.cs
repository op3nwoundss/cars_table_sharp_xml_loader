using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace l3
{
    [Serializable]
    [XmlType(TypeName = "Car")]
    public class Car : auto
    {
        public override string NameMarka { get; set; }
        public override string NameModel { get; set; }
        public override int Power { get; set; }
        public override int MaxSpeed { get; set; }
        public override string Type { get; set; }
        public override string RegNumber { get; set; }

        [XmlElement("Multimedia")]
        public string Multimedia { get; set; }

        [XmlElement("CountPB")]
        public int CountPB { get; set; }

        public Car() { }

        public Car(string nameMarka, string nameModel, int power, int maxSpeed)
        {
            this.NameMarka = nameMarka;
            this.NameModel = nameModel;
            this.Power = power;
            this.MaxSpeed = maxSpeed;
            this.Type = "Легковой";
        }

        public Car(auto auto)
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
