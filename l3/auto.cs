using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace l3
{

    public abstract class auto
    {
        public abstract string NameMarka { get; set; }

        public abstract string NameModel { get; set; }

        public abstract int Power { get; set; }
        public abstract int MaxSpeed { get; set; }

        public abstract string Type { get; set; }

        public abstract string RegNumber { get; set; }

    }
}
