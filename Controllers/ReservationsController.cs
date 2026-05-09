using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using TrainingCenter.Models;

namespace TrainingCenter.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationsController : ControllerBase
    {
        internal static List<Reservation> Reservations = new List<Reservation>
        {
            new Reservation
            {
                Id = 1, RoomId = 1, OrganizerName = "Jan Nowak", Topic = "Inauguracja roku akademickiego",
                Date = new DateTime(2026, 9, 1),  StartTime = new TimeSpan(9, 0, 0),  EndTime = new TimeSpan(11, 0, 0),  Status = "confirmed"
            },
            new Reservation
            {
                Id = 2, RoomId = 2, OrganizerName = "Anna Kowalska", Topic = "Warsztaty z HTTP i REST",
                Date = new DateTime(2026, 5, 10), StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(12, 30, 0), Status = "confirmed"
            },
            new Reservation
            {
                Id = 3, RoomId = 3, OrganizerName = "Piotr Wiśniewski", Topic = "Spotkanie kadry kierowniczej",
                Date = new DateTime(2026, 5, 20), StartTime = new TimeSpan(13, 0, 0), EndTime = new TimeSpan(14, 0, 0),  Status = "planned"
            },
            new Reservation
            {
                Id = 4, RoomId = 4, OrganizerName = "Maria Zielińska", Topic = "Szkolenie z bezpieczeństwa IT",
                Date = new DateTime(2026, 3, 15), StartTime = new TimeSpan(8, 0, 0),  EndTime = new TimeSpan(16, 0, 0),  Status = "confirmed"
            },
            new Reservation
            {
                Id = 5, RoomId = 1, OrganizerName = "Tomasz Dąbrowski", Topic = "Konferencja DevOps",
                Date = new DateTime(2026, 6, 5),  StartTime = new TimeSpan(9, 0, 0),  EndTime = new TimeSpan(17, 0, 0),  Status = "planned"
            },
            new Reservation
            {
                Id = 6, RoomId = 2, OrganizerName = "Ewa Kamińska", Topic = "Kurs programowania C#",
                Date = new DateTime(2026, 4, 1),  StartTime = new TimeSpan(14, 0, 0), EndTime = new TimeSpan(16, 0, 0),  Status = "cancelled"
            },
        };

        private static int _nextId = 7;

        [HttpGet]
        public IActionResult GetAll(
            [FromQuery] DateTime? date,
            [FromQuery] string status,
            [FromQuery] int? roomId)
        {
            var result = Reservations.AsEnumerable();

            if (date.HasValue)
                result = result.Where(r => r.Date.Date == date.Value.Date);

            if (!string.IsNullOrWhiteSpace(status))
                result = result.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));

            if (roomId.HasValue)
                result = result.Where(r => r.RoomId == roomId.Value);

            return Ok(result.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetById([FromRoute] int id)
        {
            var reservation = Reservations.FirstOrDefault(r => r.Id == id);
            if (reservation is null) return NotFound();
            return Ok(reservation);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Reservation reservation)
        {
            var room = RoomsController.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
            if (room is null)
                return NotFound(new { message = $"Room with id {reservation.RoomId} does not exist." });

            if (!room.IsActive)
                return BadRequest(new { message = $"Room '{room.Name}' is not active and cannot be reserved." });

            bool hasOverlap = Reservations.Any(r =>
                r.RoomId == reservation.RoomId &&
                r.Date.Date == reservation.Date.Date &&
                r.StartTime < reservation.EndTime &&
                reservation.StartTime < r.EndTime);

            if (hasOverlap)
                return Conflict(new { message = "The room is already reserved during the requested time slot." });

            reservation.Id = _nextId++;
            Reservations.Add(reservation);
            return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
        }

        [HttpPut("{id}")]
        public IActionResult Update([FromRoute] int id, [FromBody] Reservation updated)
        {
            var existing = Reservations.FirstOrDefault(r => r.Id == id);
            if (existing is null) return NotFound();

            existing.RoomId        = updated.RoomId;
            existing.OrganizerName = updated.OrganizerName;
            existing.Topic         = updated.Topic;
            existing.Date          = updated.Date;
            existing.StartTime     = updated.StartTime;
            existing.EndTime       = updated.EndTime;
            existing.Status        = updated.Status;

            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete([FromRoute] int id)
        {
            var reservation = Reservations.FirstOrDefault(r => r.Id == id);
            if (reservation is null) return NotFound();

            Reservations.Remove(reservation);
            return NoContent();
        }
    }
}
