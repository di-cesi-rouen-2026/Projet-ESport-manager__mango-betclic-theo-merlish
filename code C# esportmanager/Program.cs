using Microsoft.Data.Sqlite;

string connectionString = "Data Source = esport.db";
using var connection = new SqliteConnection(connectionString);
connection.Open();

var createTables = connection.CreateCommand();
createTables.CommandText = @"
    CREATE TABLE IF NOT EXISTS Club(
   id_club INTEGER,
   nom TEXT NOT NULL,
   pays_origine TEXT NOT NULL,
   annee_creation NUMERIC NOT NULL,
   budget_actuel NUMERIC NOT NULL,
   level INTEGER NOT NULL,
   PRIMARY KEY(id_club),
   UNIQUE(nom)
);

CREATE TABLE IF NOT EXISTS Coach(
   id_coach INTEGER,
   pseudo TEXT NOT NULL,
   salaire_mensuel NUMERIC NOT NULL,
   stat_change_aim INTEGER NOT NULL,
   stat_change_gamesens INTEGER NOT NULL,
   stat_change_com INTEGER NOT NULL,
   stat_change_reflex INTEGER NOT NULL,
   PRIMARY KEY(id_coach)
);

CREATE TABLE IF NOT EXISTS Agent(
   id_agent INTEGER,
   nom_agent TEXT NOT NULL,
   class TEXT NOT NULL,
   PRIMARY KEY(id_agent)
);

CREATE TABLE IF NOT EXISTS Equipe(
   id_equipe INTEGER,
   nom_equipe TEXT NOT NULL,
   region TEXT NOT NULL,
   division TEXT NOT NULL,
   id_coach INTEGER,
   id_club INTEGER NOT NULL,
   PRIMARY KEY(id_equipe),
   UNIQUE(id_coach),
   UNIQUE(nom_equipe),
   FOREIGN KEY(id_coach) REFERENCES Coach(id_coach),
   FOREIGN KEY(id_club) REFERENCES Club(id_club)
);

CREATE TABLE IF NOT EXISTS Joueur(
   id_joueur INTEGER,
   pseudo TEXT NOT NULL,
   nom TEXT NOT NULL,
   prenom TEXT NOT NULL,
   role_principal TEXT NOT NULL,
   salaire_mensuel NUMERIC NOT NULL,
   stat_aim INTEGER NOT NULL,
   stat_gamesens INTEGER NOT NULL,
   stat_com INTEGER NOT NULL,
   stat_reflex INTEGER NOT NULL,
   id_agent INTEGER,
   id_equipe INTEGER,
   PRIMARY KEY(id_joueur),
   FOREIGN KEY(id_agent) REFERENCES Agent(id_agent),
   FOREIGN KEY(id_equipe) REFERENCES Equipe(id_equipe)
);

CREATE TABLE IF NOT EXISTS Match_(
   id_match INTEGER,
   date_match NUMERIC NOT NULL,
   tournoi TEXT NOT NULL,
   score_equipe_A INTEGER NOT NULL,
   score_equipe_B INTEGER NOT NULL,
   id_equipe_Equipe_contre INTEGER NOT NULL,
   id_equipe_Equipe_A INTEGER NOT NULL,
   PRIMARY KEY(id_match),
   FOREIGN KEY(id_equipe_Equipe_contre) REFERENCES Equipe(id_equipe),
   FOREIGN KEY(id_equipe_Equipe_A) REFERENCES Equipe(id_equipe)
);

CREATE TABLE IF NOT EXISTS Maitrise(
   id_joueur INTEGER,
   id_agent INTEGER,
   bonus_aim INTEGER NOT NULL,
   bonus_gamesens INTEGER NOT NULL,
   bonus_com INTEGER NOT NULL,
   bonus_reflex INTEGER NOT NULL,
   PRIMARY KEY(id_joueur, id_agent),
   FOREIGN KEY(id_joueur) REFERENCES Joueur(id_joueur),
   FOREIGN KEY(id_agent) REFERENCES Agent(id_agent)
);";
createTables.ExecuteNonQuery();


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

