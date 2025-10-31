using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserControls1.Data
{
    public class UserContext
    {
        public static List<User> Users { get; set; } =
            new()
            {
                new User()
                {
                    Id = 1,
                    Name = "Иванов Иван Иванович",
                    Age = 15,
                    Login = "111",
                    Password = "111"
                },
                new User()
                {
                    Id = 2,
                    Name = "Сергеев Сергей Сергеевич",
                    Age = 17,
                    Login = "222",
                    Password = "222"
                },
                new User()
                {
                    Id = 3,
                    Name = "Изнаирова Анна Анатольевна",
                    Age = 16,
                    Login = "333",
                    Password = "333"
                },
                new User()
                {
                    Id = 4,
                    Name = "Петрова Маргарита Александровна",
                    Age = 20,
                    Login = "444",
                    Password = "444"
                },
            };
    }
}
