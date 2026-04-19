using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace drill_OOPGenericAPPROACH_.modelPackage
{
    public abstract class vehicle
    {
        public vehicle()
        {
        }

        public string modelNo { get; set; }
        public int yearMaker { get; set; }
        public int noOfGears { get; set; }
        public int cc { get; set; }

        public vehicle(string modelNo, int yearMaker, int noOfGears, int cc)
        {
            this.modelNo = modelNo;
            this.yearMaker = yearMaker;
            this.noOfGears = noOfGears;
            this.cc = cc;
        }

        public abstract string details();
    }
}
