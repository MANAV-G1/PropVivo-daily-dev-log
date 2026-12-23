using System;
using System.Collections.Generic;
using System.Text;

class Character
{
    public string Name;

    public Character(string name)
    {
        Name = name;
    }

    //public int Health = 100;

    

    public int Health { get; private set; } = 100;
    public void TakeDamage(int damage)
    {
        if (damage <=0) return;
        Health -= damage;
    }

    public virtual void Attack()
    {
        Console.WriteLine($"{Name} attacks !");
    }

    public void Attack(int power) {

        Console.WriteLine($"{Name} deals {power} damage!");
    }

}


