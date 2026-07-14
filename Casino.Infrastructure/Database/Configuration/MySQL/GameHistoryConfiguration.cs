using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Casino.Domain.Entities;
using Casino.Infrastructure.Database.Configuration;


namespace Casino.Web.Models.Database.Configuration.MySQL
{
    internal class GameHistoryConfiguration : GameHistoryConfigurationBase
    {
        public void Configure(EntityTypeBuilder<GameHistory> builder)
        {
            base.Configure(builder);

            builder.Property(nameof(GameHistory.PlayedAt))
                .HasDefaultValueSql("NOW(6)");
        }
    }
}
