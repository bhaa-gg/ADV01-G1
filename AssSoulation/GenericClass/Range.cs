using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssSoulation.GenericClass
{
    internal class Range<T> where T : IComparable<T>
    {
   
        public T Minimum { get; set; }
        public T Maximum { get; set; }

        public Range(T minimum, T maximum)
        {
            if (minimum.CompareTo(maximum) > 0)
                throw new ArgumentException("Minimum value cannot be greater than maximum value.");
            Minimum = minimum;
            Maximum = maximum;
        }

        public  bool  IsInRange( [DisallowNull] T val) {
            return val.CompareTo(Minimum) >= 0 && val.CompareTo(Maximum) <= 0;
        }

        public dynamic Length() {
            dynamic max = Maximum , min = Minimum;
            if (Maximum is DateTime  && Minimum is DateTime ) return (max - min).TotalDays;
            if (Maximum is string  && Minimum is string ) return Math.Abs( max.Length -  min.Length);
            return Math.Abs(max  - min);
        }



    }
}
