using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProfessionalismLib.Repo;

namespace ProfessionalismLib.Data.Model
{
    public class Member : IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public DateTime JoinDate { get; set; }
        public ICollection<Borrowing> Borrowings { get; set; }


    }
}
