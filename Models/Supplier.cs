namespace VeikalaUzskaite.Models;

public class Supplier : IValidatable
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public string? Validate()
    {
        if (string.IsNullOrWhiteSpace(Name) || Name.Length > 50)
            return "Nosaukums ir obligāts un nedrīkst par 50 rakstzīmēm.";

        if (!string.IsNullOrEmpty(Email) && (!Email.Contains('@') || Email.Length > 50))
            return "E-pasta adrese ir nepareiza.";
        
        return null;
    }
    
    public override string ToString() => Name;
}