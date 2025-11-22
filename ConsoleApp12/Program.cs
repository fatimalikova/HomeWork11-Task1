using ConsoleApp12.Class;

namespace ConsoleApp12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Room room1 = new Room("Single", 100, 1);
            Room room2 = new Room("Double", 150, 2);
            Room room3 = new Room("Suite", 300, 4);
            
            Hotel hotel = new Hotel("Grand Hotel");
            hotel.AddRoom(room1);
            hotel.AddRoom(room2);
            hotel.AddRoom(room3);
            try
            {
                hotel.Reserve(2); 
                Console.WriteLine("Room 2 reserved successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }


        }
    }
    

    

    
    
}
