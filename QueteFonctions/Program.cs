namespace QueteFonctions;

class Program
{
    static void Main(string[] args)
    {
        
        // Exo3
        
        Console.Write("Entrez votre nom:");
        string nom = Console.ReadLine();
        Console.Write("Entrez votre prenom:");
        string prenom = Console.ReadLine();
        
        string blason = AfficherBlason(prenom, nom);
        Console.WriteLine($"Votre blason: {blason}");
        
        // Exo2
        Console.Write("Veuillez saisir votre pseudo:");
        string pseudo = Console.ReadLine();
        Console.Write("Veuillez saisir votre classe:");
        string classe = Console.ReadLine();
        Console.Write("Veuillez saisir votre serveur:");
        string serveur = Console.ReadLine();
        
        string tagJoueur = TagJoueur(pseudo, classe, serveur);
        
        Console.WriteLine($"Bienvenue {tagJoueur}");
        
        // Exo1
        
        Console.Write("Entrer le niveaux:");
        int niveau = Convert.ToInt32(Console.ReadLine());
        
        AfficherFiche(pseudo, classe, serveur, niveau);
        
        
    }

    static void AfficherFiche(string pseudo, string classe, string serveur, int niveau)
    {
        /*
         * ==============================
            Aldric.guerrier@eu-ouest
            Niveau : 3
            XP pour le niveau suivant : 490
           ==============================
         */
        Console.Write("==============================\n"+
                      $" {TagJoueur(pseudo, classe, serveur)}\n"+
                      $" Niveau: {niveau}\n"+
                      $" XP: pour le niveau suivant : {ExperienceRequise(niveau+3)}\n"+
                      "==============================");
    }

    static int ExperienceRequise(int niveau)
    {
        // XP = 20n² + 30n + 50
        int XP = (int)(20 * Math.Pow(niveau, 2) + 30 * niveau + 50);
        return XP;
    }
    
    static string TagJoueur(string pseudo, string classe, string serveur)
    {
        return $"{pseudo}.{classe}@{serveur}";
    }
    static string AfficherBlason(string prenom, string nom)
    {
        return $"[{prenom[0]}.{nom[0]}]";
    }
}