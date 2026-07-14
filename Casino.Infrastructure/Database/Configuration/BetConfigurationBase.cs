using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Casino.Domain.Entities;
using Casino.Infrastructure.Identity;

namespace Casino.Infrastructure.Database.Configuration
{
    internal class BetConfigurationBase : IEntityTypeConfiguration<Bet>
    {
        public void Configure(EntityTypeBuilder<Bet> builder)
        {
            builder.HasOne<User>(e => e.User as User);
        }
    }
}
