using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Casino.Domain.Entities;
using Casino.Infrastructure.Database.Configuration;


namespace Casino.Web.Models.Database.Configuration.MySQL
{
    internal class TokenConfiguration : TokenConfigurationBase
    {
        public void Configure(EntityTypeBuilder<Token> builder)
        {
            base.Configure(builder);

            builder.Property(nameof(Token.Date))
                .HasDefaultValueSql("NOW(6)");
        }
    }
}
