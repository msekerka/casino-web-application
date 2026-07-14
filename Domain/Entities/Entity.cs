using Casino.Domain.Entities.Interfaces;

namespace Casino.Domain.Entities
{
    public class Entity<TKey> : IEntity<TKey>
    {
        public TKey Id { get; set; }
    }
}
