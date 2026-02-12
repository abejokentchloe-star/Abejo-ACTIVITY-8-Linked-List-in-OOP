using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abejo__ACTIVITY_8_Linked_List_in_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SuperHeroLinkedList list = new SuperHeroLinkedList();
            int choice;

            do
            {
                Console.WriteLine("\n=== SUPERHERO MENU ===");
                Console.WriteLine("1. Add Player");
                Console.WriteLine("2. Remove Player");
                Console.WriteLine("3. Display Players");
                Console.WriteLine("4. Exit");
                Console.WriteLine("5. Add Player with Alias (Derived Class)");

                choice = UserInput.GetInt("Choose an option: ");

                switch (choice)
                {
                    case 1:
                        {
                            string name = UserInput.GetString("Name: ");
                            int age = UserInput.GetInt("Age: ");
                            string power = UserInput.GetString("Power: ");
                            list.Insert(new SuperHero(name, age, power));
                            break;
                        }
                    case 2:
                        {
                            string name = UserInput.GetString("Enter name to remove: ");
                            list.Remove(name);
                            break;
                        }
                    case 3:
                        {
                            list.Display();
                            break;
                        }
                    case 4:
                        {
                            Console.WriteLine("Exiting program...");
                            break;
                        }
                    case 5:
                        {
                            string name = UserInput.GetString("Name: ");
                            int age = UserInput.GetInt("Age: ");
                            string power = UserInput.GetString("Power: ");
                            string alias = UserInput.GetString("Alias: ");
                            list.Insert(new SuperHeroWithAlias(name, age, power, alias));
                            break;
                        }
                    default:
                        {
                            Console.WriteLine("Invalid choice. Please try again.");
                            break;
                        }
                }

            } while (choice != 4);
        }
    }
}
