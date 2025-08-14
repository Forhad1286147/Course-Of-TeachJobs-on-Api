using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace TechJobs.Infrastructure.Repositories.SPGenericRepository.Interfaces
{
    public interface IGenericStoredProcedureRepository
    {
        Task<int> ExecuteScalarAsync(string procedureName, params SqlParameter[] parameters);
        Task ExecuteNonQueryAsync(string procedureName, params SqlParameter[] parameters);
        Task<T?> ExecuteReaderSingleAsync<T>(string procedureName, Func<DbDataReader, T> map, params SqlParameter[] parameters);
        Task<IEnumerable<T>> ExecuteReaderAsync<T>(string procedureName, Func<DbDataReader, T> map, params SqlParameter[] parameters);
    }
}
