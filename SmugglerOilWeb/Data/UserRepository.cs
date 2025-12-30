using System.Data;
using Dapper;
using SmugglerOilWeb.Models;

namespace SmugglerOilWeb.Data
{
    public sealed class UserRepository : IUserRepository
    {
        private readonly IDbConnection _connection;

        public UserRepository(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<UserAccount?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            const string sql = @"
select id, email, password_hash as PasswordHash, first_name as FirstName, last_name as LastName, created_at as CreatedAt
from users
where email = @Email
limit 1;";

            await EnsureOpenAsync(cancellationToken);
            try
            {
                return await _connection.QuerySingleOrDefaultAsync<UserAccount>(new CommandDefinition(sql, new { Email = email }, cancellationToken: cancellationToken));
            }
            finally
            {
                CloseIfOpen();
            }
        }

        public async Task<UserAccount> CreateAsync(UserAccount user, CancellationToken cancellationToken = default)
        {
            const string sql = @"
insert into users (email, password_hash, first_name, last_name)
values (@Email, @PasswordHash, @FirstName, @LastName)
returning id, email, password_hash as PasswordHash, first_name as FirstName, last_name as LastName, created_at as CreatedAt;";

            await EnsureOpenAsync(cancellationToken);
            try
            {
                return await _connection.QuerySingleAsync<UserAccount>(new CommandDefinition(sql, user, cancellationToken: cancellationToken));
            }
            finally
            {
                CloseIfOpen();
            }
        }

        private Task EnsureOpenAsync(CancellationToken cancellationToken)
        {
            if (_connection.State == ConnectionState.Open)
            {
                return Task.CompletedTask;
            }

            if (_connection is System.Data.Common.DbConnection dbConnection)
            {
                return dbConnection.OpenAsync(cancellationToken);
            }

            _connection.Open();
            return Task.CompletedTask;
        }

        private void CloseIfOpen()
        {
            if (_connection.State != ConnectionState.Closed)
            {
                _connection.Close();
            }
        }
    }
}