using inClassProject.Services.Books;

namespace inClassProject.Menu
{
    internal class BookMenu
    {
        private static BookService _bookService = new BookService()
        {

        };
       
        public static void Start()
        {
            while (true)
            {
                Console.WriteLine("========= task menu =========");
                Console.WriteLine("1. create book");
                Console.WriteLine("2. Show Users book");
                Console.WriteLine("3. update book");
                Console.WriteLine("4. borrow books");
                Console.WriteLine("5. delete book");
                Console.WriteLine("6. find book");
                Console.WriteLine("7. show books");
            
                Console.WriteLine("9. exit");

                Console.Write("Enter key: ");
                string key = Console.ReadLine();

                if (key == "1")
                {
                    Console.Clear();
                    _bookService.CreateBook();
                }
                else if (key == "2")
                {
                    Console.Clear();
                    _bookService.ShowUserBooks();
                }
                else if (key == "3")
                {
                    Console.Clear();
                    _bookService.UpdateBook();
                }
                else if (key == "4")
                {
                    Console.Clear();
                    _bookService.BorrowBook();
                }
                else if (key == "5")
                {
                    Console.Clear();
                    _bookService.DeleteBook();
                }
                else if (key == "6")
                {
                    Console.Clear();
                    _bookService.FindBook();
                }
                else if (key == "7")
                {
                    Console.Clear();
                    _bookService.ShowBooks();
                }
             
                else if (key == "9")
                {
                    Console.Clear();
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid key!");
                }
            }
        }
    }
}
