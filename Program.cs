using System.Security.Cryptography.X509Certificates;
using System;
using System.Collections.Generic;

namespace ToDoApp
{
    internal class Program:Methods
    {
        static void Main(string[] args)
        {

            Methods methods = new Methods();

            List<string> Listitems = new List<string>();
            while (true)
            {
                Console.WriteLine("1:Add an item to a list ");
                Console.WriteLine("2:Remove an item from a list ");
                Console.WriteLine("3:View all items in a list ");
                Console.WriteLine("4:Exit ");

                Console.WriteLine("");
                Console.Write("Select an option (1-4): ");
                string choice = Console.ReadLine();


                switch (choice)
                {
                    case "1":
                        methods.AddItem(Listitems);
                        break;

                        case "2":
                        methods.removeitem(Listitems);
                        break;

                        case "3":
                        methods.ViewItems(Listitems);
                        break;
                        case "4":
                        Console.WriteLine("Exiting the application. Goodbye!");
                        break;

                }





            }
        }
      
    }
}
