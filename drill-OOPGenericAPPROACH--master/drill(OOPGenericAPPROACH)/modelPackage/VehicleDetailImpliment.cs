using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace drill_OOPGenericAPPROACH_.modelPackage
{
    public class VehicleDetailImpliment<T> : iVehicleDetails<T>
    {
        public string getDetails<T1>(T1 obj) where T1 : vehicle
        {
            return obj.details();
        }
    }
}
