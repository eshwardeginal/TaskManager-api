using Dapper;
using Infrastructures.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TaskManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DBHealthController : ControllerBase
    {
        private readonly DapperContext _dapperContext;

        public DBHealthController(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        // Quick smoke test — add to a test endpoint temporarily
        [HttpGet("health/db")]
        [AllowAnonymous]
        public async Task<IActionResult> DbHealth()
        {
            using var conn = _dapperContext.CreateConnection();
            conn.Open();
            var result = await conn.QueryFirstAsync<string>(
                "SELECT DB_NAME()");
            return Ok(new { database = result, status = "connected" });
        }
    }
}
