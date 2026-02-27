

namespace inClassProject.Models
{
    internal class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public bool IsAdmin { get; set; } = false;

        public List<Book> Books { get; set; } = new List<Book>();
        public List<BorrowedBooks> BorrowedBooks { get; set; } = new List<BorrowedBooks>();

       

        public override string ToString()
        {
            return $"id: {Id}, Name: {Name}, Email:{Email}, IsAdmin: {IsAdmin}";
        }
    }
}
