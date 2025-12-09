using System;
using System.Collections.Generic;

namespace ProjetMathevonGuyot
{
    internal class EtatIncident
    {
        public int Id_etat { get; set; }
        public string Libelle { get; set; }

        // Constructeur
        public EtatIncident(int id, string libelle)
        {
            Id_etat = id;
            Libelle = libelle;
        }

        // Liste statique des états
        public static readonly List<EtatIncident> Etats = new List<EtatIncident>()
        {
            new EtatIncident(1, "Enregistrée"),
            new EtatIncident(2, "En cours de traitement"),
            new EtatIncident(3, "Résolue")
        };
    }
}
