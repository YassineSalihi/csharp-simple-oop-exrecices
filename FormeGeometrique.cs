using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class FormeGeometrique
    {
        // Surface of a circle: π × r²
        public double CalculerSurface(double rayon)
        {
            return Math.PI * rayon * rayon;
        }

        // Surface of a square: côté × côté
        public double CalculerSurface(int cote)
        {
            return cote * cote;
        }

        // Surface of a rectangle: longueur × largeur
        public double CalculerSurface(double longueur, double largeur)
        {
            return longueur * largeur;
        }

        // Surface of a triangle: (base × hauteur) / 2
        public double CalculerSurface(double baseT, double hauteur, bool isTriangle)
        {
            return 0.5 * baseT * hauteur;
        }

    }
}
