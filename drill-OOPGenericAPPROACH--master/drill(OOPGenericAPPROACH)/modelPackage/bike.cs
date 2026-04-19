using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace drill_OOPGenericAPPROACH_.modelPackage
{
    public class bike : twoWheelers
    {
        public bike()
        {
        }

        public bike(string modelNo, int yearMaker, int noOfGears, int cc, string startingMethod, int pI_BMS, int tourqe_NM, int kMPL, string cooling, string frontbrake, string rearBrake) : base(modelNo, yearMaker, noOfGears, cc, startingMethod, pI_BMS, tourqe_NM, kMPL, cooling, frontbrake, rearBrake)
        {
        }
    }
}
