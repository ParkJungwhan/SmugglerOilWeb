using System.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc;

namespace SmugglerOilWeb.Controllers
{
    [ApiController]
    [Route("api/db")]
    public sealed class DbHealthController : ControllerBase
    {
        private readonly IDbConnection _connection;

        public DbHealthController(IDbConnection connection)
        {
            _connection = connection;
        }

        [HttpGet("health")]
        public async Task<IActionResult> Health(CancellationToken cancellationToken)
        {
            try
            {
                if (_connection.State != ConnectionState.Open)
                {
                    _connection.Open();
                }

                var result = await _connection.QuerySingleAsync<int>(new CommandDefinition("select 1;", cancellationToken: cancellationToken));
                return Ok(new { ok = result == 1, value = result });
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
            finally
            {
                if (_connection.State != ConnectionState.Closed)
                {
                    _connection.Close();
                }
            }
        }
    }
}
