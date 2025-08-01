using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericsFunctions
{
    /*
     * When we implement generics as a function or on method
     * we can use the type parameter to define the type of the input and output.
     * Syntax:
     * <accessmodifier><returntype> <functionname><T>(<T> input)
     * {
     * }
     */
    class myclass
    {
        internal void Display<T>(T a)
        {
            Console.WriteLine("value of a is "+a);
        }
        internal static void Show<T>(T a,T b)
        {
            Console.WriteLine("value of a is "+a+"value of b is "+b);
        }
        internal void print<T,K>(T a,K b)
        {
            Console.WriteLine("value of a is "+a+" value of b is "+b);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass obj = new myclass();
            obj.Display(10);
            obj.Display("Hello");
            obj.Display(10.5);
            obj.Display(true);
            myclass.Show<int>(10, 20);
            myclass.Show<string>("Hello", "World");
            myclass.Show<double>(10.5, 20.5);
            obj.print<int, string>(10, "Hello");
            obj.print<string, double>("Hello", 10.5);
            obj.print<bool, int>(true, 100);


        }
    }
}
