using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.RepositoryLayer.Entities
{
    // "Notify Me" button on an out-of-stock book
    public class NotifyMeEntity
    {
        [Key]
        public int NotifyMeId { get; set; }

        public bool IsNotified { get; set; } = false;

        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

        // FK -> User
        public int UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public UserEntity? User { get; set; }

        // FK -> Book
        public int BookId { get; set; }

        [ForeignKey(nameof(BookId))]
        public BookEntity? Book { get; set; }
    }
}
