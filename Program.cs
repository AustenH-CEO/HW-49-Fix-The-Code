// This program is the rehabilitated code from the assignment.
// Austen Hernandez
// 7.14.26

using System.Linq.Expressions;

public class Program
{
    public static void Main()
    {
        Player player = new Player("Dude", 500, 10000);
        player.CharacterInfo();
        player.Damage(250);
        player.AddXp(500);
        player.CharacterInfo();
    }
}
class Player
{

    private string Name {get; set;}
    private int health;
    private int Health
    {
        get { return health; }
        set
        {
            if (value < 0)
            {
                health = 0;
            }
            else
                health = value;
        }
    }
    private int level = 10;
    private int Level
    {
        get
        {
            if (Experience <= 2500)
            {
                return 1;
            }
            else if (Experience <= 5000)
            {
                return 2;
            }
            else if (Experience <= 7500)
            {
                return 3;
            }
            else if (Experience <= 10000)
            {
                return 4;
            }
            else
            {
                return 5;
            }
        }
    }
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
        Console.WriteLine($"Name: {Name}, Health: {Health}, Xp: {Experience}, Level: {Level}.");
    }
}