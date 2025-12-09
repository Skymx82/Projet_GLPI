using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetMathevonGuyot
{
    internal class Materiel
    {
        private int id_materiel;
        private string ref_materiel;
        private string processeur;
        private string memoire;
        private string disque_dur;
        private DateTime date_achat;
        private DateTime garantie;
        private string fournisseur;
        private int id_personnel;

        public int Id_materiel { get => id_materiel; set => id_materiel = value; }
        public string Ref_materiel { get => ref_materiel; set => ref_materiel = value; }
        public string Processeur { get => processeur; set => processeur = value; }
        public string Memoir { get => memoire; set => memoire = value; }
        public string Disque_dur { get => disque_dur; set => disque_dur = value; }
        public DateTime Date_achat { get => date_achat; set => date_achat = value; }
        public DateTime Garantie { get => garantie; set => garantie = value; }
        public string Fournisseur { get => fournisseur; set => fournisseur = value; }
        public int Id_personnel { get => id_personnel; set => id_personnel = value; }

        public Materiel(int id_materiel, string ref_materiel, string processeur, string memoir, string disque_dur, DateTime date_achat, DateTime garantie, string fournisseur, int id_personnel)
        {
            Id_materiel = id_materiel;
            Ref_materiel = ref_materiel;
            Processeur = processeur;
            Memoir = memoir;
            Disque_dur = disque_dur;
            Date_achat = date_achat;
            Garantie = garantie;
            Fournisseur = fournisseur;
            Id_personnel = id_personnel;
        }

        public static List<Materiel> FilterByPersonnelId(List<Materiel> materiels, int idPersonnel)
        {
            return materiels.Where(m => m.Id_personnel == idPersonnel).ToList();
        }

    }
}
