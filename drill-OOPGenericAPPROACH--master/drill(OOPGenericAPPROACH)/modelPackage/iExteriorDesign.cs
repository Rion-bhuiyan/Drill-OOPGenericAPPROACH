using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace drill_OOPGenericAPPROACH_.modelPackage
{
    public interface iExteriorDesign
    {
        void addExteriorDesign(params string[] designs);
        string getExteriorDesign();
    }
}
