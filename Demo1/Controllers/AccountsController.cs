using Demo1.Models.Model;
using Demo1.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Demo1.Controllers
{
    //apis
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly IAccountsRepository _repo;

        public AccountsController(IAccountsRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAccounts()
        {
            var accounts = await _repo.GetAllAsyc();
            return Ok(accounts);

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAccountById(Guid id)
        {
            var account = await _repo.GetByIdAsync(id);
            if (account == null)
            {
                return NotFound();
            }
            return Ok(account);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAccount([FromBody] Accounts account)
        {
            var createdAccount = await _repo.CreateAsync(account);
            return CreatedAtAction(nameof(GetAccountById), new { id = createdAccount.Id }, createdAccount);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAccount(Guid id, [FromBody] Accounts account)
        {
            if (id != account.Id)
            {
                return BadRequest();
            }
            var updatedAccount = await _repo.UpdateAsync(account);
            return Ok(updatedAccount);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAccount(Guid id)
        {
            var deletedAccount = await _repo.DeleteAsync(id);
            if (deletedAccount == null)
            {
                return NotFound();
            }
            return Ok(deletedAccount);
        }
    }
}
