using System.ComponentModel.DataAnnotations.Schema;

namespace PaymentSystem.Data.Entites
{
    [Table("payment_validation")]
    public class PaymentValidation
    {
        [Column("id")]
        public Guid Id { get; set; }

        [Column("payment_id")]
        public Guid PaymentId { get; set; }

        [Column("status")]
        public string Status { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Column("start_date")]
        public DateTime? StartDate { get; set; }

        [Column("end_date")]
        public DateTime? EndDate { get; set; }

        public Payment? Payment { get; set; }
    }
}
