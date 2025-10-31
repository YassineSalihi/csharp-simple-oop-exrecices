using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Livre
    {
        // props
        public String titre { get; set; }
        public String auteur { get; set; }
        public double prix { get; set; }

        public Livre()
        {
            Console.Write("Entrez le titre du livre : ");
            titre = Console.ReadLine();

            Console.Write("Entrez le nom de l'auteur : ");
            auteur = Console.ReadLine();

            Console.Write("Entrez le prix du livre : ");
            prix = double.Parse(Console.ReadLine());

        }

        public void afficher()
        {
            Console.WriteLine("\n--- Informations du livre ---");
            Console.WriteLine($"Titre : {titre}");
            Console.WriteLine($"Auteur : {auteur}");
            Console.WriteLine($"Prix : {prix} MAD");
        }
    }
}
