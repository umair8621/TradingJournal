using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradingJournal.Domain.Entites
{
    public class PreTradeChecklist
    {
        public int Id { get; set; }
        public int TradeId { get; set; }

        public bool TrendClear { get; set; }
        public bool AgainstTrend { get; set; }
        public bool NewsChecked { get; set; }
        public bool SetupConfirmed { get; set; }
        public bool FomoTrade { get; set; }

        public bool SLDefined { get; set; }
        public bool RRValid { get; set; }
        public bool PositionSizeCorrect { get; set; }

        public bool EmotionStable { get; set; }
        public bool RevengeTrade { get; set; }
        public bool OverTrading { get; set; }
    }
}
