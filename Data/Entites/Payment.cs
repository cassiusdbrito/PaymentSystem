using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PaymentSystem.Data.Entites
{
    [Table("payment")]
    public class Payment
    {
        [Column("id")]
        public Guid Id { get; set; }

        [Column("amount")]
        public double Amount { get; set; }

        [Column("status")]
        public string Status { get; set; }

        [Column("paying_agent")]
        public string PayingAgent { get; set; }

        [Column("payee")]
        public string Payee { get; set; }
    }
}
