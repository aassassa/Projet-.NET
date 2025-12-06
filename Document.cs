using System;

namespace BibliothequeDigitale
{
    /// <summary>
    /// Classe abstraite représentant un document dans la bibliothèque numérique
    /// </summary>
    public abstract class Document
    {
        private string _titre = string.Empty;
        private string _auteur = string.Empty;
        private int _annee;

        public Guid Id { get; set; }
        
        public string Titre
        {
            get => _titre;
            set => _titre = string.IsNullOrWhiteSpace(value) 
                ? throw new ArgumentException("Le titre ne peut pas être vide.", nameof(value)) 
                : value.Trim();
        }
        
        public string Auteur
        {
            get => _auteur;
            set => _auteur = string.IsNullOrWhiteSpace(value) 
                ? throw new ArgumentException("L'auteur ne peut pas être vide.", nameof(value)) 
                : value.Trim();
        }
        
        public int Annee
        {
            get => _annee;
            set => _annee = value < 1000 || value > DateTime.Now.Year + 1
                ? throw new ArgumentException($"L'année doit être entre 1000 et {DateTime.Now.Year + 1}.", nameof(value))
                : value;
        }

        /// <summary>
        /// Constructeur paramétré pour Document
        /// </summary>
        protected Document(Guid id, string titre, string auteur, int annee)
        {
            Id = id;
            Titre = titre;
            Auteur = auteur;
            Annee = annee;
        }

        /// <summary>
        /// Méthode abstraite pour afficher les détails du document
        /// Doit être implémentée par les classes dérivées
        /// </summary>
        public abstract void AfficherDetails();

        /// <summary>
        /// Retourne le type de document sous forme de string
        /// </summary>
        public virtual string GetTypeDocument()
        {
            return GetType().Name;
        }
    }
}

