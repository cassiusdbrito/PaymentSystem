using System.ComponentModel.DataAnnotations.Schema;

namespace PaymentSystem.Data.Entites
{
    [Table("payment_request")]
    public class PaymentRequest
    {
        [Column("id")]
        public Guid Id { get; set; }

        [Column("payment_id")]
        public Guid PaymentId { get; set; }

        [Column("request_date")]
        public DateTime RequestDate { get; set; }

        public Payment? Payment { get; set; }
    }
}
