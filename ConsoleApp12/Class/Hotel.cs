using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12.Class
{
    internal class Hotel : Room
    {
       
        private List<Room> Rooms { get; set; } = new List<Room>();
        public void AddRoom(Room room)
        {
            Rooms.Add(room);
        }

        public Hotel(string name){
             Name = name;
        }

        public void Reverse(int? roomId)
        {
            if(roomId is null)
                throw new ArgumentException(nameof(roomId), "Room id is null");


            var room = Rooms.Find(r => r.Id == roomId);
            if(room is null)
                throw new Exceptions.NotFoundException($"Room with id {roomId} not found");

            if(!room.IsAvailable)
                throw new Exceptions.NotAvailableException($"Room with id {roomId} is not available");
        }
        
    }
}
