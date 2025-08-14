using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechJobs.Infrastructure.Repositories.SPGenericRepository.Interfaces
{
    public interface ISPBasedGenericRepository<T> where T : class
    {
        Task<int> AddWithSPAsync(T entity);
        Task UpdateWithSPAsync(T entity);
        Task DeleteWithSPAsync(int id);
        Task<T?> GetByIdWithSPAsync(int id);
        Task<IEnumerable<T>> GetAllWithSPAsync();
    }
}
