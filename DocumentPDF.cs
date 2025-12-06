using System;

namespace BibliothequeDigitale
{
    /// <summary>
    /// Classe concrète représentant un document PDF dans la bibliothèque
    /// </summary>
    public class DocumentPDF : Document
    {
        private double _tailleEnMo;

        public double TailleEnMo
        {
            get => _tailleEnMo;
            set => _tailleEnMo = value <= 0 
                ? throw new ArgumentException("La taille doit être supérieure à 0.", nameof(value)) 
                : value;
        }

        public DocumentPDF(Guid id, string titre, string auteur, int annee, double tailleEnMo)
            : base(id, titre, auteur, annee)
        {
            TailleEnMo = tailleEnMo;
        }

        public override void AfficherDetails()
        {
            string titreTronque = Titre.Length > 28 ? Titre.Substring(0, 25) + "..." : Titre;
            string auteurTronque = Auteur.Length > 28 ? Auteur.Substring(0, 25) + "..." : Auteur;
            string idTronque = Id.ToString();
            if (idTronque.Length > 28) idTronque = idTronque.Substring(0, 25) + "...";
            string tailleStr = $"{TailleEnMo:F2} Mo";
            
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║          📄 DOCUMENT PDF                ║");
            Console.WriteLine("╠════════════════════════════════════════╣");
            Console.WriteLine($"║ ID      : {idTronque,-28} ║");
            Console.WriteLine($"║ Titre   : {titreTronque,-28} ║");
            Console.WriteLine($"║ Auteur  : {auteurTronque,-28} ║");
            Console.WriteLine($"║ Année   : {Annee,-28} ║");
            Console.WriteLine($"║ Taille  : {tailleStr,-28} ║");
            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.WriteLine();
        }
    }
}

