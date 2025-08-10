namespace BedbankApi;

public class Booking
{
    public int Id { get; set; }
    public int RoomTypeId { get; set; }
    public DateOnly CheckIn { get; set; }   // giriş (dahil)
    public DateOnly CheckOut { get; set; }  // çıkış (hariç)
    public int Quantity { get; set; }       // kaç oda
    public string CustomerName { get; set; } = string.Empty;

    public RoomType? RoomType { get; set; }
}
