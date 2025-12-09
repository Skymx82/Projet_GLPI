using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetMathevonGuyot
{
    internal class TravailTechnicien
    {
        private int id_travail;
        private int id_incident;
        private int id_technicien;
        private DateTime date_travail;
        private TimeSpan heure_debut;
        private TimeSpan heure_fin;
        private string travail_realise;

        public int Id_travail { get => id_travail; set => id_travail = value; }
        public int Id_incident { get => id_incident; set => id_incident = value; }
        public int Id_technicien { get => id_technicien; set => id_technicien = value; }
        public DateTime Date_travail { get => date_travail; set => date_travail = value; }
        public TimeSpan Heure_debut { get => heure_debut; set => heure_debut = value; }
        public TimeSpan Heure_fin { get => heure_fin; set => heure_fin = value; }
        public string Travail_realise { get => travail_realise; set => travail_realise = value; }

        public TravailTechnicien(int id_travail, int id_incident, int id_technicien, DateTime date_travail, TimeSpan heure_debut, TimeSpan heure_fin, string travail_realise)
        {
            Id_travail = id_travail;
            Id_incident = id_incident;
            Id_technicien = id_technicien;
            Date_travail = date_travail;
            Heure_debut = heure_debut;
            Heure_fin = heure_fin;
            Travail_realise = travail_realise;
        }
    }
}
