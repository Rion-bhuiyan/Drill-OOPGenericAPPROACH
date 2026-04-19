using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace drill_OOPGenericAPPROACH_.modelPackage
{
    public class twoWheelers : vehicle, iExteriorDesign
    {
        public twoWheelers()
        {
        }

        public twoWheelers(string modelNo, int yearMaker, int noOfGears, int cc, string startingMethod, int pI_BMS, int tourqe_NM, int kMPL, string cooling, string frontbrake, string rearBrake) : base(modelNo, yearMaker, noOfGears, cc)
        {
            this.startingMethod = startingMethod;
            PI_BMS = pI_BMS;
            Tourqe_NM = tourqe_NM;
            KMPL = kMPL;
            this.cooling = cooling;
            this.frontbrake = frontbrake;
            this.rearBrake = rearBrake;
        }

        public List<string> exDesigner = new List <string>();

        public string startingMethod { get; set; }
        public int PI_BMS { get; set; }
        public int Tourqe_NM { get; set; }
        public int KMPL{ get; set; }
        public string cooling { get; set; }
        public string frontbrake { get; set; }
        public string rearBrake { get; set; }

        public void addExteriorDesign(params string[] designs)
        {
            exDesigner.AddRange(designs);
        }

        public override string details()
        {
             return $"{modelNo} {yearMaker} {noOfGears} {cc} {startingMethod} {PI_BMS} {Tourqe_NM} {KMPL} {cooling} {frontbrake} {rearBrake}";
        }

        public string getExteriorDesign()
        {
            return string.Join(", ",exDesigner);
        }
    }
}
