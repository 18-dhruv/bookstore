using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.RepositoryLayer.Entities
{
    public class BookEntity
    {
        [Key]
        public int BookId { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Author { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }                 // original price (struck through in UI)

        [Column(TypeName = "decimal(10,2)")]
        public decimal DiscountPrice { get; set; }         // selling price

        public int Quantity { get; set; }                  // stock; 0 => "Out of stock"

        public string? BookImage { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Rating (4.5 ★ (20)) is computed from Feedbacks, not stored here.
        public ICollection<FeedbackEntity> Feedbacks { get; set; } = new List<FeedbackEntity>();
    }
}
