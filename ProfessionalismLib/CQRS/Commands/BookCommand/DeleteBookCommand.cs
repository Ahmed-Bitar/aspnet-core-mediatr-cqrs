using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using ProfessionalismLib.CQRS.Commands.BookCommand;
using ProfessionalismLib.Data.Model;

namespace ProfessionalismLib.CQRS.Commands.BookCommand
{
    public record DeleteBookCommand(Book Book) : IRequest<Book>;

}
