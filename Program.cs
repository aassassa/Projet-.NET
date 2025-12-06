using System;
using System.Collections.Generic;

namespace BibliothequeDigitale
{
    class Program
    {
        static void Main(string[] args)
        {
            Bibliotheque bibliotheque = new Bibliotheque();
            bool continuer = true;

            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║  BIBLIOTHÈQUE NUMÉRIQUE - SYSTÈME     ║");
            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.WriteLine();

            while (continuer)
            {
                AfficherMenu();
                string choix = Console.ReadLine()?.Trim() ?? "";

                try
                {
                    switch (choix)
                    {
                        case "1":
                            AjouterDocument(bibliotheque);
                            break;
                        case "2":
                            AfficherTous(bibliotheque);
                            break;
                        case "3":
                            ModifierDocument(bibliotheque);
                            break;
                        case "4":
                            SupprimerDocument(bibliotheque);
                            break;
                        case "5":
                            Rechercher(bibliotheque);
                            break;
                        case "6":
                            RechercherParAnnee(bibliotheque);
                            break;
                        case "7":
                            RechercherParType(bibliotheque);
                            break;
                        case "8":
                            Sauvegarder(bibliotheque);
                            break;
                        case "9":
                            Charger(bibliotheque);
                            break;
                        case "10":
                            AfficherStatistiques(bibliotheque);
                            break;
                        case "0":
                            continuer = false;
                            Console.WriteLine();
                            Console.WriteLine("╔════════════════════════════════════════╗");
                            Console.WriteLine("║         👋 Au revoir !                  ║");
                            Console.WriteLine("╚════════════════════════════════════════╝");
                            Console.WriteLine();
                            break;
                        default:
                            Console.WriteLine("❌ Option invalide. Veuillez choisir un nombre entre 0 et 10.");
                            Console.WriteLine();
                            break;
                    }
                }
                catch (DocumentNonTrouveException ex)
                {
                    Console.WriteLine($"❌ Erreur: {ex.Message}");
                    Console.WriteLine();
                }
                catch (FileNotFoundException ex)
                {
                    Console.WriteLine($"❌ Erreur: Fichier non trouvé - {ex.Message}");
                    Console.WriteLine();
                }
                catch (FormatException ex)
                {
                    Console.WriteLine($"❌ Erreur de format: {ex.Message}");
                    Console.WriteLine();
                }
                catch (IOException ex)
                {
                    Console.WriteLine($"❌ Erreur d'entrée/sortie: {ex.Message}");
                    Console.WriteLine();
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"❌ Erreur d'argument: {ex.Message}");
                    Console.WriteLine();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Erreur inattendue: {ex.Message}");
                    Console.WriteLine($"   Type: {ex.GetType().Name}");
                    Console.WriteLine();
                }
            }
        }

        static void AfficherMenu()
        {
            Console.WriteLine("════════════════════════════════════════");
            Console.WriteLine("         MENU PRINCIPAL");
            Console.WriteLine("════════════════════════════════════════");
            Console.WriteLine("  DOCUMENTS");
            Console.WriteLine("  1. Ajouter un document");
            Console.WriteLine("  2. Afficher tous les documents");
            Console.WriteLine("  3. Modifier un document");
            Console.WriteLine("  4. Supprimer un document");
            Console.WriteLine();
            Console.WriteLine("  RECHERCHE");
            Console.WriteLine("  5. Rechercher par mot-clé");
            Console.WriteLine("  6. Rechercher par année");
            Console.WriteLine("  7. Rechercher par type");
            Console.WriteLine();
            Console.WriteLine("  FICHIERS");
            Console.WriteLine("  8. Sauvegarder dans un fichier");
            Console.WriteLine("  9. Charger depuis un fichier");
            Console.WriteLine();
            Console.WriteLine("  STATISTIQUES");
            Console.WriteLine("  10. Afficher les statistiques");
            Console.WriteLine();
            Console.WriteLine("  0. Quitter");
            Console.WriteLine("════════════════════════════════════════");
            Console.Write("Votre choix: ");
        }

        static void AjouterDocument(Bibliotheque bibliotheque)
        {
            Console.WriteLine();
            Console.WriteLine("════════════════════════════════════════");
            Console.WriteLine("        AJOUTER UN DOCUMENT");
            Console.WriteLine("════════════════════════════════════════");
            Console.WriteLine("Type de document:");
            Console.WriteLine("1. 📖 Livre");
            Console.WriteLine("2. 📰 Magazine");
            Console.WriteLine("3. 📄 Document PDF");
            Console.Write("Choix: ");
            string typeChoix = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Titre: ");
            string titre = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(titre))
            {
                Console.WriteLine("❌ Le titre ne peut pas être vide.");
                Console.WriteLine();
                return;
            }

