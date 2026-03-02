wizard wizardA = new wizard("mak lampir", 5);
wizard wizardB = new wizard("nirmala", 10);

Console.WriteLine("permainan dimulai");
Console.WriteLine("statisik awal");
wizardA.showtats();
wizardB.showtats();

string pilihan;

while (true)
{
    Console.WriteLine($"1. {wizardA.Name} menyerang {wizardB.Name}");
    Console.WriteLine($"2. {wizardB.Name} menyerang {wizardA.Name}");
    Console.WriteLine($"3. {wizardA.Name} melakukan heal");
    Console.WriteLine($"4. {wizardB.Name} melakukan heal");

    Console.WriteLine("\npilihanmu 1/2/3/4");
    pilihan = Console.ReadLine();

    if (pilihan == "1") wizardA.attack(wizardB);
    else if (pilihan == "2") wizardB.attack(wizardA);
    else if (pilihan == "3") wizardA.Heal();
    else if (pilihan == "4") wizardB.Heal();
    else Console.WriteLine("pilihan tidak valid");

    if (wizardA.Energy <= 0 ||  wizardB.Energy <= 0)
    {
        Console.WriteLine("permainan berakhir ");
        if (wizardA.Energy > wizardB.Energy)
        {
            Console.WriteLine($"{wizardB.Name} berhasil dikalahakan");
            Console.WriteLine($"{wizardA.Energy}keluar pemenangnya {wizardB.Energy}");
        }
        else
        {
            Console.WriteLine($"{wizardA.Name} berhasil dikalahakan");
            Console.WriteLine($"{wizardB.Name} keluar sebagai pemenang");
        }
    }
}

//wizardA.attack(wizardB);
//wizardB.attack(wizardA);
//wizardA.attack(wizardB);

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
        Console.WriteLine($"{Name} menyerang {enemyjob.Name}");
        Console.WriteLine($"sisa energi {enemyjob.Name} : {enemyjob.Energy}");
    }
    public void Heal()
    {
        if (Energy >= 100)
        {
            Console.WriteLine("gagal melakukan heal energi mencapai");
        }
        else {
            if (Energy > 95)
            {
                Energy = 100;
            }
            else
            {
                Energy += 5;
            }
            Console.WriteLine($"{Name}berhasil melakukan heal energi meningkat menajadi{Energy}");
        }
}