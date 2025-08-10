using BedbankApi;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// SQL bağlantısı
builder.Services.AddDbContext<BedbankDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => "Bedbank API up");

// --------- HOTELS ----------
app.MapGet("/hotels", async (BedbankDbContext db) => await db.Hotels.ToListAsync());
app.MapPost("/hotels", async (BedbankDbContext db, Hotel h) =>
{
    db.Hotels.Add(h);
    await db.SaveChangesAsync();
    return Results.Created($"/hotels/{h.Id}", h);
});

// --------- ROOMTYPES ----------
app.MapGet("/roomtypes", async (BedbankDbContext db) => await db.RoomTypes.ToListAsync());
app.MapPost("/roomtypes", async (BedbankDbContext db, RoomType rt) =>
{
    db.RoomTypes.Add(rt);
    await db.SaveChangesAsync();
    return Results.Created($"/roomtypes/{rt.Id}", rt);
});

// --------- INVENTORY ----------
app.MapGet("/inventory", async (BedbankDbContext db) => await db.Inventories.ToListAsync());
app.MapPost("/inventory", async (BedbankDbContext db, Inventory inv) =>
{
    db.Inventories.Add(inv);
    await db.SaveChangesAsync();
    return Results.Created($"/inventory/{inv.Id}", inv);
});

// --------- PRICES ----------
app.MapGet("/prices", async (BedbankDbContext db) => await db.Prices.ToListAsync());
app.MapPost("/prices", async (BedbankDbContext db, Price p) =>
{
    db.Prices.Add(p);
    await db.SaveChangesAsync();
    return Results.Created($"/prices/{p.Id}", p);
});

// ---- SEARCH (uygunluk + toplam fiyat) ----
app.MapPost("/search", async (BedbankDbContext db, SearchRequest req) =>
{
    if (req.CheckIn >= req.CheckOut || req.Quantity <= 0)
        return Results.BadRequest("Tarih aralığı veya miktar hatalı.");

    // Tüm günleri dolaş
    var dates = EachDate(req.CheckIn, req.CheckOut).ToList();

    // İlgili verileri bir kerede çek
    var roomType = await db.RoomTypes.FindAsync(req.RoomTypeId);
    if (roomType is null) return Results.NotFound("RoomType bulunamadı.");

    var invs = await db.Inventories
        .Where(i => i.RoomTypeId == req.RoomTypeId && i.Date >= req.CheckIn && i.Date < req.CheckOut)
        .ToListAsync();

    var prices = await db.Prices
        .Where(p => p.RoomTypeId == req.RoomTypeId && p.Date >= req.CheckIn && p.Date < req.CheckOut)
        .ToListAsync();

    // Uygunluk kontrolü
    foreach (var d in dates)
    {
        var inv = invs.FirstOrDefault(x => x.Date == d);
        if (inv is null || inv.Quantity < req.Quantity)
            return Results.Ok(new SearchResponse(false, 0m)); // uygun değil
    }

    // Fiyat hesapla (yoksa BasePrice)
    decimal total = 0m;
    foreach (var d in dates)
    {
        var pr = prices.FirstOrDefault(x => x.Date == d)?.Amount ?? roomType.BasePrice;
        total += pr * req.Quantity;
    }

    return Results.Ok(new SearchResponse(true, total));
});

// ---- BOOKINGS (rezervasyon + stok düş) ----
app.MapGet("/bookings", async (BedbankDbContext db) => await db.Bookings.ToListAsync());

app.MapPost("/bookings", async (BedbankDbContext db, BookingRequest req) =>
{
    if (req.CheckIn >= req.CheckOut || req.Quantity <= 0 || string.IsNullOrWhiteSpace(req.CustomerName))
        return Results.BadRequest("Veriler hatalı.");

    var roomType = await db.RoomTypes.FindAsync(req.RoomTypeId);
    if (roomType is null) return Results.NotFound("RoomType bulunamadı.");

    var dates = EachDate(req.CheckIn, req.CheckOut).ToList();

    var invs = await db.Inventories
        .Where(i => i.RoomTypeId == req.RoomTypeId && i.Date >= req.CheckIn && i.Date < req.CheckOut)
        .ToListAsync();

    var prices = await db.Prices
        .Where(p => p.RoomTypeId == req.RoomTypeId && p.Date >= req.CheckIn && p.Date < req.CheckOut)
        .ToListAsync();

    // Uygun mu?
    foreach (var d in dates)
    {
        var inv = invs.FirstOrDefault(x => x.Date == d);
        if (inv is null || inv.Quantity < req.Quantity)
            return Results.BadRequest($"Stok yetersiz: {d}.");
    }

    // Toplam fiyat
    decimal total = 0m;
    foreach (var d in dates)
    {
        var pr = prices.FirstOrDefault(x => x.Date == d)?.Amount ?? roomType.BasePrice;
        total += pr * req.Quantity;
    }

    // Rezervasyon kaydı
    var booking = new Booking
    {
        RoomTypeId = req.RoomTypeId,
        CheckIn = req.CheckIn,
        CheckOut = req.CheckOut,
        Quantity = req.Quantity,
        CustomerName = req.CustomerName
    };
    db.Bookings.Add(booking);

    // Stok düş
    foreach (var d in dates)
    {
        var inv = invs.First(x => x.Date == d); // var olduğunu biliyoruz
        inv.Quantity -= req.Quantity;
    }

    await db.SaveChangesAsync();

    return Results.Created($"/bookings/{booking.Id}", new { booking.Id, TotalPrice = total });
});

app.Run();

// ---------------- helpers & dtos ----------------
static IEnumerable<DateOnly> EachDate(DateOnly start, DateOnly end)
{
    for (var d = start; d < end; d = d.AddDays(1))
        yield return d;
}

public record SearchRequest(int RoomTypeId, DateOnly CheckIn, DateOnly CheckOut, int Quantity);
public record SearchResponse(bool Available, decimal TotalPrice);
public record BookingRequest(int RoomTypeId, DateOnly CheckIn, DateOnly CheckOut, int Quantity, string CustomerName);
