using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetMathevonGuyot
{
    internal class NivUrgence
    {
        public int Id { get; set; }
        public string Libelle { get; set; }

        // Constructeur
        public NivUrgence(int id, string libelle)
        {
            Id = id;
            Libelle = libelle;
        }

        // Liste statique des niveaux d'urgence
        public static readonly List<NivUrgence> Liste = new List<NivUrgence>()
        {
            new NivUrgence(1, "Faible"),
            new NivUrgence(2, "Moyen"),
            new NivUrgence(3, "Élevé")
        };
    }

}
