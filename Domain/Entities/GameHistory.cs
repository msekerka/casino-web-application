using Casino.Domain.Entities.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Casino.Domain.Entities
{
    [Table(nameof(GameHistory))]
    public class GameHistory : Entity<int>
    {
        [ForeignKey(nameof(User))]
        public int UserId { get; set; }

        [ForeignKey(nameof(Game))]
        public int GameId { get; set; }

        public IUser<int>? User { get; set; }

        public Game Game { get; set; }

        public int BetAmount { get; set; }
        public string Result { get; set; }

        public int WinAmount { get; set; }

        public DateTime PlayedAt { get; set; }
    }
}
