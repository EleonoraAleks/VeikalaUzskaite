namespace VeikalaUzskaite.Models;

public class Category : IValidatable
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public string? Validate()
    {
        if (string.IsNullOrWhiteSpace(Name) || Name.Length > 30)
            return "Nosaukums ir obligāts un nedrīkst būt garāks par 30 rakstzīmēm.";

        if (Description != null && Description.Length > 100)
            return "Apraksts nedrīkst būt garāks par 100 rakstzīmēm.";

        return null;
    }
    
    public override string ToString() => Name;
}