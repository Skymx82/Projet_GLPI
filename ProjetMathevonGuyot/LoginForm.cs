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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void buttonConexion_Click(object sender, EventArgs e)
        {
            string matricule = textBoxMatricule.Text;
            string mdp = textBoxMotDePasse.Text;
            int idUtilisateur =-1;

            int role = DatabaseConnection.Connexion(matricule, mdp);

            if (role > 0)
            {
                MessageBox.Show("Connexion réussie !");
                idUtilisateur = DatabaseConnection.GetPersonnelId(matricule);
            }

            switch (role)
            {
                case 1:
                    // Visiteur
                    VisiteurForm visiteurForm = new VisiteurForm(idUtilisateur);
                    visiteurForm.Show();
                    this.Hide();
                    break;

                case 2:
                    // Responsable
                    ResponsableForm respForm = new ResponsableForm(idUtilisateur);
                    respForm.Show();
                    this.Hide();
                    break;

                case 3:
                    // Technicien
                    TechnicienForm techForm = new TechnicienForm(idUtilisateur);
                    techForm.Show();
                    this.Hide();
                    break;

                default:
                    MessageBox.Show("Matricule ou mot de passe incorrect !");
                    break;
            }
        }
    }
}
