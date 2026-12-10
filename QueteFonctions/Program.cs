namespace QueteFonctions;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Entrer le niveaux voulu:");
        int niveau = Convert.ToInt32(Console.ReadLine());
        int xp = ExperienceRequise(niveau);
        
        Console.WriteLine($"L'xp requis pour atteindre ce niveau et de " + xp);
    }

    static int ExperienceRequise(int niveau)
    {
        // XP = 20n² + 30n + 50
        int XP = (int)(20 * Math.Pow(niveau, 2) + 30 * niveau + 50);
        return XP;
    }
}