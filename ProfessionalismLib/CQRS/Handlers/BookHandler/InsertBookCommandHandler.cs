using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CQRS_Lib.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ProfessionalismLib.CQRS.Commands.BookCommand;
using ProfessionalismLib.Data.Model;
using ProfessionalismLib.Repo;

namespace ProfessionalismLib.CQRS.Handlers.BookHandler
{
    public class InsertBookCommandHandler : IRequestHandler<InsertBookCommand, Book>
    {
        public  IBaseRepo<Book> _baseRepo { get; }

        public InsertBookCommandHandler(IBaseRepo<Book> _baseRepo)
        {
            this._baseRepo = _baseRepo;
        }
        public async Task<Book> Handle(InsertBookCommand request, CancellationToken cancellationToken)
        {

            await _baseRepo.InsertItem(request.book);
            return await Task.FromResult(request.book);

        }
    }
}
