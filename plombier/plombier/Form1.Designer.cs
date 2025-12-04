using static System.Net.Mime.MediaTypeNames;
using System.Data.SQLite;
using System.Security.Cryptography.Xml;
using System.Windows.Forms;

namespace plombier
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblClient = new Label();
            txtClient = new TextBox();
            btnAjouterClient = new Button();
            lstClients = new ListBox();
            cmbClients = new ComboBox();
            cmbTypeIntervention = new ComboBox();
            btnPlanifierIntervention = new Button();
            lstInterventions = new ListBox();
            btnRealisee = new Button();
            lblSelectClient = new Label();
            lblSelectIntervention = new Label();
            grpGestion = new GroupBox();
            grpPlan = new GroupBox();
            SuspendLayout();
            // 
            // lblClient
            // 
            lblClient.AutoSize = true;
            lblClient.Location = new Point(12, 55);
            lblClient.Name = "lblClient";
            lblClient.Size = new Size(83, 15);
            lblClient.TabIndex = 0;
            lblClient.Text = "Nom du client";
            lblClient.Click += lblClient_Click;
            // 
            // txtClient
            // 
            txtClient.Location = new Point(101, 52);
            txtClient.Name = "txtClient";
            txtClient.Size = new Size(207, 23);
            txtClient.TabIndex = 1;
            txtClient.TextChanged += txtClient_TextChanged;
            // 
            // btnAjouterClient
            // 
            btnAjouterClient.BackColor = Color.RosyBrown;
            btnAjouterClient.Location = new Point(314, 41);
            btnAjouterClient.Name = "btnAjouterClient";
            btnAjouterClient.Size = new Size(27, 42);
            btnAjouterClient.TabIndex = 2;
            btnAjouterClient.Text = "+";
            btnAjouterClient.UseVisualStyleBackColor = false;
            btnAjouterClient.Click += btnAjouterClient_Click;
            // 
            // lstClients
            // 
            lstClients.FormattingEnabled = true;
            lstClients.ItemHeight = 15;
            lstClients.Location = new Point(12, 98);
            lstClients.Name = "lstClients";
            lstClients.Size = new Size(329, 289);
            lstClients.TabIndex = 3;
            lstClients.SelectedIndexChanged += lstClients_SelectedIndexChanged;
            // 
            // cmbClients
            // 
            cmbClients.FormattingEnabled = true;
            cmbClients.Location = new Point(426, 60);
            cmbClients.Name = "cmbClients";
            cmbClients.Size = new Size(285, 23);
            cmbClients.TabIndex = 4;
            cmbClients.SelectedIndexChanged += cmbClients_SelectedIndexChanged;
            // 
            // cmbTypeIntervention
            // 
            cmbTypeIntervention.FormattingEnabled = true;
            cmbTypeIntervention.Location = new Point(426, 109);
            cmbTypeIntervention.Name = "cmbTypeIntervention";
            cmbTypeIntervention.Size = new Size(285, 23);
            cmbTypeIntervention.TabIndex = 5;
            cmbTypeIntervention.SelectedIndexChanged += cmbTypeIntervention_SelectedIndexChanged;
            // 
            // btnPlanifierIntervention
            // 
            btnPlanifierIntervention.BackColor = Color.RosyBrown;
            btnPlanifierIntervention.Location = new Point(441, 147);
            btnPlanifierIntervention.Name = "btnPlanifierIntervention";
            btnPlanifierIntervention.Size = new Size(259, 23);
            btnPlanifierIntervention.TabIndex = 6;
            btnPlanifierIntervention.Text = "Ajouter l'intervention";
            btnPlanifierIntervention.UseVisualStyleBackColor = false;
            btnPlanifierIntervention.Click += btnPlanifierIntervention_Click;
            // 
            // lstInterventions
            // 
            lstInterventions.FormattingEnabled = true;
            lstInterventions.ItemHeight = 15;
            lstInterventions.Location = new Point(409, 190);
            lstInterventions.Name = "lstInterventions";
            lstInterventions.Size = new Size(379, 199);
            lstInterventions.TabIndex = 7;
            lstInterventions.SelectedIndexChanged += lstInterventions_SelectedIndexChanged;
            // 
            // btnRealisee
            // 
            btnRealisee.BackColor = Color.Red;
            btnRealisee.ForeColor = SystemColors.HighlightText;
            btnRealisee.Location = new Point(426, 415);
            btnRealisee.Name = "btnRealisee";
            btnRealisee.Size = new Size(342, 23);
            btnRealisee.TabIndex = 8;
            btnRealisee.Text = "Supprimer";
            btnRealisee.UseVisualStyleBackColor = false;
            btnRealisee.Click += btnRealisee_Click;
            // 
            // lblSelectClient
            // 
            lblSelectClient.AutoSize = true;
            lblSelectClient.Location = new Point(426, 41);
            lblSelectClient.Name = "lblSelectClient";
            lblSelectClient.Size = new Size(116, 15);
            lblSelectClient.TabIndex = 9;
            lblSelectClient.Text = "Selectionner le client";
            lblSelectClient.Click += lblSelectClient_Click;
            // 
            // lblSelectIntervention
            // 
            lblSelectIntervention.AutoSize = true;
            lblSelectIntervention.Location = new Point(426, 91);
            lblSelectIntervention.Name = "lblSelectIntervention";
            lblSelectIntervention.Size = new Size(145, 15);
            lblSelectIntervention.TabIndex = 10;
            lblSelectIntervention.Text = "Selectionner l'intervention";
            lblSelectIntervention.Click += lblSelectIntervention_Click;
            // 
            // grpGestion
            // 
            grpGestion.Location = new Point(-3, 12);
            grpGestion.Name = "grpGestion";
            grpGestion.Size = new Size(378, 437);
            grpGestion.TabIndex = 11;
            grpGestion.TabStop = false;
            grpGestion.Text = "Gestion Clients";
            grpGestion.Enter += grpGestion_Enter;
            // 
            // grpPlan
            // 
            grpPlan.Location = new Point(396, 12);
            grpPlan.Name = "grpPlan";
            grpPlan.Size = new Size(405, 437);
            grpPlan.TabIndex = 0;
            grpPlan.TabStop = false;
            grpPlan.Text = "Plannification des interventions";
            grpPlan.Enter += grpPlan_Enter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblSelectIntervention);
            Controls.Add(lblSelectClient);
            Controls.Add(btnRealisee);
            Controls.Add(lstInterventions);
            Controls.Add(btnPlanifierIntervention);
            Controls.Add(cmbTypeIntervention);
            Controls.Add(cmbClients);
            Controls.Add(lstClients);
            Controls.Add(btnAjouterClient);
            Controls.Add(txtClient);
            Controls.Add(lblClient);
            Controls.Add(grpGestion);
            Controls.Add(grpPlan);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblClient;
        private TextBox txtClient;
        private Button btnAjouterClient;
        private ListBox lstClients;
        private ComboBox cmbClients;
        private ComboBox cmbTypeIntervention;
        private Button btnPlanifierIntervention;
        private ListBox lstInterventions;
        private Button btnRealisee;
        private Label lblSelectClient;
        private Label lblSelectIntervention;
        private GroupBox grpGestion;
        private GroupBox grpPlan;
    }
}


