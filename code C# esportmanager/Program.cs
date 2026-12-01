string nomDuJoueur;

Console.WriteLine("Bienvenue dans notre jeu Esport Manager !");
Console.WriteLine("Le jeu ou vous aller créer et diriger votre propre structure Esport pour bâtir un véritable empire");
Console.WriteLine();
Console.WriteLine("Comment vous appelez vous ?");

nomDuJoueur = Console.ReadLine();

if (string.IsNullOrWhiteSpace(nomDuJoueur))
{
    nomDuJoueur = "Joueur 1";
}
Console.WriteLine ($"Bienvenue dans la folle aventure d'Esport Manager {nomDuJoueur} !!");
Console.WriteLine($"");
Console.WriteLine($"Que voulez vous faire ? ");
Console.WriteLine($"=========================");
Console.WriteLine("1. Crée une équipe");
Console.WriteLine($"2. Crée un joueur");
Console.WriteLine($"3. Crée un manager");
Console.WriteLine($"=========================");

bool reponse = false;
string Equippe = "";
string joueur = "";
string manager = "";
bool reponse2 = false;

while (reponse == false)
{
    string rep = Console.ReadLine();
    
    if (rep == "1")
    {
        reponse = true;
        Console.WriteLine("Comment voulez vous appeler votre équipe ?");
        while (reponse2 == false)
        {
            Equippe = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(Equippe))
            {
                reponse2 = false;
            }
            else
            {
                reponse2 = true;
            }
        }
        
    }
    else if (rep == "2")
    {
        reponse = true;
        Console.WriteLine("Comment voulez vous appeler vos joueurs ?");
        while (reponse2 == false)
        {
            joueur = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(joueur))
            {
                reponse2 = false;
            }
            else
            {
                reponse2 = true;
            }
        }
    }
    else
    {
        reponse = true;
        Console.WriteLine("Comment voulez vous appeler votre manager équipe ?");
        while (reponse2 == false)
        {
            manager = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(manager))
            {
                reponse2 = false;
            }
            else
            {
                reponse2 = true;
            }
        }
    }
}


// test wola

