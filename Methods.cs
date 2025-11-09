using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ToDoApp
{
    public class Methods
    {

      
        public string AddItem(List<string> items)
        {
            Console.Write("Enter the item you want to add!: ");
            string user_item = Console.ReadLine();
            items.Add(user_item);
            Console.WriteLine("Item has ben added!");
            Console.WriteLine("*****************");
            return user_item;
        }

        public void removeitem(List<string> items)
        {
            Console.WriteLine(" Enter the item you want to remove!");
            string user_item = Console.ReadLine();
            if(items.Remove(user_item))
            {
                Console.WriteLine("Item has been removed!");
                Console.WriteLine("**********************");
            } 
            else
            {
                Console.WriteLine("Item not found in the list!");
            }

        }


        public void ViewItems (List<string> items)
        {
            if (items.Count==0)
            {
                Console.WriteLine("The list is empty!.");
                Console.WriteLine("******************");
            }
            else
            {
                Console.WriteLine("Items in the list:");
                Console.WriteLine("*****************");
                foreach (string item in items)
                {
                    Console.WriteLine("- " + item);
                }
            }

        }




    }
}
