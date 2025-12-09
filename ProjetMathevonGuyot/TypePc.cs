using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetMathevonGuyot
{
    internal class TypePc
    {
        public int Id_type { get; set; }
        public string Libelle { get; set; }

        public TypePc(int id_type, string libelle)
        {
            Id_type = id_type;
            Libelle = libelle;
        }
        public static readonly List<TypePc> Liste = new List<TypePc>()
        {
            new TypePc(1, "Bureau"),
            new TypePc(2, "Portable")
        };
    }
}
