using System;

namespace VeikalaUzskaite.Models;


public class Product : IValidatable
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public int  SupplierId { get; set; }
    public double PurchasePrice { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }
    public int MinQuantity { get; set; }
    public int Discount { get; set; }
    public DateTime? ExpiryDate { get; set; }
    
    public string CategoryName { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;

    public double FinalPrice => Math.Round(Price * (100 - Discount) / 100, 2);
    public double StockValue => Math.Round(Price * Quantity, 2);
    public bool IsLowStock => Quantity < MinQuantity;
    public bool IsExpired => ExpiryDate.HasValue && ExpiryDate.Value.Date < DateTime.Today;
    public bool IsExpiringSoon => ExpiryDate.HasValue && !IsExpired && (ExpiryDate.Value.Date - DateTime.Today).TotalDays <= 7;

    public string? Validate()
    {
        if (string.IsNullOrWhiteSpace(Name)) return "Nosaukums ir obligāts.";
        if (Name.Length > 50) return "Nosaukums nedrīkst būt garāks par 50 simboliem.";
        if (CategoryId <= 0) return "Jāizvēlas kategorija.";
        if (SupplierId <= 0) return "Jāizvēlas piegādātājs.";
        if (PurchasePrice <= 0) return "Iepirkuma cenai jābūt lielākai par 0.";
        if (Price <= 0) return "Pārdošanas cenai jābūt lielākai par 0.";
        if (Quantity < 0) return "Daudzums nedrīkst būt negatīvs.";
        if (MinQuantity < 0) return "Minimālai atlikums nedrīkst būt negatīvs.";
        if (Discount < 0 || Discount > 100) return "Atlaidei jābūt no 0 līdz 100.";
        return null;
    }
}