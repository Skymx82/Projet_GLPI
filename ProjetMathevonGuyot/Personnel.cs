using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetMathevonGuyot
{
    internal class Personnel
    {
        private int id_personnel;
        private string nom;
        private string prenom;
        private string matricule;
        private DateTime date_embauche;
        private string mot_de_passe;
        private int id_fonction;

        public Personnel(int id_personnel, string nom, string prenom, string matricule, DateTime date_embauche, string mot_de_passe, int id_fonction)
        {
            this.Id_personnel = id_personnel;
            this.Nom = nom;
            this.Prenom = prenom;
            this.Matricule = matricule;
            this.Date_embauche = date_embauche;
            this.Mot_de_passe = mot_de_passe;
            this.id_fonction = id_fonction;
        }

        public int Id_personnel { get => id_personnel; set => id_personnel = value; }
        public string Nom { get => nom; set => nom = value; }
        public string Prenom { get => prenom; set => prenom = value; }
        public string Matricule { get => matricule; set => matricule = value; }
        public DateTime Date_embauche { get => date_embauche; set => date_embauche = value; }
        public string Mot_de_passe { get => mot_de_passe; set => mot_de_passe = value; }
        public int Id_fonction { get => id_fonction; set => id_fonction = value; }
    }
}
