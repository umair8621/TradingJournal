using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradingJournal.Domain.Entites;

namespace TradingJournal.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Trade>(entity =>
            {
                entity.Property(e => e.EntryPrice)
                      .HasPrecision(18, 6);

                entity.Property(e => e.ExitPrice)
                      .HasPrecision(18, 6);

                entity.Property(e => e.StopLoss)
                      .HasPrecision(18, 6);

                entity.Property(e => e.TakeProfit)
                      .HasPrecision(18, 6);

                entity.Property(e => e.ProfitLoss)
                      .HasPrecision(18, 2);
            });
        }
        public DbSet<Trade> Trades => Set<Trade>();
        public DbSet<PreTradeChecklist> PreTradeChecklists => Set<PreTradeChecklist>();
    }
}
