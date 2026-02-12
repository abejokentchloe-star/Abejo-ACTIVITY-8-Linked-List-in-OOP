using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abejo__ACTIVITY_8_Linked_List_in_OOP
{
    internal class SuperHero
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Power { get; set; }

        public SuperHero(string name, int age, string power)
        {
            Name = name;
            Age = age;
            Power = power;
        }

        public virtual void Display()
        {
            Console.WriteLine($"Name: {Name}\tAge: {Age}\tPower: {Power}");
        }
    }
}
