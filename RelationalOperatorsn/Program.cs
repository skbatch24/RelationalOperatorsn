using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace RelationalOperatorsn
{
    /*
     * Relational Operators: are used to find relation between two numbers.
     * >
     * >=
     * <
     * <=
     * ==
     * !=
     * ex:a>b 
     * here a and b are operands where as > is an operator.
     * the resultant will be a boolean result means true or false.
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number");
            int a=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter a number");
            int b=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("(a>b) is {0} ",a>b);//True
            Console.WriteLine("(a<b) is  {0}", a < b);//false
            Console.WriteLine("(a>=b) is {0}",a>=b);//
            Console.WriteLine("a<=b) is {0}", a <= b);
            Console.WriteLine("(a==b) is  {0}", a == b);
            Console.WriteLine("(a!=b) is {0}", a != b);
           
        }
    }
}
