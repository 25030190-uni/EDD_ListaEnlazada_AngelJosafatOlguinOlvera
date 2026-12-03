using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recursividad
{
    internal class Program
    {
        static int suma(int n)
        {
            if (n == 1)
                return 1;
            else
                return n + suma(n - 1);
        }
        static void Main(string[] args)
        {
           
        }
    }
}
