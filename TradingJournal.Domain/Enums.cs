using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradingJournal.Domain
{
    public enum TradeType { Buy, Sell }
    public enum TradeStatus { Open, Closed }
    public enum TradeResult { Win, Loss, Breakeven }
    public enum Mood { Calm, Fear, Greed, Angry }
}
