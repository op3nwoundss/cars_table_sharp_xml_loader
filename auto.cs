using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace l3
{
    [Serializable]
    [XmlRoot("auto")]
    [XmlInclude(typeof(Car))]
    [XmlInclude(typeof(Truck))]
    public abstract class auto
    {
        [XmlElement("NameMarka")]
        public abstract string NameMarka { get; set; }

        [XmlElement("NameModel")]
        public abstract string NameModel { get; set; }

        [XmlElement("Power")]
        public abstract int Power { get; set; }

        [XmlElement("MaxSpeed")]
        public abstract int MaxSpeed { get; set; }

        [XmlElement("Type")]
        public abstract string Type { get; set; }

        [XmlElement("RegNumber")]
        public abstract string RegNumber { get; set; }

    }
}
