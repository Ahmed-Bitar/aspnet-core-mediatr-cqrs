using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using ProfessionalismLib.Data.Model;

namespace ProfessionalismLib.CQRS.Commands.MemberCommand
{
    public record InsertMemberCommand(Member member) : IRequest<Member>;

}
