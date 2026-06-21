using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace NurseryPOS.Models;

[Table("sales")]
public class Sale : BaseModel
{
    [PrimaryKey("id", true)]
    public Guid Id { get; set; }

    [Column("customer_id")]
    public Guid? CustomerId { get; set; }

    [Column("staff_id")]
    public Guid? StaffId { get; set; }

    [Column("subtotal")]
    public decimal Subtotal { get; set; }

    [Column("tax")]
    public decimal Tax { get; set; }

    [Column("total")]
    public decimal Total { get; set; }

    [Column("payment_method")]
    public string PaymentMethod { get; set; } = "cash";

    [Column("amount_tendered")]
    public decimal? AmountTendered { get; set; }

    [Column("change_given")]
    public decimal? ChangeGiven { get; set; }

    [Column("created_at", ignoreOnInsert: true, ignoreOnUpdate: true)]
    public DateTimeOffset CreatedAt { get; set; }
}
