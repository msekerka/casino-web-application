using Microsoft.EntityFrameworkCore;
using Casino.Domain.Entities;
using Casino.Infrastructure.Database.Seeding;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Casino.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Casino.Infrastructure.Database.Configuration;
using Casino.Web.Models.Database.Configuration.MySQL;

namespace Casino.Infrastructure.Database
{
    public class CasinoDbContext : IdentityDbContext<User, Role, int>
    {
        public DbSet<Game> Games { get; set; }
        public DbSet<GameHistory> GameHistories { get; set; }
        public DbSet<Token> Tokens { get; set; }
        public DbSet<Bet> Bets { get; set; }

        public CasinoDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            BetInit BetInit = new BetInit();
            modelBuilder.Entity<Bet>().HasData(BetInit.GetBets());
            GameHistoryInit GameHistoryInit = new GameHistoryInit();
            modelBuilder.Entity<GameHistory>().HasData(GameHistoryInit.GetGameHistories());
            GameInit GameInit = new GameInit();
            modelBuilder.Entity<Game>().HasData(GameInit.GetGames());
            TokenInit TokenInit = new TokenInit();
            modelBuilder.Entity<Token>().HasData(TokenInit.GetTokens());

            modelBuilder.ApplyConfiguration<Bet>(new BetConfigurationBase());
            modelBuilder.ApplyConfiguration<Token>(new TokenConfiguration());
            modelBuilder.ApplyConfiguration<GameHistory>(new GameHistoryConfiguration());

            RolesInit rolesInit = new RolesInit();
            modelBuilder.Entity<Role>().HasData(rolesInit.GetRolesAMC());

            UserInit userInit = new UserInit();
            User admin = userInit.GetAdmin();
            User manager = userInit.GetManager();
            User player = userInit.Player();

            modelBuilder.Entity<User>().HasData(admin, manager, player);

            UserRolesInit userRolesInit = new UserRolesInit();
            List<IdentityUserRole<int>> adminUserRoles = userRolesInit.GetRolesForAdmin();
            List<IdentityUserRole<int>> managerUserRoles = userRolesInit.GetRolesForManager();
            List<IdentityUserRole<int>> playerUserRoles = userRolesInit.GetRolesForPlayer();
            modelBuilder.Entity<IdentityUserRole<int>>().HasData(adminUserRoles);
            modelBuilder.Entity<IdentityUserRole<int>>().HasData(managerUserRoles);
            modelBuilder.Entity<IdentityUserRole<int>>().HasData(playerUserRoles);
        }
    }
}