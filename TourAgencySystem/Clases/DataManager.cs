using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;

namespace TourAgencySystem
{
    public class DataManager
    {
        private const string USERS_FILE = "users.json";
        private const string TOURS_FILE = "tours.json";
        private const string RESERVATIONS_FILE = "reservations.json";

        // Методы для работы с пользователями
        public List<User> LoadUsers()
        {
            if (!File.Exists(USERS_FILE))
                return new List<User>();

            string json = File.ReadAllText(USERS_FILE);
            return JsonConvert.DeserializeObject<List<User>>(json) ?? new List<User>();
        }

        public void SaveUsers(List<User> users)
        {
            string json = JsonConvert.SerializeObject(users, Formatting.Indented);
            File.WriteAllText(USERS_FILE, json);
        }

        // Методы для работы с турами
        public List<Tour> LoadTours()
        {
            if (!File.Exists(TOURS_FILE))
                return new List<Tour>();

            string json = File.ReadAllText(TOURS_FILE);
            return JsonConvert.DeserializeObject<List<Tour>>(json) ?? new List<Tour>();
        }

        public void SaveTours(List<Tour> tours)
        {
            string json = JsonConvert.SerializeObject(tours, Formatting.Indented);
            File.WriteAllText(TOURS_FILE, json);
        }

        // Методы для работы с бронированиями
        public List<Reservation> LoadReservations()
        {
            if (!File.Exists(RESERVATIONS_FILE))
                return new List<Reservation>();

            string json = File.ReadAllText(RESERVATIONS_FILE);
            return JsonConvert.DeserializeObject<List<Reservation>>(json) ?? new List<Reservation>();
        }

        public void SaveReservations(List<Reservation> reservations)
        {
            string json = JsonConvert.SerializeObject(reservations, Formatting.Indented);
            File.WriteAllText(RESERVATIONS_FILE, json);
        }

        // Инициализация тестовых данных (при первом запуске)
        public void InitializeSampleData()
        {
            if (!File.Exists(USERS_FILE))
            {
                var users = new List<User>
                {
                    new User {
                        Id = 1,
                        Username = "admin",
                        Password = "admin123",
                        FullName = "Администратор",
                        Role = UserRole.Admin,
                        Email = "admin@agency.com",
                        Phone = "+79991112233"
                    },
                    new User {
                        Id = 2,
                        Username = "worker1",
                        Password = "worker123",
                        FullName = "Иванов Иван",
                        Role = UserRole.Worker,
                        Email = "ivanov@agency.com",
                        Phone = "+79992223344"
                    },
                    new User {
                        Id = 3,
                        Username = "client1",
                        Password = "client123",
                        FullName = "Петров Петр",
                        Role = UserRole.Client,
                        Email = "petrov@mail.com",
                        Phone = "+79993334455"
                    }
                };
                SaveUsers(users);
            }

            if (!File.Exists(TOURS_FILE))
            {
                var tours = new List<Tour>
                {
                    new Tour {
                        Id = 1,
                        Name = "Отдых в Турции",
                        Country = "Турция",
                        City = "Анталия",
                        StartDate = DateTime.Now.AddDays(10),
                        EndDate = DateTime.Now.AddDays(17),
                        Price = 45000,
                        AvailablePlaces = 15
                    },
                    new Tour {
                        Id = 2,
                        Name = "Экскурсия по Европе",
                        Country = "Италия",
                        City = "Рим",
                        StartDate = DateTime.Now.AddDays(20),
                        EndDate = DateTime.Now.AddDays(30),
                        Price = 85000,
                        AvailablePlaces = 8
                    },
                    new Tour {
                        Id = 3,
                        Name = "Горнолыжный курорт",
                        Country = "Россия",
                        City = "Сочи",
                        StartDate = DateTime.Now.AddDays(5),
                        EndDate = DateTime.Now.AddDays(12),
                        Price = 35000,
                        AvailablePlaces = 20
                    }
                };
                SaveTours(tours);
            }

            if (!File.Exists(RESERVATIONS_FILE))
            {
                var reservations = new List<Reservation>
                {
                    new Reservation {
                        Id = 1,
                        TourId = 1,
                        ClientId = 3,
                        PersonsCount = 2,
                        TotalPrice = 90000,
                        Status = ReservationStatus.Confirmed,
                        WorkerId = 2
                    }
                };
                SaveReservations(reservations);
            }
        }
    }
}