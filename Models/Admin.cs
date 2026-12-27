namespace VeikalaUzskaite.Models;

public class Admin : User
{
    public Admin(string name) : base(name) {}
    
    public override string RoleName => "Administrators";
    public override bool CanEdit => true;
}