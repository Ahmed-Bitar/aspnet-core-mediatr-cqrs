using CQRS_Lib.Data;
using MediatR;
using ProfessionalismLib.Data.Model;

public class GetAllBookQueries : IRequest<List<Book>>
{
}
