using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics
{
    //class Myclass
    //{
    //    internal void Display<T>(T u)
    //    {
    //        Console.WriteLine(u);
    //    }
    //    internal void Add<T>(T a, T b)
    //    {
    //        Console.WriteLine("value of a :" + a);
    //        Console.WriteLine("value of b:" + b);

    //    }

    //}
    //internal class Program
    //{

    //    static void Main(string[] args)
    //    {
    //        Myclass obj = new Myclass();
    //        obj.Display<int>(100);
    //        obj.Display<string>("hello");
    //        obj.Display<double>(3.14);
    //        obj.Add<string>("siri", "raj");
    //        obj.Add<int>(10, 20);
    //        obj.Add<bool>(true, false);

    //    }
    //}

    using System;
    namespace Generics
    {
        class Student
        {
            internal void StudentDisplay<T, K, L>(T a, K b, L c)
            {
                Console.WriteLine("student id is:" + a);
                Console.WriteLine("student name is:" + b);
                Console.WriteLine("student fee is:" + c);
            }
        }
        internal class program
        {
            static void Main(string[] args)
            {
                Student s = new Student();
                s.StudentDisplay<int, string, double>(1, "siri", 65000);
                Console.ReadLine();
            }
        }
    }


}
