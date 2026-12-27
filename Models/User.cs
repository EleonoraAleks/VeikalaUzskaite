namespace VeikalaUzskaite.Models;

public abstract class User
{
    public string Name { get; } 
    
    protected  User(string name)
    {
        Name = name;
    }
    
    public abstract string RoleName { get; }
    public abstract bool CanEdit { get; }
}