// This program is the rehabilitated code from the assignment.
// Austen Hernandez
// 7.14.26

public class Program
{
    public static void Main()
    {
        Player player = new Player("Dude", 500, 10000);
        player.CharacterInfo();
        player.Damage(150);
        player.AddXp(500);
        player.CharacterInfo();
    }
}
class Player
{

    private string Name {get; set;}
    private int Health {get; set;}
    private int Experience {get; set;}
    public Player(string name, int health, int experience)
    {
        Name = name;
        Health = health;
        Experience = experience;
    }

    public void Damage(int amount)
    {
        Health -= amount;
        Console.WriteLine($"{Name} took damage");
    }

    public void AddXp(int experienceAmount)
    {
        Experience += experienceAmount;
    }

    public void CharacterInfo()
    {
        Console.WriteLine($"Name: {Name}, Health: {Health}, Xp: {Experience}.");
    }
}