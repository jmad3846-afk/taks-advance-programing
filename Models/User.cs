using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace wherer_house_managment_system.Models
{
    public enum UserRole { Admin, Employee }

    public class User
    {
        public int ID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public UserRole Role { get; set; }

        // الحقل الخاص الذي يخزن القيمة الفعلية
        private string _email;

        // الخاصية العامة التي تحتوي على التحقق (Regex)
        public string Email
        {
            get => _email;
            set
            {
                // استخدام Regex للتحقق من البريد الإلكتروني
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

                if (regex.IsMatch(value))
                {
                    _email = value;
                }
                else
                {
                    // سيتم رمي استثناء في حال كان الإدخال خاطئاً
                    throw new System.Exception("البريد الإلكتروني غير صحيح، يرجى إدخال صيغة صحيحة (example@domain.com)");
                }
            }
        }
    }
}
