

using inClassProject.Data;
using inClassProject.Models;
using System.Reflection.Metadata;

namespace inClassProject.Services.Books
{
    internal class BookService
    {
        private DataContext _db = new DataContext();

        public void CreateBook() 
        {

            Console.Write("enter Title");
            string title = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(title))
                throw new Exception("Title is required.");

            Console.Write("enter Description");
            string description = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(description))
                throw new Exception("description is required.");

            Console.Write("enter Author");
            string author = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(author))
                throw new Exception("author is required.");

            Console.Write("enter year");
            int year =  int.Parse(Console.ReadLine());

            if (year < 1600)
                throw new Exception("year is bad.");

            Book book = new Book()
            {
                Title = title,
                Description = description,
                Author = author,
                Year = year

            };

            Console.WriteLine("book has successfully added");
            _db.SaveChanges();
        }


        public void ShowUserBooks()
        {
            ShowBooks();

            Console.Write("enter users id:");
            int userId = int.Parse(Console.ReadLine());

            if (userId <= 0)
                throw new Exception("user id shoudl be higher then zero");

            var book = _db.Books
                .FirstOrDefault(b => b.UserId == userId);

            foreach (var items in _db.Books)
            {
                Console.WriteLine(items);
            }
        }

        public void UpdateBook() 
        {
            ShowBooks();

            Console.Write("enter book id");
            int id = int.Parse(Console.ReadLine());
            if (id <= 0)
                throw new Exception("user id shoudl be higher then zero");

            var book = _db.Books.First(b => b.Id == id);


            Console.Write("enter Title");
            string title = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(title))
                throw new Exception("Title is required.");

            Console.Write("enter Description");
            string description = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(description))
                throw new Exception("description is required.");

            Console.Write("enter Author");
            string author = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(author))
                throw new Exception("author is required.");

            Console.Write("enter year");
            int year = int.Parse(Console.ReadLine());

            if (year < 1600)
                throw new Exception("year is bad.");

            Book bookss = new Book()
            {
                Title = title,
                Description = description,
                Author = author,
                Year = year

            };

            _db.SaveChanges();

        }
        public void DeleteBook() 
        {
            ShowBooks();

            Console.Write("enter book id");
            int id = int.Parse(Console.ReadLine());

            if (id <= 0)
                throw new Exception("user id shoudl be higher then zero");

            var book = _db.Books.FirstOrDefault(b => b.Id == id);

            _db.Books.Remove(book);
            _db.SaveChanges();

        }
        public void FindBook() 
        {
            ShowBooks();

            Console.Write("enter book id");
            int id = int.Parse(Console.ReadLine());

            if (id <= 0)
                throw new Exception("user id shoudl be higher then zero");

            var book = _db.Books.FirstOrDefault(b => b.Id == id);

           foreach (var item in _db.Books)
            {
                Console.WriteLine(item);
            }

            _db.SaveChanges();
        }
        public void ShowBooks() 
        {
            foreach (var item in _db.Books)
            {
                Console.WriteLine(item);
            }
        }

        public void BorrowBook()
        {
            ShowBooks();

            Console.Write("enter book id");
            int id = int.Parse(Console.ReadLine());

            Console.Write("enter book id");
            int userId = int.Parse(Console.ReadLine());

            if (id <= 0)
                throw new Exception("user id shoudl be higher then zero");

            var book = _db.Books.FirstOrDefault(b => b.Id == id);

            BorrowedBooks borrowedBooks = new BorrowedBooks()
            {
              BookId = id,
              UserId = userId
            };


            _db.SaveChanges();
        }


      
       
    }
}
