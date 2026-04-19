using drill_OOPGenericAPPROACH_.modelPackage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace drill_OOPGenericAPPROACH_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bike b = new bike("HERO HONDA",2010,6,90, "kick start",100,12000,60,"air cooling","drum","drum");
            b.addExteriorDesign("fog lights","LED");

            VehicleDetailImpliment<bike> vehicleDetail = new VehicleDetailImpliment<bike>();
            Console.WriteLine(vehicleDetail.getDetails<bike>(b));
            Console.WriteLine(b.getExteriorDesign());
            Console.ReadKey();
        }
    }
}
