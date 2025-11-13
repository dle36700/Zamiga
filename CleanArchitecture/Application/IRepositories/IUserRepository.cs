using System.Threading.Tasks;
using Application.Common.Models;
using Domain.Entities;

namespace Application.IRepositories
{
    public interface IUserRepository
    {
        Task<PageResult<User>> GetUsersAsync(int pageNumber, int pageSize, string? searchTerm, string? sortColumn, string? sortOrder);
    }
}