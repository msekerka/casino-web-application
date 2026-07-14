using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Casino.Domain.Entities;
using Casino.Infrastructure.Identity;

namespace Casino.Infrastructure.Database.Configuration
{
    internal class GameHistoryConfigurationBase : IEntityTypeConfiguration<GameHistory>
    {
        public void Configure(EntityTypeBuilder<GameHistory> builder)
        {
            builder.HasOne<User>(e => e.User as User);
        }
    }
}
