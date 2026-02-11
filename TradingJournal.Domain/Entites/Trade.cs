using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradingJournal.Domain.Entites
{
    public class Trade
    {
        public int Id { get; set; }

        public string Symbol { get; set; } = string.Empty;
        public TradeType TradeType { get; set; }

        public decimal EntryPrice { get; set; }
        public decimal StopLoss { get; set; }
        public decimal TakeProfit { get; set; }
        public decimal? ExitPrice { get; set; }

        public TradeStatus Status { get; set; }
        public TradeResult? Result { get; set; }

        public decimal? ProfitLoss { get; set; }

        public DateTime OpenedAt { get; set; }
        public DateTime? ClosedAt { get; set; }

        public string Strategy { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }
}
