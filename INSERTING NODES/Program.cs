using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace INSERTING_NODES
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Rosaroso, Shiela Jane B.
            //IT402P

            LinkedList<string> friendLastName = new LinkedList<string>();

            Console.WriteLine(" ===== Enter the Last Name of your Friends ===== ");
            Console.WriteLine();

            for (int i = 1; i <= 5; i++)
            {
                Console.Write($"{i} Enter the Last Name of your Friend: ");
                string lastName = Console.ReadLine();
                friendLastName.AddLast(lastName);
            }

            Console.WriteLine("\n The Last Name of your Friends are:");
            foreach (string name in friendLastName)
            {
                Console.Write($" =>  {name}");
            }


            Console.ReadKey();
        }
    }
}
