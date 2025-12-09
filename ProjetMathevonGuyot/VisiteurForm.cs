using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetMathevonGuyot
{
    public partial class VisiteurForm : Form
    {
        private int idUtilisateur;
        private List<Incident> ListIncident = new List<Incident>();
        private List<Materiel> ListMateriel = new List<Materiel>();
        
        public VisiteurForm(int id)
        {
            InitializeComponent();
            idUtilisateur = id;
        }

        private void VisiteurForm_Load(object sender, EventArgs e)
        {

            ListMateriel = DatabaseConnection.GetAllMateriel();  
            ListIncident = DatabaseConnection.GetAllIncident();

            comboBoxMateriel.Items.Clear();
            comboBoxMateriel.DataSource = ListMateriel;
            comboBoxMateriel.DisplayMember = "Ref_materiel";
            comboBoxMateriel.ValueMember = "Id_materiel";

            comboBoxIncident.Items.Clear();
            comboBoxIncident.DataSource = ListIncident;
            comboBoxIncident.DisplayMember = "objet_incident";
            comboBoxIncident.ValueMember = "Id_incident";

            comboBoxNivUrgence.Items.Clear();
            comboBoxNivUrgence.DataSource = NivUrgence.Liste;
            comboBoxNivUrgence.DisplayMember = "libelle";
            comboBoxNivUrgence.ValueMember = "id";

            comboBoxTypePc.Items.Clear();
            comboBoxTypePc.DataSource = TypePc.Liste;
            comboBoxTypePc.DisplayMember = "libelle";
            comboBoxTypePc.ValueMember = "id_type";


        }

        private void buttonAjtIncident_Click(object sender, EventArgs e)
        {

            int newId = ListIncident.Count > 0 ? ListIncident.Max(i => i.Id_incident) + 1 : 1;
           
            Incident unIncident = new Incident(newId, textBoxDesc.Text, (int)comboBoxNivUrgence.SelectedValue, DateTime.Now, idUtilisateur, (int)comboBoxMateriel.SelectedValue, 1, (int)comboBoxTypePc.SelectedValue, null);
            DatabaseConnection.AjouterIncident(unIncident);
        }

        private void buttonConsulter_Click(object sender, EventArgs e)
        {
            List<Materiel> mesMateriels = Materiel.FilterByPersonnelId(ListMateriel, idUtilisateur);
            listBoxConsMate.Items.Clear();
            foreach (Materiel mat in mesMateriels)
            {
                listBoxConsMate.Items.Add("Référence : " + mat.Ref_materiel + ", Processeur : " + mat.Processeur + ", Mémoire : " + mat.Memoir + ", Disque Dur : " + mat.Disque_dur + ", Date d'achat : " + mat.Date_achat.ToShortDateString() + ", Garantie : " + mat.Garantie.ToShortDateString() + ", Fournisseur : " + mat.Fournisseur);
            }

        }

        private void buttonAffEtat_Click(object sender, EventArgs e)
        {
            int rang = comboBoxIncident.SelectedIndex;

            listBoxEtat.Items.Add("Etat de l'incident : " + ListIncident[rang].Etat);
        }
    }
}
