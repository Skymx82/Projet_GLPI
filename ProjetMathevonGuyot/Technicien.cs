using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetMathevonGuyot
{
    internal class Technicien:Personnel
    {
        private int id_technicien;
        private int niveau_intervention;
        private string formation;
        private string competence;
        private int id_region;

        public int Id_technicien { get => id_technicien; set => id_technicien = value; }
        public int Niveau_intervention { get => niveau_intervention; set => niveau_intervention = value; }
        public string Formation { get => formation; set => formation = value; }
        public string Competence { get => competence; set => competence = value; }
        public int Id_region { get => id_region; set => id_region = value; }

        public Technicien(int id_personnel, string nom, string prenom, string matricule, DateTime date_embauche, string mot_de_passe, int id_fonction,
            int id_technicien, int niveau_intervention, string formation, string competence, int id_region)
            : base(id_personnel, nom, prenom, matricule, date_embauche, mot_de_passe, id_fonction)
        {
            Id_technicien = id_technicien;
            Niveau_intervention = niveau_intervention;
            Formation = formation;
            Competence = competence;
            Id_region = id_region;
        }
    }
}
