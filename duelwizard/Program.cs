using System.Xml.Linq;

wizard wizardA = new wizard("mak lampir", 5);
wizard wizardB = new wizard("nirmala", 10);

Console.WriteLine("permainan dimulai");
Console.WriteLine("statisik awal");
wizardA.showtats();
wizardB.showtats();

wizardA.attack(wizardB);
wizardB.attack(wizardA);
wizardA.attack(wizardB);

Console.WriteLine("permainan selesai\n");
Console.WriteLine("statisik akhir");
wizardA.showtats();
wizardB.showtats();

public class wizard
{
    public string Name;
    public int Energy;
    public int Damage;

    public wizard(string name, int damage)
    {
        name = name;
        Energy = 100;
        Damage = damage;
    }


    public void showtats()
    {
        Console.WriteLine($"name: {Name}");
        Console.WriteLine($"energy: {Energy}\n");
    }
    public void attack(wizard enemyjob)
    {
        enemyjob.Energy -= Damage;
    }
}