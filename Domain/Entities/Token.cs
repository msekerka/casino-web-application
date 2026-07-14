using Casino.Domain.Entities.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Casino.Domain.Validations;

namespace Casino.Domain.Entities
{
    [Table(nameof(Token))]
    public class Token : Entity<int>
    {
        [ForeignKey(nameof(User))]
        public int UserId { get; set; }

        public IUser<int>? User { get; set; }

        [Required]
        [DivisibleByFive]
        public int Amount { get; set; }

        [Required]
        public string Type { get; set; }

        [Required]
        public DateTime Date { get; set; }
    }
}
