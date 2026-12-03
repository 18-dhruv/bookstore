using System.ComponentModel.DataAnnotations;

namespace BookStore.RepositoryLayer.Entities
{
    public class UserEntity
    {
        [Key]
        public int UserId { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;   // store the hash, never plain text

        [Required, MaxLength(15)]
        public string MobileNumber { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<AddressEntity> Addresses { get; set; } = new List<AddressEntity>();
        public ICollection<CartEntity> CartItems { get; set; } = new List<CartEntity>();
        public ICollection<WishlistEntity> WishlistItems { get; set; } = new List<WishlistEntity>();
        public ICollection<OrderEntity> Orders { get; set; } = new List<OrderEntity>();
        public ICollection<FeedbackEntity> Feedbacks { get; set; } = new List<FeedbackEntity>();
    }
}
