using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inClassProject.Models
{
    internal class BorrowedBooks
    {
        [Key] 
        public int Id { get; set; }

        public User User { get; set; }
        public int UserId { get; set; }

        public Book Book { get; set; }
        public int BookId { get; set; }
    }
}
