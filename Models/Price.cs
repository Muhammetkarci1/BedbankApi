namespace BedbankApi;

public class Price
{
    public int Id { get; set; }
    public int RoomTypeId { get; set; }
    public DateOnly Date { get; set; }            // yyyy-MM-dd
    public decimal Amount { get; set; }           // gecelik fiyat

    public RoomType? RoomType { get; set; }
}
