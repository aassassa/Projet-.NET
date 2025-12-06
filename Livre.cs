using System;

namespace BibliothequeDigitale
{
    /// <summary>
    /// Classe concrète représentant un livre dans la bibliothèque
    /// </summary>
    public class Livre : Document
    {
        private int _nombrePages;

        public int NombrePages
        {
            get => _nombrePages;
            set => _nombrePages = value <= 0 
                ? throw new ArgumentException("Le nombre de pages doit être supérieur à 0.", nameof(value)) 
                : value;
        }

        public Livre(Guid id, string titre, string auteur, int annee, int nombrePages)
            : base(id, titre, auteur, annee)
        {
            NombrePages = nombrePages;
        }

        public override void AfficherDetails()
        {
            string titreTronque = Titre.Length > 28 ? Titre.Substring(0, 25) + "..." : Titre;
            string auteurTronque = Auteur.Length > 28 ? Auteur.Substring(0, 25) + "..." : Auteur;
            string idTronque = Id.ToString();
            if (idTronque.Length > 28) idTronque = idTronque.Substring(0, 25) + "...";
            
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║          📖 LIVRE                       ║");
            Console.WriteLine("╠════════════════════════════════════════╣");
            Console.WriteLine($"║ ID      : {idTronque,-28} ║");
            Console.WriteLine($"║ Titre   : {titreTronque,-28} ║");
            Console.WriteLine($"║ Auteur  : {auteurTronque,-28} ║");
            Console.WriteLine($"║ Année   : {Annee,-28} ║");
            Console.WriteLine($"║ Pages   : {NombrePages,-28} ║");
            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.WriteLine();
        }
    }
}

