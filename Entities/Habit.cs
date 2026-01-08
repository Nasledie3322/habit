public class Habit : BaseEntity
{
    public string? Name {get;set;}
    public string? Frequency {get;set;}
    public bool IsActive{get;set;}=true;
}