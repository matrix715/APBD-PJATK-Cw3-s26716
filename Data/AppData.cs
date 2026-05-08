

using WebApplication1.Models;

namespace WebApplication1.Data;

 public static class AppData
    {
        public static List<Room> Rooms { get; set; } = new();
        public static List<Reservation> Reservations { get; set; } = new();

        public static void Initialize()
        {
            Rooms = new List<Room>
            {
                new Room
                {
                    Id = 1,
                    Name = "A101",
                    BuildingCode = "A",
                    Floor = 1,
                    Capacity = 20,
                    HasProjector = true,
                    IsActive = true
                },
                new Room
                {
                    Id = 2,
                    Name = "A202",
                    BuildingCode = "A",
                    Floor = 2,
                    Capacity = 40,
                    HasProjector = true,
                    IsActive = true
                },
                new Room
                {
                    Id = 3,
                    Name = "B105",
                    BuildingCode = "B",
                    Floor = 1,
                    Capacity = 15,
                    HasProjector = false,
                    IsActive = true
                },
                new Room
                {
                    Id = 4,
                    Name = "C301",
                    BuildingCode = "C",
                    Floor = 3,
                    Capacity = 60,
                    HasProjector = true,
                    IsActive = false
                },
                new Room
                {
                    Id = 5,
                    Name = "D110",
                    BuildingCode = "D",
                    Floor = 1,
                    Capacity = 25,
                    HasProjector = false,
                    IsActive = true
                }
            };

            Reservations = new List<Reservation>
            {
                new Reservation
                {
                    Id = 1,
                    RoomId = 1,
                    OrganizerName = "Jan Kowalski",
                    Topic = "Sprint Planning",
                    Date = new DateOnly(2026, 5, 10),
                    StartTime = new TimeOnly(9, 0),
                    EndTime = new TimeOnly(10, 0),
                    Status = "confirmed"
                },

                new Reservation
                {
                    Id = 2,
                    RoomId = 2,
                    OrganizerName = "Anna Nowak",
                    Topic = "Projekt AI",
                    Date = new DateOnly(2026, 5, 10),
                    StartTime = new TimeOnly(11, 0),
                    EndTime = new TimeOnly(13, 0),
                    Status = "planned"
                },

                new Reservation
                {
                    Id = 3,
                    RoomId = 3,
                    OrganizerName = "Piotr Zieliński",
                    Topic = "Daily Meeting",
                    Date = new DateOnly(2026, 5, 11),
                    StartTime = new TimeOnly(8, 30),
                    EndTime = new TimeOnly(9, 0),
                    Status = "confirmed"
                },

                new Reservation
                {
                    Id = 4,
                    RoomId = 1,
                    OrganizerName = "Katarzyna Wiśniewska",
                    Topic = "Rekrutacja",
                    Date = new DateOnly(2026, 5, 12),
                    StartTime = new TimeOnly(14, 0),
                    EndTime = new TimeOnly(15, 30),
                    Status = "cancelled"
                }
            };
        }
    }