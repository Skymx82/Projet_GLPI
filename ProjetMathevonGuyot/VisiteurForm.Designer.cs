namespace ProjetMathevonGuyot
{
    partial class VisiteurForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.comboBoxMateriel = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxDesc = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.comboBoxNivUrgence = new System.Windows.Forms.ComboBox();
            this.buttonAjtIncident = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.comboBoxIncident = new System.Windows.Forms.ComboBox();
            this.buttonAffEtat = new System.Windows.Forms.Button();
            this.listBoxEtat = new System.Windows.Forms.ListBox();
            this.label7 = new System.Windows.Forms.Label();
            this.buttonConsulter = new System.Windows.Forms.Button();
            this.listBoxConsMate = new System.Windows.Forms.ListBox();
            this.label9 = new System.Windows.Forms.Label();
            this.comboBoxTypePc = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(165, 61);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(204, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Déclarer un incident";
            // 
            // comboBoxMateriel
            // 
            this.comboBoxMateriel.FormattingEnabled = true;
            this.comboBoxMateriel.Location = new System.Drawing.Point(260, 116);
            this.comboBoxMateriel.Name = "comboBoxMateriel";
            this.comboBoxMateriel.Size = new System.Drawing.Size(227, 33);
            this.comboBoxMateriel.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(128, 124);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "Materiel :";
            // 
            // textBoxDesc
            // 
            this.textBoxDesc.Location = new System.Drawing.Point(260, 191);
            this.textBoxDesc.Name = "textBoxDesc";
            this.textBoxDesc.Size = new System.Drawing.Size(227, 31);
            this.textBoxDesc.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(97, 191);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(132, 25);
            this.label3.TabIndex = 4;
            this.label3.Text = "Description :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(33, 254);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(192, 25);
            this.label4.TabIndex = 5;
            this.label4.Text = "Niveau d’urgence :";
            // 
            // comboBoxNivUrgence
            // 
            this.comboBoxNivUrgence.FormattingEnabled = true;
            this.comboBoxNivUrgence.Location = new System.Drawing.Point(260, 254);
            this.comboBoxNivUrgence.Name = "comboBoxNivUrgence";
            this.comboBoxNivUrgence.Size = new System.Drawing.Size(227, 33);
            this.comboBoxNivUrgence.TabIndex = 6;
            // 
            // buttonAjtIncident
            // 
            this.buttonAjtIncident.Location = new System.Drawing.Point(133, 371);
            this.buttonAjtIncident.Name = "buttonAjtIncident";
            this.buttonAjtIncident.Size = new System.Drawing.Size(266, 63);
            this.buttonAjtIncident.TabIndex = 7;
            this.buttonAjtIncident.Text = "Ajouter un Incident";
            this.buttonAjtIncident.UseVisualStyleBackColor = true;
            this.buttonAjtIncident.Click += new System.EventHandler(this.buttonAjtIncident_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(1254, 59);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(355, 25);
            this.label5.TabIndex = 8;
            this.label5.Text = "Suivi de l’avancement des incidents";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(1290, 117);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(110, 25);
            this.label6.TabIndex = 9;
            this.label6.Text = "Incidents :";
            // 
            // comboBoxIncident
            // 
            this.comboBoxIncident.FormattingEnabled = true;
            this.comboBoxIncident.Location = new System.Drawing.Point(1431, 114);
            this.comboBoxIncident.Name = "comboBoxIncident";
            this.comboBoxIncident.Size = new System.Drawing.Size(227, 33);
            this.comboBoxIncident.TabIndex = 10;
            // 
            // buttonAffEtat
            // 
            this.buttonAffEtat.Location = new System.Drawing.Point(1328, 172);
            this.buttonAffEtat.Name = "buttonAffEtat";
            this.buttonAffEtat.Size = new System.Drawing.Size(266, 63);
            this.buttonAffEtat.TabIndex = 11;
            this.buttonAffEtat.Text = "Afficher l\'état";
            this.buttonAffEtat.UseVisualStyleBackColor = true;
            this.buttonAffEtat.Click += new System.EventHandler(this.buttonAffEtat_Click);
            // 
            // listBoxEtat
            // 
            this.listBoxEtat.FormattingEnabled = true;
            this.listBoxEtat.ItemHeight = 25;
            this.listBoxEtat.Location = new System.Drawing.Point(1259, 263);
            this.listBoxEtat.Name = "listBoxEtat";
            this.listBoxEtat.Size = new System.Drawing.Size(399, 179);
            this.listBoxEtat.TabIndex = 12;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(700, 66);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(322, 25);
            this.label7.TabIndex = 13;
            this.label7.Text = "Consultation du matériel attribué";
            // 
            // buttonConsulter
            // 
            this.buttonConsulter.Location = new System.Drawing.Point(723, 124);
            this.buttonConsulter.Name = "buttonConsulter";
            this.buttonConsulter.Size = new System.Drawing.Size(266, 63);
            this.buttonConsulter.TabIndex = 16;
            this.buttonConsulter.Text = "Consulter";
            this.buttonConsulter.UseVisualStyleBackColor = true;
            this.buttonConsulter.Click += new System.EventHandler(this.buttonConsulter_Click);
            // 
            // listBoxConsMate
            // 
            this.listBoxConsMate.FormattingEnabled = true;
            this.listBoxConsMate.ItemHeight = 25;
            this.listBoxConsMate.Location = new System.Drawing.Point(683, 223);
            this.listBoxConsMate.Name = "listBoxConsMate";
            this.listBoxConsMate.Size = new System.Drawing.Size(370, 229);
            this.listBoxConsMate.TabIndex = 17;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(124, 321);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(101, 25);
            this.label9.TabIndex = 18;
            this.label9.Text = "Type pc :";
            // 
            // comboBoxTypePc
            // 
            this.comboBoxTypePc.FormattingEnabled = true;
            this.comboBoxTypePc.Location = new System.Drawing.Point(260, 318);
            this.comboBoxTypePc.Name = "comboBoxTypePc";
            this.comboBoxTypePc.Size = new System.Drawing.Size(227, 33);
            this.comboBoxTypePc.TabIndex = 19;
            // 
            // VisiteurForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1753, 592);
            this.Controls.Add(this.comboBoxTypePc);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.listBoxConsMate);
            this.Controls.Add(this.buttonConsulter);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.listBoxEtat);
            this.Controls.Add(this.buttonAffEtat);
            this.Controls.Add(this.comboBoxIncident);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.buttonAjtIncident);
            this.Controls.Add(this.comboBoxNivUrgence);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBoxDesc);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.comboBoxMateriel);
            this.Controls.Add(this.label1);
            this.Name = "VisiteurForm";
            this.Text = "VisiteurForm";
            this.Load += new System.EventHandler(this.VisiteurForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBoxMateriel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxDesc;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboBoxNivUrgence;
        private System.Windows.Forms.Button buttonAjtIncident;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox comboBoxIncident;
        private System.Windows.Forms.Button buttonAffEtat;
        private System.Windows.Forms.ListBox listBoxEtat;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button buttonConsulter;
        private System.Windows.Forms.ListBox listBoxConsMate;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox comboBoxTypePc;
    }
}