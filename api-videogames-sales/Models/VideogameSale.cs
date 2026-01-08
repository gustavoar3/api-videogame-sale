using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace api_videogames_sales.Models;

public class VideogameSale
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("img")]
    public string Img { get; set; } = null!;
    
    [BsonElement("title")]
    public string Title { get; set; } = null!;

    [BsonElement("console")]
    public string Console { get; set; } = null!;

    [BsonElement("genre")]
    public string Genre { get; set; } = null!;

    [BsonElement("publisher")]
    public string Publisher { get; set; } = null!;

    [BsonElement("developer")]
    public string Developer { get; set; } = null!;

    [BsonElement("critic_score")]
    public double CriticScore { get; set; }

    [BsonElement("total_sales")]
    public double TotalSales { get; set; }

    [BsonElement("na_sales")]
    public double NaSales { get; set; }

    [BsonElement("jp_sales")]
    public double JpSales { get; set; }

    [BsonElement("pal_sales")]
    public double PalSales { get; set; }

    [BsonElement("other_sales")]
    public double OtherSales { get; set; }

    [BsonElement("release_date")]
    public DateTime ReleaseDate { get; set; }
    
    [BsonElement("last_update")]
    public DateTime LastUpdate { get; set; }
}