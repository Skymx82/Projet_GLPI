using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetMathevonGuyot
{
    internal class Incident
    {
        private int id_incident;
        private string objet;
        private int niveau_urgence;
        private DateTime date_declaration;
        private int id_declarant;
        private int id_materiel;
        private int etat;
        private int id_type;
        private int id_technicien;

        public int Id_incident { get => id_incident; set => id_incident = value; }
        public string Objet { get => objet; set => objet = value; }
        public int Niveau_urgence { get => niveau_urgence; set => niveau_urgence = value; }
        public DateTime Date_declaration { get => date_declaration; set => date_declaration = value; }
        public int Id_declarant { get => id_declarant; set => id_declarant = value; }
        public int Id_materiel { get => id_materiel; set => id_materiel = value; }
        public int Etat { get => etat; set => etat = value; }
        public int Id_type { get => id_type; set => id_type = value; }
        public int Id_technicien { get => id_technicien; set => id_technicien = value; }

        public Incident(int id_incident, string objet, int niveau_urgence, DateTime date_declaration, int id_declarant, int id_materiel, int etat, int id_type, int id_technicien)
        {
            Id_incident = id_incident;
            Objet = objet;
            Niveau_urgence = niveau_urgence;
            Date_declaration = date_declaration;
            Id_declarant = id_declarant;
            Id_materiel = id_materiel;
            Etat = etat;
            Id_type = id_type;
            Id_technicien = id_technicien;
        }
    }
}
