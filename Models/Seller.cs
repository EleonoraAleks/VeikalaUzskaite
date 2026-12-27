namespace VeikalaUzskaite.Models;

public class Seller : User
{
    public Seller(string name) : base(name) {}
    
    public override string RoleName => "Pārdevējs";
    public override bool CanEdit => false;
}


