using Casino.Domain.Validations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Casino.Domain.Entities
{
    [Table(nameof(Game))]
    public class Game : Entity<int>
    {
        [Required]
        public string Name { get; set; }

        public int MinBet { get; set; }

        public int MaxBet { get; set; }

        [DescriptionMinLength20]
        [Required]
        public string Description { get; set; }

        public string? ImageSrc { get; set; }

    }
}
