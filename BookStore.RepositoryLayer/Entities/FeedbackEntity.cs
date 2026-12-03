using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.RepositoryLayer.Entities
{
    public class FeedbackEntity
    {
        [Key]
        public int FeedbackId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [MaxLength(1000)]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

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
