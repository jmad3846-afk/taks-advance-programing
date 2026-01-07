using System;
using System.Collections.Generic;
using System.Linq;
using wherer_house_managment_system.Models;

namespace wherer_house_managment_system.Services
{
    public class AuthService
    {
        private FileService _fileService = new FileService();
        private const string FileName = "users.json";

        // متغير ستاتيك لحفظ المستخدم الحالي المسجل دخوله
        public static User CurrentUser { get; private set; }

        public bool Register(string username, string password, string email, UserRole role)
        {
            var users = _fileService.Load<User>(FileName);
            if (users.Any(u => u.Username == username)) return false; // المستخدم موجود مسبقاً

            users.Add(new User
            {
                ID = users.Count + 1,
                Username = username,
                Password = password,
                Email = email,
                Role = role
            });

            _fileService.Save(users, FileName);
            return true;
        }

        public bool Login(string username, string password)
        {
            var users = _fileService.Load<User>(FileName);
            var user = users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                CurrentUser = user;
                return true;
            }
            return false;
        }

        public static void Logout() => CurrentUser = null;
    }
}