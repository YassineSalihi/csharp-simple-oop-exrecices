// Create a new book object
using ConsoleApp3;

//Livre monLivre = new Livre();

//// Display its information
//monLivre.afficher();

// ------ EX 2 ------
// eleve 1 : default
//Eleve e1 = new Eleve();

//// Élève 2: avec saisie utilisateur
//Console.Write("Nom : ");
//string nom = Console.ReadLine();
//Console.Write("Prénom : ");
//string prenom = Console.ReadLine();
//float[] notes = new float[3];
//for (int i = 0; i < 3; i++)
//{
//    Console.Write($"Note {i + 1} : ");
//    notes[i] = float.Parse(Console.ReadLine());
//}
//Eleve e2 = new Eleve(nom, prenom, notes);

//// Élève 3: copie de e2
//Eleve e3 = new Eleve(e2);
//// Affichage
//e1.afficher();
//e2.afficher();
//e3.afficher();


// ------ EX 3 ------
FormeGeometrique forme = new FormeGeometrique();

Console.WriteLine($"Surface du cercle (r=5) :  + {forme.CalculerSurface(5.0):F2}");
Console.WriteLine("Surface du carré (côté=4) : " + forme.CalculerSurface(4));
Console.WriteLine("Surface du rectangle (6x3) : " + forme.CalculerSurface(6.0, 3.0));
Console.WriteLine("Surface du triangle (base=4, hauteur=5) : " + forme.CalculerSurface(4.0, 5.0, true));
    





