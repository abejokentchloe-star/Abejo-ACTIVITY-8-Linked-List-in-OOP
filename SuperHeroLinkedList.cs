using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abejo__ACTIVITY_8_Linked_List_in_OOP
{
    internal class SuperHeroWithAlias : SuperHero
    {
        public string Alias { get; set; }

        public SuperHeroWithAlias(string name, int age, string power, string alias)
            : base(name, age, power)
        {
            Alias = alias;
        }

        public override void Display()
        {
            Console.WriteLine($"Name: {Name} (AKA {Alias})\tAge: {Age}\tPower: {Power}");
        }
    }

    // Linked list manager
    internal class SuperHeroLinkedList
    {
        private LinkedList<SuperHero> players = new LinkedList<SuperHero>();

        public void Insert(SuperHero player)
        {
            players.AddLast(player);
            Console.WriteLine("Player added successfully.\n");
        }

        public void Remove(string name)
        {
            foreach (var player in players)
            {
                if (player.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    players.Remove(player);
                    Console.WriteLine("Player removed successfully.\n");
                    return;
                }
            }
            Console.WriteLine("Player not found.\n");
        }

        public void Display()
        {
            if (players.Count == 0)
            {
                Console.WriteLine("No players in the list.\n");
                return;
            }

            Console.WriteLine("=== Players List ===");
            int count = 1;
            foreach (var player in players)
            {
                Console.Write($"{count}. ");
                player.Display();
                Console.WriteLine();
                count++;
            }
        }
    }

    // Input utility
    internal static class UserInput
    {
        public static string GetString(string message)
        {
            Console.Write(message);
            return Console.ReadLine();
        }

        public static int GetInt(string message)
        {
            int value;
            while (true)
            {
                Console.Write(message);
                try
                {
                    value = Convert.ToInt32(Console.ReadLine());
                    return value;
                }
                catch
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                }
            }
        }
    }
}

