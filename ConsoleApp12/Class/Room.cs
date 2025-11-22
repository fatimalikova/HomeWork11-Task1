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

        private static int _id = 0;
        public string Name { get; private set; }
        public int Price { get; private set; }
        public int PersonCapacity { get; private set; }
        public bool IsAvailable { get; set; } 

        public Room(string name, int price, int personCapacity)
        {
            if(string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Room name cannot be null or empty", nameof(name));
            if (price < 0)
                throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative");
            if (personCapacity <= 0)
                throw new ArgumentException("Person capacity must be greater than zero", nameof(personCapacity));
            Name = name;
            Price = price;
            PersonCapacity = personCapacity;
            Id = ++_id;

        }


        public string ShowInfo()
        {
            return $"Room Id: {Id}, Name: {Name}, Price: {Price}, IsAvailable: {IsAvailable}";
        }

        public override string ToString()
        {
            return ShowInfo();
            //return $"Room Id: {Id}, Name: {Name}, Price: {Price}, IsAvailable: {IsAvailable}";
        }

        
    }

}
