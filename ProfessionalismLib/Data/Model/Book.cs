using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProfessionalismLib.Repo;

namespace ProfessionalismLib.Data.Model
{
    public class Book: IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public DateTime PublishedDate { get; set; }
        public ICollection<Borrowing> Borrowings { get; set; }

    }
}
