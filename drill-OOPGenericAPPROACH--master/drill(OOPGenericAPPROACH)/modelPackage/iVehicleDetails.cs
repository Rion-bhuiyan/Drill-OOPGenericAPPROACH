using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace drill_OOPGenericAPPROACH_.modelPackage
{
    public interface iVehicleDetails<T>
    {
        string getDetails<T1>(T1 obj) where T1 : vehicle; // Generic Constraint to ensure T1 is a vehicle or derived from vehicle where T is the type of the object being passed and T1 is the type of vehicle
    }
}
