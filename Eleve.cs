using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Eleve
    {
        public String nom {  get; set; }
        public String prenom { get; set; }
        public float[] notes = new float[3];
        public int nombresEleves = 0;

        public Eleve()
        {
            nom = "Anonyme";
            prenom = "Anonyme"; 
            for ( int i = 0; i < 3; i++)
            {
                notes[i] = 0;
            }
             nombresEleves++;

        }

        public Eleve(string nom, string prenom, float[] notes)
        {
            this.nom = nom;
            this.prenom = prenom;
            this.notes = notes;
            nombresEleves++;
        }

        public Eleve(Eleve original)
        {
            nom = original.nom;
            prenom = original.prenom;
            notes = original.notes;
            nombresEleves++;
        }

        public float moyenne()
        {
            return notes.Average();
        }

        public void afficher()
        {
            Console.WriteLine($"- Nom complet : {nom} {prenom}");
            Console.WriteLine($"\n- Notes : ");
            for ( int i = 0; i < notes.Length ; i++)
            {
                Console.WriteLine($"- Notes {i + 1} : {notes[i]}");
            }
            Console.WriteLine($"- Moyenne : {moyenne():F2}");
            
        }


    }
}
