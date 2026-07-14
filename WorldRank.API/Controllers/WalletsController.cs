using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using WorldRank.Application.DTOs;
using WorldRank.Application.Interfaces;
using WorldRank.Domain.Enums;

namespace WorldRank.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WalletsController : ControllerBase
    {
        private readonly IWalletService _walletService;

        public WalletsController(IWalletService walletService)
        {
            _walletService = walletService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateWalletRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _walletService.AddAsync(request, cancellationToken);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("player/{playerId:int}")]
        public async Task<IActionResult> GetByPlayerId(int playerId, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _walletService.GetAllWalletsByPlayerIdAsync(playerId, cancellationToken);
                return Ok(result);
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

        [HttpPost("{playerId:int}/{currency}/deposit")]
        public async Task<IActionResult> Deposit(int playerId, Currency currency, [FromBody] decimal amount, CancellationToken cancellationToken)
        {
            try
            {
                await _walletService.DepositAsync(playerId, currency, amount, cancellationToken);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("{playerId:int}/{currency}/withdraw")]
        public async Task<IActionResult> Withdraw(int playerId, Currency currency, [FromBody] decimal amount, CancellationToken cancellationToken)
        {
            try
            {
                await _walletService.WithdrawAsync(playerId, currency, amount, cancellationToken);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("{playerId:int}/{currency}/block")]
        public async Task<IActionResult> Block(int playerId, Currency currency, CancellationToken cancellationToken)
        {
            try
            {
                await _walletService.BlockAsync(playerId, currency, cancellationToken);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("{playerId:int}/{currency}/unblock")]
        public async Task<IActionResult> Unblock(int playerId, Currency currency, CancellationToken cancellationToken)
        {
            try
            {
                await _walletService.UnblockAsync(playerId, currency, cancellationToken);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
