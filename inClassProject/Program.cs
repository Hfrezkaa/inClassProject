
using inClassProject.Data;
using inClassProject.Menu;
using inClassProject.Services.Books;
using inClassProject.Services.Users;

DataContext _db = new DataContext();




while (true)
{
    Console.WriteLine("======== menu ========");
    Console.WriteLine("1. user menu");
    Console.WriteLine("2. books menu");

    Console.Write("Enter key: ");
    string key = Console.ReadLine();

    if (key == "1")
    {
        Console.Clear();
        UsersMenu.Start();
    }
    else if (key == "2")
    {
        Console.Clear();

        if (UserService._loggedInUser == null)
        {
            Console.WriteLine("Unauthorized!");
        }
        else
        {
            BookMenu.Start();
        }
    }
    else break;
}