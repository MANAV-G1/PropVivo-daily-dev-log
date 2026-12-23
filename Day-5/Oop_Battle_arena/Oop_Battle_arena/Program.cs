

//Character hero1 = new Character();
//hero1.Name = "MANAV";

//Character hero2 = new Character();
//hero2.Name = "Lav";

//    Console.WriteLine($"{hero1.Name} - HP:{hero1.Health}");
//    Console.WriteLine($"{hero2.Name} - HP:{hero2.Health}");

//Character hero3 = new Character();
//Console.WriteLine($"{hero3.Name} Joined! HP : {hero3.Health}");


//Character hero = new Character("Manav");
//hero.TakeDamage(20);
////hero.Health = 999;
//Console.WriteLine(hero.Health);

//Warrior w = new("THOR");
//Mage m = new("Merlin");
//w.HeavySlash();
//m.CastFireBall();
//w.Attack(40);

List<Character> squad = new()
{
    new Warrior("Thor"),
    new Mage("Merlin"),
    new Dragon("Smaug")
};

foreach (Character c in squad)
{
    c.Attack();

    if (c is IFlyable flyer)
    {
        flyer.Fly();
    }

    c.TakeDamage(25);

    Console.WriteLine($"HP left: {c.Health}");
}
