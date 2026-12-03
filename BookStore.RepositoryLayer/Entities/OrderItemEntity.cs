using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.RepositoryLayer.Entities
{
    public class OrderItemEntity
    {
        [Key]
        public int OrderItemId { get; set; }

        public int Quantity { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }   // price at the time of ordering (snapshot)

        // FK -> Order
        public int OrderId { get; set; }

        [ForeignKey(nameof(OrderId))]
        public OrderEntity? Order { get; set; }

        // FK -> Book
        public int BookId { get; set; }

        [ForeignKey(nameof(BookId))]
        public BookEntity? Book { get; set; }
    }
}