            Console.Write("Auteur: ");
            string auteur = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(auteur))
            {
                Console.WriteLine("❌ L'auteur ne peut pas être vide.");
                Console.WriteLine();
                return;
            }

            Console.Write("Année: ");
            if (!int.TryParse(Console.ReadLine(), out int annee))
            {
                Console.WriteLine("❌ Année invalide.");
                Console.WriteLine();
                return;
            }

            Guid id = Guid.NewGuid();
            Document? doc = null;

            switch (typeChoix)
            {
                case "1":
                    Console.Write("Nombre de pages: ");
                    if (!int.TryParse(Console.ReadLine(), out int nombrePages))
                    {
                        Console.WriteLine("❌ Nombre de pages invalide.");
                        Console.WriteLine();
                        return;
                    }
                    doc = new Livre(id, titre, auteur, annee, nombrePages);
                    break;

                case "2":
                    Console.Write("Numéro: ");
                    if (!int.TryParse(Console.ReadLine(), out int numero))
                    {
                        Console.WriteLine("❌ Numéro invalide.");
                        Console.WriteLine();
                        return;
                    }
                    doc = new Magazine(id, titre, auteur, annee, numero);
                    break;

                case "3":
                    Console.Write("Taille (Mo): ");
                    if (!double.TryParse(Console.ReadLine(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double taille))
                    {
                        Console.WriteLine("❌ Taille invalide.");
                        Console.WriteLine();
                        return;
                    }
                    doc = new DocumentPDF(id, titre, auteur, annee, taille);
                    break;

                default:
                    Console.WriteLine("❌ Type de document invalide.");
                    Console.WriteLine();
                    return;
            }

            bibliotheque.AjouterDocument(doc);
            Console.WriteLine("✅ Document ajouté avec succès !");
            Console.WriteLine();
        }

        static void AfficherTous(Bibliotheque bibliotheque)
        {
            Console.WriteLine();
            bibliotheque.AfficherTous();
        }

        static void Rechercher(Bibliotheque bibliotheque)
        {
            Console.WriteLine();
            Console.WriteLine("════════════════════════════════════════");
            Console.WriteLine("      RECHERCHER PAR MOT-CLÉ");
            Console.WriteLine("════════════════════════════════════════");
            Console.Write("Mot-clé: ");
            string motCle = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(motCle))
            {
                Console.WriteLine("❌ Le mot-clé ne peut pas être vide.");
                Console.WriteLine();
                return;
            }

            try
            {
                List<Document> resultats = bibliotheque.Rechercher(motCle);
                Console.WriteLine();
                Console.WriteLine("════════════════════════════════════════");
                Console.WriteLine($"✅ {resultats.Count} document(s) trouvé(s)");
                Console.WriteLine("════════════════════════════════════════");
                Console.WriteLine();
                foreach (var doc in resultats)
                {
                    doc.AfficherDetails();
                }
            }
            catch (DocumentNonTrouveException)
            {
                throw; // Re-throw to be handled by Main
            }
        }

        static void SupprimerDocument(Bibliotheque bibliotheque)
        {
            Console.WriteLine();
            Console.WriteLine("════════════════════════════════════════");
            Console.WriteLine("        SUPPRIMER UN DOCUMENT");
            Console.WriteLine("════════════════════════════════════════");
            
            if (bibliotheque.NombreDocuments == 0)
            {
                Console.WriteLine("⚠️  La bibliothèque est vide. Aucun document à supprimer.");
                Console.WriteLine();
                return;
            }

            // Afficher la liste des documents avec numéros
            AfficherListeDocuments(bibliotheque);
            Console.Write("Entrez l'ID du document à supprimer (ou 'annuler' pour annuler): ");
            string idString = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(idString) || idString.Equals("annuler", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("❌ Suppression annulée.");
                Console.WriteLine();
                return;
            }

            if (!Guid.TryParse(idString, out Guid id))
            {
                Console.WriteLine("❌ ID invalide. Format attendu: Guid.");
                Console.WriteLine();
                return;
            }

            try
            {
                var doc = bibliotheque.ObtenirDocument(id);
                if (doc != null)
                {
                    Console.WriteLine();
                    Console.WriteLine("Document à supprimer :");
                    doc.AfficherDetails();
                    Console.Write("Confirmez la suppression (oui/non): ");
                    string confirmation = Console.ReadLine()?.Trim() ?? "";
                    
                    if (confirmation.Equals("oui", StringComparison.OrdinalIgnoreCase) || 
                        confirmation.Equals("o", StringComparison.OrdinalIgnoreCase))
                    {
                        bibliotheque.SupprimerDocument(id);
                        Console.WriteLine("✅ Document supprimé avec succès !");
                    }
                    else
                    {
                        Console.WriteLine("❌ Suppression annulée.");
                    }
                }
                else
                {
                    throw new DocumentNonTrouveException($"Aucun document avec l'ID {id} n'a été trouvé.");
                }
                Console.WriteLine();
            }
            catch (DocumentNonTrouveException)
            {
                throw; // Re-throw to be handled by Main
            }
        }

        static void ModifierDocument(Bibliotheque bibliotheque)
        {
            Console.WriteLine();
            Console.WriteLine("════════════════════════════════════════");
            Console.WriteLine("        MODIFIER UN DOCUMENT");
            Console.WriteLine("════════════════════════════════════════");
            
            if (bibliotheque.NombreDocuments == 0)
            {
                Console.WriteLine("⚠️  La bibliothèque est vide. Aucun document à modifier.");
                Console.WriteLine();
                return;
            }

            AfficherListeDocuments(bibliotheque);
            Console.Write("Entrez l'ID du document à modifier (ou 'annuler' pour annuler): ");
            string idString = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(idString) || idString.Equals("annuler", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("❌ Modification annulée.");
                Console.WriteLine();
                return;
            }

            if (!Guid.TryParse(idString, out Guid id))
            {
                Console.WriteLine("❌ ID invalide. Format attendu: Guid.");
                Console.WriteLine();
                return;
            }

            try
            {
                var doc = bibliotheque.ObtenirDocument(id);
                if (doc == null)
                {
                    throw new DocumentNonTrouveException($"Aucun document avec l'ID {id} n'a été trouvé.");
                }

                Console.WriteLine();
                Console.WriteLine("Document actuel :");
                doc.AfficherDetails();

                Console.Write("Nouveau titre (laissez vide pour garder): ");
                string nouveauTitre = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(nouveauTitre))
                    nouveauTitre = doc.Titre;

                Console.Write("Nouvel auteur (laissez vide pour garder): ");
                string nouvelAuteur = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(nouvelAuteur))
                    nouvelAuteur = doc.Auteur;

                Console.Write("Nouvelle année (laissez vide pour garder): ");
                string anneeStr = Console.ReadLine()?.Trim() ?? "";
                int nouvelleAnnee = doc.Annee;
                if (!string.IsNullOrWhiteSpace(anneeStr) && int.TryParse(anneeStr, out int annee))
                {
                    nouvelleAnnee = annee;
                }

                bibliotheque.ModifierDocument(id, nouveauTitre, nouvelAuteur, nouvelleAnnee);
                Console.WriteLine("✅ Document modifié avec succès !");
                Console.WriteLine();
            }
            catch (DocumentNonTrouveException)
            {
                throw;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"❌ Erreur: {ex.Message}");
                Console.WriteLine();
            }
        }

        static void AfficherListeDocuments(Bibliotheque bibliotheque)
        {
            var docs = bibliotheque.Rechercher("");
            Console.WriteLine();
            Console.WriteLine("Liste des documents:");
            Console.WriteLine();
            int index = 1;
            foreach (var doc in docs)
            {
                Console.WriteLine($"{index}. {doc.GetTypeDocument()} - {doc.Titre} par {doc.Auteur} ({doc.Annee})");
                Console.WriteLine($"   ID: {doc.Id}");
                Console.WriteLine();
                index++;
            }
        }

        static void RechercherParAnnee(Bibliotheque bibliotheque)
        {
            Console.WriteLine();
            Console.WriteLine("════════════════════════════════════════");
            Console.WriteLine("      RECHERCHER PAR ANNÉE");
            Console.WriteLine("════════════════════════════════════════");
            Console.Write("Année: ");
            string anneeStr = Console.ReadLine()?.Trim() ?? "";

            if (!int.TryParse(anneeStr, out int annee))
            {
                Console.WriteLine("❌ Année invalide.");
                Console.WriteLine();
                return;
            }

            try
            {
                List<Document> resultats = bibliotheque.RechercherParAnnee(annee);
                Console.WriteLine();
                Console.WriteLine($"✅ {resultats.Count} document(s) trouvé(s) pour l'année {annee}:");
                Console.WriteLine();
                foreach (var doc in resultats)
                {
                    doc.AfficherDetails();
                }
            }
            catch (DocumentNonTrouveException)
            {
                throw;
            }
        }

        static void RechercherParType(Bibliotheque bibliotheque)
        {
            Console.WriteLine();
            Console.WriteLine("════════════════════════════════════════");
            Console.WriteLine("      RECHERCHER PAR TYPE");
            Console.WriteLine("════════════════════════════════════════");
            Console.WriteLine("Type de document:");
            Console.WriteLine("1. Livre");
            Console.WriteLine("2. Magazine");
            Console.WriteLine("3. Document PDF");
            Console.Write("Choix: ");
            string typeChoix = Console.ReadLine()?.Trim() ?? "";

            Console.WriteLine();
            List<Document> resultats = new List<Document>();

            switch (typeChoix)
            {
                case "1":
                    resultats = bibliotheque.RechercherParType<Livre>().Cast<Document>().ToList();
                    break;
                case "2":
                    resultats = bibliotheque.RechercherParType<Magazine>().Cast<Document>().ToList();
                    break;
                case "3":
                    resultats = bibliotheque.RechercherParType<DocumentPDF>().Cast<Document>().ToList();
                    break;
                default:
                    Console.WriteLine("❌ Type invalide.");
                    Console.WriteLine();
                    return;
            }

            if (resultats.Count == 0)
            {
                Console.WriteLine($"⚠️  Aucun document de ce type trouvé.");
                Console.WriteLine();
                return;
            }

            Console.WriteLine($"✅ {resultats.Count} document(s) trouvé(s):");
            Console.WriteLine();
            foreach (var doc in resultats)
            {
                doc.AfficherDetails();
            }
        }

        static void AfficherStatistiques(Bibliotheque bibliotheque)
        {
            Console.WriteLine();
            bibliotheque.AfficherStatistiques();
        }

        static void Sauvegarder(Bibliotheque bibliotheque)
        {
            Console.WriteLine();
            Console.WriteLine("════════════════════════════════════════");
            Console.WriteLine("           SAUVEGARDER");
            Console.WriteLine("════════════════════════════════════════");
            
            if (bibliotheque.NombreDocuments == 0)
            {
                Console.WriteLine("⚠️  La bibliothèque est vide. Aucun document à sauvegarder.");
                Console.WriteLine();
                return;
            }

            Console.Write("Chemin du fichier (ex: bibliotheque.csv, laissez vide pour 'bibliotheque.csv'): ");
            string cheminFichier = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(cheminFichier))
            {
                cheminFichier = "bibliotheque.csv";
            }

            if (!cheminFichier.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                cheminFichier += ".csv";
            }

            try
            {
                bibliotheque.Sauvegarder(cheminFichier);
                Console.WriteLine($"✅ {bibliotheque.NombreDocuments} document(s) sauvegardé(s) avec succès dans: {cheminFichier}");
                Console.WriteLine();
            }
            catch (IOException)
            {
                throw; // Re-throw to be handled by Main
            }
            catch (ArgumentException)
            {
                throw; // Re-throw to be handled by Main
            }
        }

        static void Charger(Bibliotheque bibliotheque)
        {
            Console.WriteLine();
            Console.WriteLine("════════════════════════════════════════");
            Console.WriteLine("            CHARGER");
            Console.WriteLine("════════════════════════════════════════");
            
            if (bibliotheque.NombreDocuments > 0)
            {
                Console.WriteLine($"⚠️  Attention: La bibliothèque contient déjà {bibliotheque.NombreDocuments} document(s).");
                Console.WriteLine("   Le chargement remplacera tous les documents existants.");
                Console.Write("   Continuer ? (oui/non): ");
                string confirmation = Console.ReadLine()?.Trim() ?? "";
                if (!confirmation.Equals("oui", StringComparison.OrdinalIgnoreCase) && 
                    !confirmation.Equals("o", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("❌ Chargement annulé.");
                    Console.WriteLine();
                    return;
                }
            }

            Console.Write("Chemin du fichier (ex: bibliotheque.csv, laissez vide pour 'bibliotheque.csv'): ");
            string cheminFichier = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(cheminFichier))
            {
                cheminFichier = "bibliotheque.csv";
            }

            if (!cheminFichier.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                cheminFichier += ".csv";
            }

            try
            {
                int ancienNombre = bibliotheque.NombreDocuments;
                bibliotheque.Charger(cheminFichier);
                Console.WriteLine($"✅ {bibliotheque.NombreDocuments} document(s) chargé(s) avec succès depuis: {cheminFichier}");
                Console.WriteLine();
            }
            catch (FileNotFoundException)
            {
                throw; // Re-throw to be handled by Main
            }
            catch (FormatException)
            {
                throw; // Re-throw to be handled by Main
            }
            catch (IOException)
            {
                throw; // Re-throw to be handled by Main
            }
            catch (ArgumentException)
            {
                throw; // Re-throw to be handled by Main
            }
            catch (Exception)
            {
                throw; // Re-throw to be handled by Main
            }
        }
    }
}

