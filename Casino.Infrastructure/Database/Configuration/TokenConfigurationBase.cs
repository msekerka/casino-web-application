using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Casino.Domain.Entities;
using Casino.Infrastructure.Identity;

namespace Casino.Infrastructure.Database.Configuration
{
    internal class TokenConfigurationBase : IEntityTypeConfiguration<Token>
    {
        public void Configure(EntityTypeBuilder<Token> builder)
        {
            builder.HasOne<User>(e => e.User as User);
        }
    }
}
