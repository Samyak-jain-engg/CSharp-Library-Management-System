class Member :Person
{
    public string Contact {get;set;}

    public Member(int id,string name,string contact):base(id,name)
    {
        Contact = contact;
    }

    public override void DisplayDetails()
    {
        Console.WriteLine($"Member ID: {Id}");
        Console.WriteLine($"Member Name: {Name}");
        Console.WriteLine($"Contact: {Contact}");

    }
}