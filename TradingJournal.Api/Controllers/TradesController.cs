using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TradingJournal.Application.Services;
using TradingJournal.Domain.Entites;

namespace TradingJournal.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TradesController : ControllerBase
    {
        private readonly TradeService service;

        public TradesController(TradeService service)
        {
            this.service = service;
        }

        [HttpPost("start")]
        public async Task<IActionResult> StartTrade(Trade trade)
        {
            if(!await service.CanOpenTradeAsync())
            {
                return BadRequest("Daily trade limit reached.");
            }

            return Ok();
        }
    }
}
