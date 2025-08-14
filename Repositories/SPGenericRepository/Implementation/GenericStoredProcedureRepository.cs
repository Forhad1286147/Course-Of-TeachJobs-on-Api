using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TechJobs.Infrastructure.Data;
using TechJobs.Infrastructure.Repositories.SPGenericRepository.Interfaces;

namespace TechJobs.Infrastructure.Repositories.SPGenericRepository.Implementation
{
    public class GenericStoredProcedureRepository:IGenericStoredProcedureRepository
    {
        private readonly TechJobsDbContext _db;

        public GenericStoredProcedureRepository(TechJobsDbContext db)
        {
            _db = db;
        }
        public async Task<int> ExecuteScalarAsync(string procedureName, params SqlParameter[] parameters)
        {
            using var command = _db.Database.GetDbConnection().CreateCommand();
            command.CommandText = procedureName;
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddRange(parameters);

            await _db.Database.OpenConnectionAsync();
            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task ExecuteNonQueryAsync(string procedureName, params SqlParameter[] parameters)
        {
            using var command = _db.Database.GetDbConnection().CreateCommand();
            command.CommandText = procedureName;
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddRange(parameters);

            await _db.Database.OpenConnectionAsync();
            await command.ExecuteNonQueryAsync();
        }

        public async Task<T?> ExecuteReaderSingleAsync<T>(string procedureName, Func<DbDataReader, T> map, params SqlParameter[] parameters)
        {
            var results = await ExecuteReaderAsync(procedureName, map, parameters);
            return results.FirstOrDefault();
        }

        public async Task<IEnumerable<T>> ExecuteReaderAsync<T>(string procedureName, Func<DbDataReader, T> map, params SqlParameter[] parameters)
        {
            var resultList = new List<T>();

            using var command = _db.Database.GetDbConnection().CreateCommand();
            command.CommandText = procedureName;
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddRange(parameters);

            await _db.Database.OpenConnectionAsync();

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                resultList.Add(map(reader));
            }

            return resultList;
        }

    }
}

