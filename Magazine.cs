using System;

namespace BibliothequeDigitale
{
    /// <summary>
    /// Classe concrète représentant un magazine dans la bibliothèque
    /// </summary>
    public class Magazine : Document
    {
        private int _numero;

        public int Numero
        {
            get => _numero;
            set => _numero = value <= 0 
                ? throw new ArgumentException("Le numéro doit être supérieur à 0.", nameof(value)) 
                : value;
        }

        public Magazine(Guid id, string titre, string auteur, int annee, int numero)
            : base(id, titre, auteur, annee)
        {
            Numero = numero;
        }

        public override void AfficherDetails()
        {
            string titreTronque = Titre.Length > 28 ? Titre.Substring(0, 25) + "..." : Titre;
            string auteurTronque = Auteur.Length > 28 ? Auteur.Substring(0, 25) + "..." : Auteur;
            string idTronque = Id.ToString();
            if (idTronque.Length > 28) idTronque = idTronque.Substring(0, 25) + "...";
            
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║          📰 MAGAZINE                    ║");
            Console.WriteLine("╠════════════════════════════════════════╣");
            Console.WriteLine($"║ ID      : {idTronque,-28} ║");
            Console.WriteLine($"║ Titre   : {titreTronque,-28} ║");
            Console.WriteLine($"║ Auteur  : {auteurTronque,-28} ║");
            Console.WriteLine($"║ Année   : {Annee,-28} ║");
            Console.WriteLine($"║ Numéro  : {Numero,-28} ║");
            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.WriteLine();
        }
    }
}

