using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetMathevonGuyot
{
    internal class AffectationRegion
    {
        private int id_personnel;
        private int id_region;
        private DateTime date_debut;
        private DateTime date_fin;

        public int Id_personnel { get => id_personnel; set => id_personnel = value; }
        public int Id_region { get => id_region; set => id_region = value; }
        public DateTime Date_debut { get => date_debut; set => date_debut = value; }
        public DateTime Date_fin { get => date_fin; set => date_fin = value; }

        public AffectationRegion(int id_personnel, int id_region, DateTime date_debut, DateTime date_fin)
        {
            Id_personnel = id_personnel;
            Id_region = id_region;
            Date_debut = date_debut;
            Date_fin = date_fin;
        }
    }
}
