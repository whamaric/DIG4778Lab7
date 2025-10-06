using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestDLLManaged
{
    public class TestDLLManaged
    {
        // Sorts the array in-place, similar to the C++ std::sort
        public void TestSort(int[] a)
        {
            if (a == null) throw new ArgumentNullException(nameof(a));
            Array.Sort(a);
        }
    }
}
