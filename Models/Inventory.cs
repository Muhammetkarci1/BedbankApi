namespace BedbankApi;

public class Inventory
{
    public int Id { get; set; }
    public int RoomTypeId { get; set; }
    public DateOnly Date { get; set; }            // yyyy-MM-dd
    public int Quantity { get; set; }             // o gün kaç oda var?

    public RoomType? RoomType { get; set; }
}
