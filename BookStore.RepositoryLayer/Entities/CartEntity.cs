using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.RepositoryLayer.Entities
{
    public class CartEntity
    {
        [Key]
        public int CartId { get; set; }

        public int Quantity { get; set; } = 1;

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
