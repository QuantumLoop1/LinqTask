using LinqProject;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("EasyTask");
            EasyTask.Run();

            Console.WriteLine("MediumTask");
            MediumTask.Run();

            Console.WriteLine("HardTask");
            HardTask.Run();

            Console.ReadLine();
        }
    }
}
