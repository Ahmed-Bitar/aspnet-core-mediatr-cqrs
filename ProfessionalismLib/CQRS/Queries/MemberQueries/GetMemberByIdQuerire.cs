using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using ProfessionalismLib.Data.Model;

namespace ProfessionalismLib.CQRS.Queries.MemberQueries
{
    public class GetMemberByIdQuerire : IRequest<Member>
    {
        public int Id { get; }

        public GetMemberByIdQuerire(int id)
        {
            Id = id;
        }
    
    }
}
