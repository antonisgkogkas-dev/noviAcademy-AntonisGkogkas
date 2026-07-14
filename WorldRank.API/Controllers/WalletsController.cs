using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using WorldRank.Application.Services;
using WorldRank.Domain.Entities;
using WorldRank.Domain.Enums;

namespace WorldRank.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WalletsController : ControllerBase
    {
        private readonly WalletService _walletService;

        public WalletsController(WalletService walletService)
        {
            _walletService = walletService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Wallet wallet, CancellationToken cancellationToken)
        {
            try
            {
                await _walletService.AddAsync(wallet, cancellationToken);
                return CreatedAtAction(nameof(GetById), new { id = wallet.Id }, wallet);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _walletService.GetWalletByIdAsync(id, cancellationToken);
                if (result == null) return NotFound();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        
        [HttpPost("{id:int}/deposit")]
        public async Task<IActionResult> Deposit(int id, [FromBody] decimal amount, CancellationToken cancellationToken)
        {
            try
            {
                var wallet = await _walletService.GetWalletByIdAsync(id, cancellationToken);
                if (wallet == null) return NotFound();

                await _walletService.DepositAsync(wallet.PlayerId, wallet.Currency, amount, cancellationToken);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
