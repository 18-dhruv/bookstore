using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.RepositoryLayer.Entities
{
    public class WishlistEntity
    {
        [Key]
        public int WishlistId { get; set; }

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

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
