using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradingJournal.Infrastructure;

namespace TradingJournal.Application.Services
{
    public class TradeService
    {
        private readonly AppDbContext context;

        public TradeService(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<bool> CanOpenTradeAsync() { 
            var todayTrades = await context.Trades
                .CountAsync(t => t.OpenedAt.Date == DateTime.UtcNow.Date);

            return todayTrades < 3; 
        }
    }
}
