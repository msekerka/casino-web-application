using Casino.Domain.Entities.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Casino.Domain.Entities
{
    [Table(nameof(Bet))]
    public class Bet : Entity<int>
    {
        [ForeignKey(nameof(User))]
        public int UserId { get; set; }

        [ForeignKey(nameof(Game))]
        public int GameId { get; set; }

        public IUser<int>? User { get; set; }

        public Game Game { get; set; }

        public int Amount { get; set; }

        public int PotentialWin { get; set; }

        [Required]
        public string Status { get; set; }
    }
}
