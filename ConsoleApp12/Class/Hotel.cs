using ConsoleApp12.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12.Class
{
    internal class Hotel 
    {
        public string Name { get; private set; }
        private Room[] _rooms = new Room[0];
        private Room room;

        public void AddRoom(Room room)
        {
            if(room is null)
                throw new ArgumentNullException(nameof(room), "Room cannot be null");
            Array.Resize(ref _rooms, _rooms.Length + 1);
            _rooms[^1] = room;

        }

        public Hotel(string name)
        {
            if(string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Hotel name cannot be null or empty", nameof(name));
            Name = name;
        }

        public Hotel(Room room)
        {
            this.room = room;
        }

        public void Reserve(int? roomId)
        {
            if(roomId is null)
                throw new ArgumentException(nameof(roomId), "Room id is null");


            Room? room = _rooms.FirstOrDefault(r => r.Id == roomId); ;

            if (room == null)
                throw new NotFoundException($"Room with ID {roomId} not found.");

            if (!room.IsAvailable)
                throw new NotAvailableException($"Room {roomId} is not available.");

            room.IsAvailable = false;


        }
        
    }
}
