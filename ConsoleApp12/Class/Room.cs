using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12.Class
{
    public class Room
    {
        public int Id { get; }
        private int _id;
        public string Name { get; set; }
        public int Price { get; set; }
        public int PersonCapacity { get; set; }

        public Room(string name, int price, int personCapacity)
        {
            Name = name;
            Price = price;
            PersonCapacity = personCapacity;

        }


        public bool IsAvailable { get; set; } = true;
        public string ShowInfo()
        {
            return $"Room Id: {Id}, Name: {Name}, Price: {Price}, IsAvailable: {IsAvailable}";
        }

        public override string ToString()
        {
            return ShowInfo();
            //return $"Room Id: {Id}, Name: {Name}, Price: {Price}, IsAvailable: {IsAvailable}";
        }

        public Room()
        {
            Id = ++_id;
        }
    }

}
