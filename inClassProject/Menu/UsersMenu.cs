using inClassProject.Services.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inClassProject.Menu
{
    internal class UsersMenu
    {
        private static UserService _userService = new UserService();

        public static void Start()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("======= user menu ========");
                    Console.WriteLine("1. register");
                    Console.WriteLine("2. login");
                    Console.WriteLine("3. logout");
                    Console.WriteLine("4. exit");

                    Console.Write("Enter key: ");
                    string key = Console.ReadLine();

                    if (key == "1")
                    {
                        Console.Clear();
                        _userService.Register();
                    }
                    else if (key == "2")
                    {
                        Console.Clear();
                        _userService.Login();
                    }
                    else if (key == "3")
                    {
                        Console.Clear();
                        _userService.Logout();
                    }
                    else if (key == "4")
                    {
                        Console.Clear();
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid key!");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
    }
}
