using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ProjetMathevonGuyot
{
    internal class DatabaseConnection
    {
        private readonly string _connectionString;
        public DatabaseConnection()
        {
            _connectionString = "Server=localhost;Database=projetcsharp;Uid=root;Pwd=root;";
        }
        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }

        public static void AjouterTechnicien(Technicien unTechnicien)
        {
            DatabaseConnection db = new DatabaseConnection();
            using (MySqlConnection connection = db.GetConnection())
            {
                connection.Open();
                string query = "INSERT INTO personnel (nom, prenom, matricule, date_embauche, mot_de_passe, id_fonction) " +
                               "VALUES (@nom, @prenom, @matricule, @date_embauche, @mot_de_passe, @id_fonction); " +
                               "SELECT LAST_INSERT_ID();";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@nom", unTechnicien.Nom);
                    command.Parameters.AddWithValue("@prenom", unTechnicien.Prenom);
                    command.Parameters.AddWithValue("@matricule", unTechnicien.Matricule);
                    command.Parameters.AddWithValue("@date_embauche", unTechnicien.Date_embauche);
                    command.Parameters.AddWithValue("@mot_de_passe", unTechnicien.Mot_de_passe);
                    command.Parameters.AddWithValue("@id_fonction", 2);
                    // Execute the insert and get the new personnel ID
                    int newPersonnelId = Convert.ToInt32(command.ExecuteScalar());
                    // Now insert into technicien table
                    string techQuery = "INSERT INTO technicien (id_personnel, niveau_intervention, formation, competence, id_region) " +
                                       "VALUES (@id_personnel, @niveau_intervention, @formation, @competence, @id_region);";
                    using (MySqlCommand techCommand = new MySqlCommand(techQuery, connection))
                    {
                        techCommand.Parameters.AddWithValue("@id_personnel", newPersonnelId);
                        techCommand.Parameters.AddWithValue("@niveau_intervention", unTechnicien.Niveau_intervention);
                        techCommand.Parameters.AddWithValue("@formation", unTechnicien.Formation);
                        techCommand.Parameters.AddWithValue("@competence", unTechnicien.Competence);
                        techCommand.Parameters.AddWithValue("@id_region", unTechnicien.Id_region);
                        techCommand.ExecuteNonQuery();
                    }
                }
            }
        }

        public static void AjouterVisiteur(Personnel unPersonnel)
        {
            DatabaseConnection db = new DatabaseConnection();
            using (MySqlConnection connection = db.GetConnection())
            {
                connection.Open();
                string query = "INSERT INTO personnel (nom, prenom, matricule, date_embauche, mot_de_passe,id_fonction) " +
                               "VALUES (@nom, @prenom, @matricule, @date_embauche, @mot_de_passe, @id_fonction);";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@nom", unPersonnel.Nom);
                    command.Parameters.AddWithValue("@prenom", unPersonnel.Prenom);
                    command.Parameters.AddWithValue("@matricule", unPersonnel.Matricule);
                    command.Parameters.AddWithValue("@date_embauche", unPersonnel.Date_embauche);
                    command.Parameters.AddWithValue("@mot_de_passe", unPersonnel.Mot_de_passe);
                    command.Parameters.AddWithValue("@id_fonction", 1);

                    command.ExecuteNonQuery();
                }
            }
        }


        public static void AjouterMateriel(Materiel unMateriel)
        {
            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection connection = db.GetConnection())
            {
                connection.Open();

                string query = "INSERT INTO materiel (ref_materiel, carac_processeur, carac_memoire, carac_disque, " +
                               "date_achat_location, date_garantie, fournisseur, id_personnel_affecte) " +
                               "VALUES (@ref_materiel, @processeur, @memoire, @disque, @date_achat, @garantie, @fournisseur, @id_personnel);";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ref_materiel", unMateriel.Ref_materiel);
                    command.Parameters.AddWithValue("@processeur", unMateriel.Processeur);
                    command.Parameters.AddWithValue("@memoire", unMateriel.Memoir);
                    command.Parameters.AddWithValue("@disque", unMateriel.Disque_dur);
                    command.Parameters.AddWithValue("@date_achat", unMateriel.Date_achat);
                    command.Parameters.AddWithValue("@garantie", unMateriel.Garantie);
                    command.Parameters.AddWithValue("@fournisseur", unMateriel.Fournisseur);
                    command.Parameters.AddWithValue("@id_personnel", unMateriel.Id_personnel);

                    command.ExecuteNonQuery();
                }
            }
        }

        public static void AjouterIncident(Incident unIncident)
        {
            DatabaseConnection db = new DatabaseConnection();
            using (MySqlConnection connection = db.GetConnection())
            {
                connection.Open();
                string query = "INSERT INTO incident(objet_incident,niveau_urgence,date_declaration,id_declarant,id_materiel,id_etat,id_type_pc,id_technicien_en_charge,commentaire_responsable)"+
                               " VALUES (@objet_incident,@niveau_urgence,@date_declaration,@id_declarant,@id_materiel,@id_etat,@id_type_pc,@id_technicien_en_charge,@commentaire_responsable);";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@objet_incident", unIncident.Objet);
                    command.Parameters.AddWithValue("@niveau_urgence", unIncident.Niveau_urgence);
                    command.Parameters.AddWithValue("@date_declaration", unIncident.Date_declaration);
                    command.Parameters.AddWithValue("@id_declarant", unIncident.Id_declarant);
                    command.Parameters.AddWithValue("@id_materiel", unIncident.Id_materiel);
                    command.Parameters.AddWithValue("@id_etat", unIncident.Etat);
                    command.Parameters.AddWithValue("@id_type_pc", unIncident.Id_type);
                    command.Parameters.AddWithValue("@id_technicien_en_charge", unIncident.Id_technicien);
                    command.Parameters.AddWithValue("@commentaire_responsable", "");

                    command.ExecuteNonQuery();
                }
            }
        }

        public static void AjouterTravailTechnicien(TravailTechnicien unTravailTechnicien)
        {
            DatabaseConnection db = new DatabaseConnection();
            using (MySqlConnection connection = db.GetConnection())
            {
                connection.Open();
                string query = "INSERT INTO travailtechnicien (id_incident, id_technicien, date_travail, heure_debut, heure_fin, travail_realise) " +
                               "VALUES (@id_incident, @id_technicien, @date_travail, @heure_debut, @heure_fin, @travail_realise);";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_incident", unTravailTechnicien.Id_incident);
                    command.Parameters.AddWithValue("@id_technicien", unTravailTechnicien.Id_technicien);
                    command.Parameters.AddWithValue("@date_travail", unTravailTechnicien.Date_travail);
                    command.Parameters.AddWithValue("@heure_debut", unTravailTechnicien.Heure_debut);
                    command.Parameters.AddWithValue("@heure_fin", unTravailTechnicien.Heure_fin);
                    command.Parameters.AddWithValue("@travail_realise", unTravailTechnicien.Travail_realise);
                    command.ExecuteNonQuery();
                }
            }
        }

        public static void ModifierTechnicien(Technicien unTechnicien)
        {
            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection connection = db.GetConnection())
            {
                connection.Open();

                // --- Modifier la table personnel ---
                string queryPersonnel = "UPDATE personnel SET nom = @nom, prenom = @prenom, matricule = @matricule, " +
                                        "date_embauche = @date_embauche, mot_de_passe = @mot_de_passe " +
                                        "WHERE id_personnel = @id_personnel;";

                using (MySqlCommand cmd = new MySqlCommand(queryPersonnel, connection))
                {
                    cmd.Parameters.AddWithValue("@nom", unTechnicien.Nom);
                    cmd.Parameters.AddWithValue("@prenom", unTechnicien.Prenom);
                    cmd.Parameters.AddWithValue("@matricule", unTechnicien.Matricule);
                    cmd.Parameters.AddWithValue("@date_embauche", unTechnicien.Date_embauche);
                    cmd.Parameters.AddWithValue("@mot_de_passe", unTechnicien.Mot_de_passe);
                    cmd.Parameters.AddWithValue("@id_personnel", unTechnicien.Id_personnel);

                    cmd.ExecuteNonQuery();
                }

                // --- Modifier la table technicien ---
                string queryTech = "UPDATE technicien SET niveau_intervention = @niveau, formation = @formation, " +
                                   "competence = @competence, id_region = @id_region " +
                                   "WHERE id_personnel = @id_personnel;";

                using (MySqlCommand cmd2 = new MySqlCommand(queryTech, connection))
                {
                    cmd2.Parameters.AddWithValue("@niveau", unTechnicien.Niveau_intervention);
                    cmd2.Parameters.AddWithValue("@formation", unTechnicien.Formation);
                    cmd2.Parameters.AddWithValue("@competence", unTechnicien.Competence);
                    cmd2.Parameters.AddWithValue("@id_region", unTechnicien.Id_region);
                    cmd2.Parameters.AddWithValue("@id_personnel", unTechnicien.Id_personnel);

                    cmd2.ExecuteNonQuery();
                }
            }
        }

        public static void ModifierVisiteur(Personnel unPersonnel)
        {
            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection connection = db.GetConnection())
            {
                connection.Open();

                string query = "UPDATE personnel SET nom = @nom, prenom = @prenom, matricule = @matricule, " +
                               "date_embauche = @date_embauche, mot_de_passe = @mot_de_passe " +
                               "WHERE id_personnel = @id_personnel;";

                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@nom", unPersonnel.Nom);
                    cmd.Parameters.AddWithValue("@prenom", unPersonnel.Prenom);
                    cmd.Parameters.AddWithValue("@matricule", unPersonnel.Matricule);
                    cmd.Parameters.AddWithValue("@date_embauche", unPersonnel.Date_embauche);
                    cmd.Parameters.AddWithValue("@mot_de_passe", unPersonnel.Mot_de_passe);
                    cmd.Parameters.AddWithValue("@id_personnel", unPersonnel.Id_personnel);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void ModifierMateriel(Materiel unMateriel)
        {
            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection connection = db.GetConnection())
            {
                connection.Open();

                string query = "UPDATE materiel SET ref_materiel = @ref_materiel, carac_processeur = @processeur, " +
                               "carac_memoire = @memoire, carac_disque = @disque, date_achat_location = @date_achat, " +
                               "date_garantie = @garantie, fournisseur = @fournisseur, id_personnel_affecte = @id_personnel " +
                               "WHERE id_materiel = @id_materiel;";

                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@ref_materiel", unMateriel.Ref_materiel);
                    cmd.Parameters.AddWithValue("@processeur", unMateriel.Processeur);
                    cmd.Parameters.AddWithValue("@memoire", unMateriel.Memoir);
                    cmd.Parameters.AddWithValue("@disque", unMateriel.Disque_dur);
                    cmd.Parameters.AddWithValue("@date_achat", unMateriel.Date_achat);
                    cmd.Parameters.AddWithValue("@garantie", unMateriel.Garantie);
                    cmd.Parameters.AddWithValue("@fournisseur", unMateriel.Fournisseur);
                    cmd.Parameters.AddWithValue("@id_personnel", unMateriel.Id_personnel);
                    cmd.Parameters.AddWithValue("@id_materiel", unMateriel.Id_materiel);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void ModifierIncident(Incident inc)
        {
            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection connection = db.GetConnection())
            {
                connection.Open();

                string query = "UPDATE incident SET objet_incident = @objet, niveau_urgence = @urgence, " +
                               "date_declaration = @date_decl, id_declarant = @id_decl, id_materiel = @id_mat, " +
                               "id_etat = @etat, id_type_pc = @type_pc, id_technicien_en_charge = @tech, " +
                               "commentaire_responsable = @commentaire " +
                               "WHERE id_incident = @id_incident;";

                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@objet", inc.Objet);
                    cmd.Parameters.AddWithValue("@urgence", inc.Niveau_urgence);
                    cmd.Parameters.AddWithValue("@date_decl", inc.Date_declaration);
                    cmd.Parameters.AddWithValue("@id_decl", inc.Id_declarant);
                    cmd.Parameters.AddWithValue("@id_mat", inc.Id_materiel);
                    cmd.Parameters.AddWithValue("@etat", inc.Etat);
                    cmd.Parameters.AddWithValue("@type_pc", inc.Id_type);
                    cmd.Parameters.AddWithValue("@tech", inc.Id_technicien);
                    cmd.Parameters.AddWithValue("@commentaire", "");
                    cmd.Parameters.AddWithValue("@id_incident", inc.Id_incident);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void ModifierTravailTechnicien(TravailTechnicien t)
        {
            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection connection = db.GetConnection())
            {
                connection.Open();

                string query = "UPDATE travailtechnicien SET id_incident = @id_incident, id_technicien = @id_technicien, " +
                               "date_travail = @date_travail, heure_debut = @heure_debut, heure_fin = @heure_fin, " +
                               "travail_realise = @travail_realise WHERE id_travail = @id_travail;";

                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id_incident", t.Id_incident);
                    cmd.Parameters.AddWithValue("@id_technicien", t.Id_technicien);
                    cmd.Parameters.AddWithValue("@date_travail", t.Date_travail);
                    cmd.Parameters.AddWithValue("@heure_debut", t.Heure_debut);
                    cmd.Parameters.AddWithValue("@heure_fin", t.Heure_fin);
                    cmd.Parameters.AddWithValue("@travail_realise", t.Travail_realise);
                    cmd.Parameters.AddWithValue("@id_travail", t.Id_travail);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void SupprimerTechnicien(int idPersonnel)
        {
            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection connection = db.GetConnection())
            {
                connection.Open();

                // 1) Supprimer dans technicien
                string queryTech = "DELETE FROM technicien WHERE id_personnel = @id_personnel;";
                using (MySqlCommand cmdTech = new MySqlCommand(queryTech, connection))
                {
                    cmdTech.Parameters.AddWithValue("@id_personnel", idPersonnel);
                    cmdTech.ExecuteNonQuery();
                }

                // 2) Supprimer dans personnel
                string queryPers = "DELETE FROM personnel WHERE id_personnel = @id_personnel;";
                using (MySqlCommand cmdPers = new MySqlCommand(queryPers, connection))
                {
                    cmdPers.Parameters.AddWithValue("@id_personnel", idPersonnel);
                    cmdPers.ExecuteNonQuery();
                }
            }
        }

        public static void SupprimerVisiteur(int idPersonnel)
        {
            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection connection = db.GetConnection())
            {
                connection.Open();

                string query = "DELETE FROM personnel WHERE id_personnel = @id_personnel;";
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id_personnel", idPersonnel);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void SupprimerMateriel(int idMateriel)
        {
            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection connection = db.GetConnection())
            {
                connection.Open();

                string query = "DELETE FROM materiel WHERE id_materiel = @id_materiel;";
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id_materiel", idMateriel);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void SupprimerIncident(int idIncident)
        {
            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection connection = db.GetConnection())
            {
                connection.Open();

                string query = "DELETE FROM incident WHERE id_incident = @id_incident;";
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id_incident", idIncident);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void SupprimerTravailTechnicien(int idTravail)
        {
            DatabaseConnection db = new DatabaseConnection();

            using (MySqlConnection connection = db.GetConnection())
            {
                connection.Open();

                string query = "DELETE FROM travailtechnicien WHERE id_travail = @id_travail;";
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id_travail", idTravail);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static int Connexion(string matricule, string motDePasse)
        {
            DatabaseConnection db = new DatabaseConnection();
            using (MySqlConnection connection = db.GetConnection())
            {
                connection.Open();
                string query = "SELECT id_fonction FROM personnel WHERE matricule = @matricule AND mot_de_passe = @mot_de_passe;";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@matricule", matricule);
                    command.Parameters.AddWithValue("@mot_de_passe", motDePasse);
                    object result = command.ExecuteScalar();
                    if (result != null)
                    {
                        return Convert.ToInt32(result);
                    }
                    else
                    {
                        return -1; // Connexion échouée
                    }
                }
            }
        }

        public static int GetPersonnelId(string matricule)
        {
            DatabaseConnection db = new DatabaseConnection();
            using (MySqlConnection connection = db.GetConnection())
            {
                connection.Open();
                string query = "SELECT id_personnel FROM personnel WHERE matricule = @matricule;";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@matricule", matricule);
                    object result = command.ExecuteScalar();
                    if (result != null)
                    {
                        return Convert.ToInt32(result);
                    }
                    else
                    {
                        return -1; // Personnel non trouvé
                    }
                }
            }
        }

        public static List<Materiel> GetAllMateriel()
        {
            List<Materiel> materiels = new List<Materiel>();
            DatabaseConnection db = new DatabaseConnection();
            using (MySqlConnection connection = db.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM materiel;";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Materiel materiel = new Materiel(
                                reader.GetInt32("id_materiel"),
                                reader.GetString("ref_materiel"),
                                reader.GetString("carac_processeur"),
                                reader.GetString("carac_memoire"),
                                reader.GetString("carac_disque"),
                                reader.GetDateTime("date_achat_location"),
                                reader.GetDateTime("date_garantie"),
                                reader.GetString("fournisseur"),
                                reader.GetInt32("id_personnel_affecte")
                            );
                            materiels.Add(materiel);
                        }
                    }
                }
            }

            return materiels;
        }

        public static List<Personnel> GetAllVisiteur()
        {
            List<Personnel> visiteurs = new List<Personnel>();
            DatabaseConnection db = new DatabaseConnection();
            using (MySqlConnection connection = db.GetConnection())
            {
                connection.Open();
                string query = "SELECT id_personnel, nom, prenom, matricule, date_embauche, mot_de_passe, id_fonction FROM personnel WHERE id_fonction = 1;";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Personnel visiteur = new Personnel(
                                reader.GetInt32("id_personnel"),
                                reader.GetString("nom"),
                                reader.GetString("prenom"),
                                reader.GetString("matricule"),
                                reader.GetDateTime("date_embauche"),
                                reader.GetString("mot_de_passe"),
                                reader.GetInt32("id_fonction")
                            );
                            visiteurs.Add(visiteur);
                        }
                    }
                }
            }
            return visiteurs;
        }

        public static List<Incident> GetAllIncident()
        {
            List<Incident> incidents = new List<Incident>();
            DatabaseConnection db = new DatabaseConnection();
            using (MySqlConnection connection = db.GetConnection())
            {
                connection.Open();
                string query = "SELECT id_incident, objet_incident, niveau_urgence, date_declaration, id_declarant, id_materiel, id_etat, id_type_pc, id_technicien_en_charge FROM incident;";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Incident incident = new Incident(
                                reader.GetInt32("id_incident"),
                                reader.GetString("objet_incident"),
                                reader.GetInt32("niveau_urgence"),
                                reader.GetDateTime("date_declaration"),
                                reader.GetInt32("id_declarant"),
                                reader.GetInt32("id_materiel"),
                                reader.GetInt32("id_etat"),
                                reader.GetInt32("id_type_pc"),
                                reader.GetInt32("id_technicien_en_charge")
                            );
                            incidents.Add(incident);
                        }
                    }
                }
            }
            return incidents;
        }

    }
}
