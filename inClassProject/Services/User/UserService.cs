using inClassProject.Data;
using inClassProject.Models;


namespace inClassProject.Services.Users
{
    internal class UserService 
    {
        private DataContext _db = new DataContext();
        public static User? _loggedInUser { get; private set; }
     

        public void Register()
        {
            Console.Write("Enter full name: ");
            string fullName = Console.ReadLine();

            Console.Write("Enter email: ");
            string email = Console.ReadLine();

            Console.Write("Enter password: ");
            string password = Console.ReadLine();

           

            User user = new User()
            {
                Name = fullName,
                Email = email,
                Password = password,
                

            };

            _db.Users.Add(user);
            _db.SaveChanges();
            Console.WriteLine("success");
        }
        public void Login()
        {
            Console.Write("Enter email: ");
            string email = Console.ReadLine();

            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            var user = _db.Users
                .FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user == null)
                throw new Exception("user not found.");

            Console.WriteLine(user);
            _loggedInUser = user;
            Console.WriteLine("success");
        }
        public void Logout() => _loggedInUser = null;
    }
}
