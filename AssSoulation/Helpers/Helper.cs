using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssSoulation.Helpers
{
    internal class Helper
    {

        public static void Swap<T>(ref T val1 ,ref T vat2) { 
            T temp = val1;
            val1 = vat2;
            vat2 = temp;
        }

    }
}
