using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BibliothequeDigitale
{
    /// <summary>
    /// Class managing a collection of documents with save/load functionality
    /// </summary>
    public class Bibliotheque
    {
        private List<Document> documents;

        public Bibliotheque()
        {
            documents = new List<Document>();
        }

        /// <summary>
        /// Retourne le nombre total de documents dans la bibliothèque
        /// </summary>
        public int NombreDocuments => documents.Count;

        /// <summary>
        /// Adds a document to the library
        /// </summary>
        public void AjouterDocument(Document d)
        {
            if (d == null)
                throw new ArgumentNullException(nameof(d));

            documents.Add(d);
        }

        /// <summary>
        /// Retire un document par son ID
        /// Lance DocumentNonTrouveException si le document n'est pas trouvé
        /// </summary>
        public void SupprimerDocument(Guid id)
        {
            var document = documents.FirstOrDefault(d => d.Id == id);
            if (document == null)
            {
                throw new DocumentNonTrouveException($"Aucun document avec l'ID {id} n'a été trouvé.");
            }

            documents.Remove(document);
        }

        /// <summary>
        /// Obtient un document par son ID
        /// Retourne null si non trouvé
        /// </summary>
        public Document? ObtenirDocument(Guid id)
        {
            return documents.FirstOrDefault(d => d.Id == id);
        }

        /// <summary>
        /// Modifie un document existant
        /// Lance DocumentNonTrouveException si le document n'est pas trouvé
        /// </summary>
        public void ModifierDocument(Guid id, string nouveauTitre, string nouvelAuteur, int nouvelleAnnee)
        {
            var document = ObtenirDocument(id);
            if (document == null)
            {
                throw new DocumentNonTrouveException($"Aucun document avec l'ID {id} n'a été trouvé.");
            }

            document.Titre = nouveauTitre;
            document.Auteur = nouvelAuteur;
            document.Annee = nouvelleAnnee;
        }

        /// <summary>
        /// Recherche des documents par année
        /// </summary>
        public List<Document> RechercherParAnnee(int annee)
        {
            var resultats = documents.Where(d => d.Annee == annee).ToList();
            if (resultats.Count == 0)
            {
                throw new DocumentNonTrouveException($"Aucun document trouvé pour l'année {annee}.");
            }
            return resultats;
        }

        /// <summary>
        /// Recherche des documents par type
        /// </summary>
        public List<T> RechercherParType<T>() where T : Document
        {
            return documents.OfType<T>().ToList();
        }

        /// <summary>
        /// Affiche les statistiques de la bibliothèque
        /// </summary>
        public void AfficherStatistiques()
        {
            int nbLivres = documents.OfType<Livre>().Count();
            int nbMagazines = documents.OfType<Magazine>().Count();
            int nbPDFs = documents.OfType<DocumentPDF>().Count();
            double tailleTotalePDF = documents.OfType<DocumentPDF>().Sum(p => p.TailleEnMo);
            int totalPages = documents.OfType<Livre>().Sum(l => l.NombrePages);

            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║       📊 STATISTIQUES                  ║");
            Console.WriteLine("╠════════════════════════════════════════╣");
            Console.WriteLine($"║ Total documents    : {NombreDocuments,-20} ║");
            Console.WriteLine($"║ Livres             : {nbLivres,-20} ║");
            Console.WriteLine($"║ Magazines          : {nbMagazines,-20} ║");
            Console.WriteLine($"║ Documents PDF      : {nbPDFs,-20} ║");
            if (totalPages > 0)
                Console.WriteLine($"║ Total pages        : {totalPages,-20} ║");
            if (nbPDFs > 0)
                Console.WriteLine($"║ Taille totale PDF  : {tailleTotalePDF:F2} Mo{"",-14} ║");
            if (documents.Any())
            {
                int anneeMin = documents.Min(d => d.Annee);
                int anneeMax = documents.Max(d => d.Annee);
                Console.WriteLine($"║ Année la plus ancienne : {anneeMin,-14} ║");
                Console.WriteLine($"║ Année la plus récente  : {anneeMax,-14} ║");
            }
            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.WriteLine();
        }

        /// <summary>
        /// Recherche des documents par mot-clé dans le titre ou l'auteur
        /// Lance DocumentNonTrouveException si aucun document n'est trouvé
        /// Si motCle est vide, retourne tous les documents
        /// </summary>
        public List<Document> Rechercher(string motCle)
        {
            if (string.IsNullOrWhiteSpace(motCle))
                return documents.ToList(); // Retourne tous les documents si vide

            var resultats = documents.Where(d =>
                d.Titre.Contains(motCle, StringComparison.OrdinalIgnoreCase) ||
                d.Auteur.Contains(motCle, StringComparison.OrdinalIgnoreCase)
            ).ToList();

            if (resultats.Count == 0)
            {
                throw new DocumentNonTrouveException($"Aucun document trouvé avec le mot-clé '{motCle}'.");
            }

            return resultats;
        }

        /// <summary>
        /// Displays all documents in the library
        /// </summary>
        public void AfficherTous()
        {
            if (documents.Count == 0)
            {
                Console.WriteLine("════════════════════════════════════════");
                Console.WriteLine("⚠️  La bibliothèque est vide.");
                Console.WriteLine("   Ajoutez des documents en utilisant l'option 1 du menu.");
                Console.WriteLine("════════════════════════════════════════");
                Console.WriteLine();
                return;
            }

            Console.WriteLine("════════════════════════════════════════");
            Console.WriteLine($"📚 TOUS LES DOCUMENTS ({documents.Count})");
            Console.WriteLine("════════════════════════════════════════");
            Console.WriteLine();
            foreach (var doc in documents)
            {
                doc.AfficherDetails();
            }
            Console.WriteLine("════════════════════════════════════════");
            Console.WriteLine();
        }

        /// <summary>
        /// Saves all documents to a CSV file
        /// Uses FileStream and StreamWriter with proper resource cleanup
        /// </summary>
        public void Sauvegarder(string cheminFichier)
        {
            if (string.IsNullOrWhiteSpace(cheminFichier))
                throw new ArgumentException("Le chemin du fichier ne peut pas être vide.", nameof(cheminFichier));

            try
            {
                using (FileStream fileStream = new FileStream(cheminFichier, FileMode.Create, FileAccess.Write))
                using (StreamWriter writer = new StreamWriter(fileStream))
                {
                    foreach (var doc in documents)
                    {
                        string ligne = SerializeDocument(doc);
                        writer.WriteLine(ligne);
                    }
                }
            }
            catch (DirectoryNotFoundException ex)
            {
                throw new IOException($"Le répertoire spécifié n'existe pas: {cheminFichier}", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new IOException($"Accès refusé au fichier: {cheminFichier}", ex);
            }
            catch (IOException ex)
            {
                throw new IOException($"Erreur lors de l'écriture du fichier: {cheminFichier}", ex);
            }
        }

        /// <summary>
        /// Loads documents from a CSV file
        /// Reads line by line and reconstructs the correct Document objects
        /// Uses proper resource cleanup
        /// </summary>
        public void Charger(string cheminFichier)
        {
            if (string.IsNullOrWhiteSpace(cheminFichier))
                throw new ArgumentException("Le chemin du fichier ne peut pas être vide.", nameof(cheminFichier));

            if (!File.Exists(cheminFichier))
            {
                throw new FileNotFoundException($"Le fichier n'existe pas: {cheminFichier}");
            }

            List<Document> documentsCharges = new List<Document>();
            int ligneNumero = 0;

            try
            {
                using (FileStream fileStream = new FileStream(cheminFichier, FileMode.Open, FileAccess.Read))
                using (StreamReader reader = new StreamReader(fileStream))
                {
                    string? ligne;
                    while ((ligne = reader.ReadLine()) != null)
                    {
                        ligneNumero++;
                        if (string.IsNullOrWhiteSpace(ligne))
                            continue;

                        try
                        {
                            Document? doc = DeserializeDocument(ligne);
                            if (doc != null)
                            {
                                documentsCharges.Add(doc);
                            }
                        }
                        catch (FormatException ex)
                        {
                            throw new FormatException($"Erreur de format à la ligne {ligneNumero}: {ex.Message}", ex);
                        }
                        catch (Exception ex)
                        {
                            throw new Exception($"Erreur lors du traitement de la ligne {ligneNumero}: {ex.Message}", ex);
                        }
                    }
                }

                // Replace existing documents with loaded ones
                documents = documentsCharges;
            }
            catch (FileNotFoundException)
            {
                throw; // Re-throw FileNotFoundException as-is
            }
            catch (DirectoryNotFoundException ex)
            {
                throw new IOException($"Le répertoire spécifié n'existe pas: {cheminFichier}", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new IOException($"Accès refusé au fichier: {cheminFichier}", ex);
            }
            catch (IOException ex)
            {
                throw new IOException($"Erreur lors de la lecture du fichier: {cheminFichier}", ex);
            }
        }

        /// <summary>
        /// Sérialise un Document au format CSV
        /// La première colonne indique le type de document
        /// Les champs texte sont échappés pour gérer les virgules
        /// </summary>
        private string SerializeDocument(Document doc)
        {
            string EscaperChamp(string champ)
            {
                // Si le champ contient une virgule, des guillemets ou un saut de ligne, on l'encadre de guillemets
                if (champ.Contains(',') || champ.Contains('"') || champ.Contains('\n') || champ.Contains('\r'))
                {
                    return "\"" + champ.Replace("\"", "\"\"") + "\"";
                }
                return champ;
            }

            if (doc is Livre livre)
            {
                return $"Livre,{livre.Id},{EscaperChamp(livre.Titre)},{EscaperChamp(livre.Auteur)},{livre.Annee},{livre.NombrePages}";
            }
            else if (doc is Magazine magazine)
            {
                return $"Magazine,{magazine.Id},{EscaperChamp(magazine.Titre)},{EscaperChamp(magazine.Auteur)},{magazine.Annee},{magazine.Numero}";
            }
            else if (doc is DocumentPDF pdf)
            {
                return $"DocumentPDF,{pdf.Id},{EscaperChamp(pdf.Titre)},{EscaperChamp(pdf.Auteur)},{pdf.Annee},{pdf.TailleEnMo}";
            }
            else
            {
                throw new NotSupportedException($"Type de document non supporté: {doc.GetType().Name}");
            }
        }

        /// <summary>
        /// Désérialise une ligne CSV en un objet Document
        /// Gère les champs échappés avec guillemets
        /// </summary>
        private Document? DeserializeDocument(string ligne)
        {
            if (string.IsNullOrWhiteSpace(ligne))
                return null;

            List<string> colonnes = new List<string>();
            bool dansGuillemets = false;
            string champActuel = "";
            
            for (int i = 0; i < ligne.Length; i++)
            {
                char c = ligne[i];
                
                if (c == '"')
                {
                    if (dansGuillemets && i + 1 < ligne.Length && ligne[i + 1] == '"')
                    {
                        // Guillemet échappé
                        champActuel += '"';
                        i++; // Passer le guillemet suivant
                    }
                    else
                    {
                        // Début ou fin de guillemets
                        dansGuillemets = !dansGuillemets;
                    }
                }
                else if (c == ',' && !dansGuillemets)
                {
                    colonnes.Add(champActuel);
                    champActuel = "";
                }
                else
                {
                    champActuel += c;
                }
            }
            colonnes.Add(champActuel); // Ajouter le dernier champ

            if (colonnes.Count < 5)
            {
                throw new FormatException($"Ligne invalide: nombre de colonnes insuffisant ({colonnes.Count})");
            }

            string typeDocument = colonnes[0].Trim();

            if (!Guid.TryParse(colonnes[1].Trim(), out Guid id))
            {
                throw new FormatException($"ID invalide: {colonnes[1]}");
            }

            string titre = colonnes[2].Trim();
            string auteur = colonnes[3].Trim();

            if (!int.TryParse(colonnes[4].Trim(), out int annee))
            {
                throw new FormatException($"Année invalide: {colonnes[4]}");
            }

            switch (typeDocument)
            {
                case "Livre":
                    if (colonnes.Count < 6)
                        throw new FormatException("Ligne Livre incomplète: nombre de pages manquant");
                    if (!int.TryParse(colonnes[5].Trim(), out int nombrePages))
                        throw new FormatException($"Nombre de pages invalide: {colonnes[5]}");
                    return new Livre(id, titre, auteur, annee, nombrePages);

                case "Magazine":
                    if (colonnes.Count < 6)
                        throw new FormatException("Ligne Magazine incomplète: numéro manquant");
                    if (!int.TryParse(colonnes[5].Trim(), out int numero))
                        throw new FormatException($"Numéro invalide: {colonnes[5]}");
                    return new Magazine(id, titre, auteur, annee, numero);

                case "DocumentPDF":
                    if (colonnes.Count < 6)
                        throw new FormatException("Ligne DocumentPDF incomplète: taille manquante");
                    if (!double.TryParse(colonnes[5].Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double taille))
                        throw new FormatException($"Taille invalide: {colonnes[5]}");
                    return new DocumentPDF(id, titre, auteur, annee, taille);

                default:
                    throw new FormatException($"Type de document inconnu: {typeDocument}");
            }
        }
    }
}

