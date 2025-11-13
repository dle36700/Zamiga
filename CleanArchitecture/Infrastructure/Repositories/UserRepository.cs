using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Application.IRepositories;
using Application.Common.Models;
using Domain.Entities;
using Infrastructure.Persistence; // Để tiêm AppDbContext

namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PageResult<User>> GetUsersAsync(int pageNumber, int pageSize, string? searchTerm, string? sortColumn, string? sortOrder)
        {
            var query = _context.users.AsQueryable();

            // 1. Filtering
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                // Chỉ lọc theo Name vì User entity hiện tại không có Email
                query = query.Where(u => u.Name.Contains(searchTerm));
            }

            // 2. Sorting
            if (!string.IsNullOrWhiteSpace(sortColumn))
            {
                switch (sortColumn.ToLower())
                {
                    case "name":
                        query = (sortOrder?.ToLower() == "desc") ? query.OrderByDescending(u => u.Name) : query.OrderBy(u => u.Name);
                        break;
                    case "age":
                        query = (sortOrder?.ToLower() == "desc") ? query.OrderByDescending(u => u.Age) : query.OrderBy(u => u.Age);
                        break;
                    // Thêm các trường hợp khác cho các cột có thể sắp xếp
                    default:
                        query = query.OrderBy(u => u.Id); // Sắp xếp mặc định
                        break;
                }
            }
            else
            {
                query = query.OrderBy(u => u.Id); // Sắp xếp mặc định nếu không có sortColumn
            }

            // 3. Lấy tổng số lượng (trước khi phân trang)
            var totalCount = await query.CountAsync();

            // 4. Phân trang
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PageResult<User>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
    }
}
