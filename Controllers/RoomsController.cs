using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using TrainingCenter.Models;

namespace TrainingCenter.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    {
        internal static List<Room> Rooms = new List<Room>
        {
            new Room { Id = 1, Name = "Aula Główna",            BuildingCode = "A", Floor = 0, Capacity = 120, HasProjector = true,  IsActive = true  },
            new Room { Id = 2, Name = "Lab 204",                BuildingCode = "B", Floor = 2, Capacity = 24,  HasProjector = true,  IsActive = true  },
            new Room { Id = 3, Name = "Sala Konferencyjna",     BuildingCode = "A", Floor = 1, Capacity = 30,  HasProjector = false, IsActive = true  },
            new Room { Id = 4, Name = "Pracownia Komputerowa",  BuildingCode = "C", Floor = 3, Capacity = 40,  HasProjector = true,  IsActive = true  },
            new Room { Id = 5, Name = "Sala Warsztatowa",       BuildingCode = "B", Floor = 1, Capacity = 15,  HasProjector = false, IsActive = false },
            new Room { Id = 6, Name = "Sala Wykładowa 101",     BuildingCode = "C", Floor = 1, Capacity = 80,  HasProjector = true,  IsActive = true  },
        };

        private static int _nextId = 7;

        [HttpGet]
        public IActionResult GetAll(
            [FromQuery] int? minCapacity,
            [FromQuery] bool? hasProjector,
            [FromQuery] bool? activeOnly)
        {
            var result = Rooms.AsEnumerable();

            if (minCapacity.HasValue)
                result = result.Where(r => r.Capacity >= minCapacity.Value);

            if (hasProjector.HasValue)
                result = result.Where(r => r.HasProjector == hasProjector.Value);

            if (activeOnly == true)
                result = result.Where(r => r.IsActive);

            return Ok(result.ToList());
        }

        [HttpGet("building/{buildingCode}")]
        public IActionResult GetByBuilding([FromRoute] string buildingCode)
        {
            var rooms = Rooms
                .Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(rooms);
        }

        [HttpGet("{id}")]
        public IActionResult GetById([FromRoute] int id)
        {
            var room = Rooms.FirstOrDefault(r => r.Id == id);
            if (room is null) return NotFound();
            return Ok(room);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Room room)
        {
            room.Id = _nextId++;
            Rooms.Add(room);
            return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
        }

        [HttpPut("{id}")]
        public IActionResult Update([FromRoute] int id, [FromBody] Room updated)
        {
            var existing = Rooms.FirstOrDefault(r => r.Id == id);
            if (existing is null) return NotFound();

            existing.Name         = updated.Name;
            existing.BuildingCode = updated.BuildingCode;
            existing.Floor        = updated.Floor;
            existing.Capacity     = updated.Capacity;
            existing.HasProjector = updated.HasProjector;
            existing.IsActive     = updated.IsActive;

            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete([FromRoute] int id)
        {
            var room = Rooms.FirstOrDefault(r => r.Id == id);
            if (room is null) return NotFound();

            var today = DateTime.Today;
            bool hasFutureReservations = ReservationsController.Reservations
                .Any(r => r.RoomId == id && r.Date.Date >= today);

            if (hasFutureReservations)
                return Conflict(new { message = "Cannot delete a room that has future reservations." });

            Rooms.Remove(room);
            return NoContent();
        }
    }
}
