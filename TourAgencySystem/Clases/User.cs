using System;

namespace TourAgencySystem
{
    public enum UserRole
    {
        Admin = 1,
        Worker = 2,
        Client = 3
    }

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public UserRole Role { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public User()
        {
            CreatedDate = DateTime.Now;
        }
    }
}