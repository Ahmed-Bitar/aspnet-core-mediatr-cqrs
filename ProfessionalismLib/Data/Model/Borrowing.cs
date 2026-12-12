using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProfessionalismLib.Repo;

namespace ProfessionalismLib.Data.Model
{
    public class Borrowing : IEntity
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public int BookId { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public Member Member { get; set; }
        public Book Book { get; set; }

    }
}
