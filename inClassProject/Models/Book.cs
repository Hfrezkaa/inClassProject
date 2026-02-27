using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inClassProject.Models
{
    internal class Book
    {
        public int Id { get; set; }
        public string Author { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Year { get; set; }
   

        public  List<BorrowedBooks> BorrowedBooks { get; set; } = new List<BorrowedBooks>();
      
        public User User { get; set; }
        public int UserId { get; set; }

        public override string ToString()
        {
            return $"id: {Id}, title: {Title}, descriptiom:{Description}, year: {Year}, ";
        }
    }
}
