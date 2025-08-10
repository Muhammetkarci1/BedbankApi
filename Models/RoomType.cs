namespace BedbankApi;

public class RoomType
{
    public int Id { get; set; }
    public int HotelId { get; set; }              // hangi otele ait?
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public decimal BasePrice { get; set; }        // gecelik taban fiyat

    public Hotel? Hotel { get; set; }             // ilişki (opsiyonel)
}
