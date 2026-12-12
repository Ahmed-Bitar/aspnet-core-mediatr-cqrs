using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using ProfessionalismLib.Data.Model;

namespace ProfessionalismLib.CQRS.Commands.BorrowingCommand
{
    public record UpdateBorrowingCommand(Borrowing Borrowing) : IRequest<Borrowing>;

}
