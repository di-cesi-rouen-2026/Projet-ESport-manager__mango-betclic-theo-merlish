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

var insertAgents = connection.CreateCommand();
insertAgents.CommandText = @"
    INSERT OR IGNORE INTO Agent (id_agent, nom_agent, class) VALUES
    (1, 'Brimstone', 'Contrôleur'),
    (2, 'Viper', 'Contrôleur'),
    (3, 'Omen', 'Contrôleur'),
    (4, 'Killjoy', 'Sentinelle'),
    (5, 'Cypher', 'Sentinelle'),
    (6, 'Sova', 'Initiateur'),
    (7, 'Sage', 'Sentinelle'),
    (8, 'Phoenix', 'Duelliste'),
    (9, 'Jett', 'Duelliste'),
    (10, 'Reyna', 'Duelliste'),
    (11, 'Raze', 'Duelliste'),
    (12, 'Breach', 'Initiateur'),
    (13, 'Skye', 'Initiateur'),
    (14, 'Yoru', 'Duelliste'),
    (15, 'Astra', 'Contrôleur'),
    (16, 'KAY/O', 'Initiateur'),
    (17, 'Chamber', 'Sentinelle'),
    (18, 'Neon', 'Duelliste'),
    (19, 'Fade', 'Initiateur'),
    (20, 'Harbor', 'Contrôleur'),
    (21, 'Gekko', 'Initiateur'),
    (22, 'Deadlock', 'Sentinelle'),
    (23, 'Iso', 'Duelliste'),
    (24, 'Clove', 'Contrôleur'),
    (25, 'Vyse', 'Sentinelle'),
    (26, 'Tejo', 'Initiateur'),
    (27, 'Waylay', 'Duelliste'),
    (28, 'Hush', 'Duelliste');
";
insertAgents.ExecuteNonQuery();

var insertClubs = connection.CreateCommand();
insertClubs.CommandText = @"
    INSERT OR IGNORE INTO Club (id_club, nom, pays_origine, annee_creation, budget_actuel, level) VALUES
    (1, 'Fnatic', 'Royaume-Uni', 2004, 250000, 1),
    (2, 'Team Vitality', 'France', 2013, 250000, 1),
    (3, 'Team Heretics', 'Espagne', 2016, 250000, 1),
    (4, 'Karmine Corp', 'France', 2020, 250000, 1),
    (5, 'Team Liquid', 'Pays-Bas', 2000, 250000, 1),
    (6, 'FUT Esports', 'Turquie', 2016, 250000, 1),
    (7, 'NAVI', 'Ukraine', 2009, 250000, 1),
    (8, 'BBL Esports', 'Turquie', 2020, 250000, 1),
    (9, 'Gentle Mates', 'France', 2023, 250000, 1),
    (10, 'GIANTX', 'Espagne', 2008, 250000, 1),
    (11, 'KOI', 'Espagne', 2021, 250000, 1),
    (12, 'Apeks', 'Norvège', 2017, 250000, 1);
";
insertClubs.ExecuteNonQuery();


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

