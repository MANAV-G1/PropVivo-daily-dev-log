using System.Xml.Linq;
class Mage: Character
{
    public Mage(string name) : base(name) { }
public void CastFireBall()
{
    Console.WriteLine($"{Name} uses Heavy Slash!");
}
    public override void Attack()
    {
        Console.WriteLine($"{Name} swings sword ! ");
    }
}
