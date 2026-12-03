using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.RepositoryLayer.Entities
{
    public enum AddressType
    {
        Home = 1,
        Work = 2,
        Other = 3
    }

    public class AddressEntity
    {
        [Key]
        public int AddressId { get; set; }

        [Required, MaxLength(500)]
        public string FullAddress { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string State { get; set; } = string.Empty;

        public AddressType Type { get; set; } = AddressType.Home;

        // FK -> User
        public int UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public UserEntity? User { get; set; }
    }
}
