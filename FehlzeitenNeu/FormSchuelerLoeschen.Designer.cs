using FehlzeitenNeu.Klassen;
using System;
using System.Windows.Forms;

namespace FehlzeitenNeu
{
    partial class FormSchuelerLoeschen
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
            this.cbSchueler = new System.Windows.Forms.ComboBox();
            this.txtPasswort = new System.Windows.Forms.TextBox();
            this.btnLoeschen = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // cbSchueler
            // 
            this.cbSchueler.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSchueler.FormattingEnabled = true;
            this.cbSchueler.Location = new System.Drawing.Point(293, 83);
            this.cbSchueler.Name = "cbSchueler";
            this.cbSchueler.Size = new System.Drawing.Size(187, 33);
            this.cbSchueler.TabIndex = 0;
            this.cbSchueler.SelectedIndexChanged += new System.EventHandler(this.cbSchueler_SelectedIndexChanged);
            // 
            // txtPasswort
            // 
            this.txtPasswort.Location = new System.Drawing.Point(293, 124);
            this.txtPasswort.Name = "txtPasswort";
            this.txtPasswort.Size = new System.Drawing.Size(187, 31);
            this.txtPasswort.TabIndex = 1;
            this.txtPasswort.UseSystemPasswordChar = true;
            // 
            // btnLoeschen
            // 
            this.btnLoeschen.AutoSize = true;
            this.btnLoeschen.Location = new System.Drawing.Point(293, 161);
            this.btnLoeschen.Name = "btnLoeschen";
            this.btnLoeschen.Size = new System.Drawing.Size(187, 39);
            this.btnLoeschen.TabIndex = 2;
            this.btnLoeschen.Text = "Schüler Löschen";
            this.btnLoeschen.UseVisualStyleBackColor = true;
            this.btnLoeschen.Click += new System.EventHandler(this.btnLoeschen_Click_2);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(85, 86);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(202, 25);
            this.label1.TabIndex = 3;
            this.label1.Text = "Schüler Auswählen:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(181, 127);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "Passwort:";
            // 
            // FormSchuelerLoeschen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnLoeschen);
            this.Controls.Add(this.txtPasswort);
            this.Controls.Add(this.cbSchueler);
            this.Name = "FormSchuelerLoeschen";
            this.Text = "FormSchuelerLoeschen";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void btnLoeschen_Click_2(object sender, EventArgs e)
        {
            // Prüfen: Schüler ausgewählt?
            if (cbSchueler.SelectedItem == null)
            {
                MessageBox.Show(
                    "Bitte wählen Sie einen Schüler aus.",
                    "Hinweis",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Passwort prüfen
            if (txtPasswort.Text != "bereichsleiter")
            {
                MessageBox.Show(
                    "Falsches Passwort!",
                    "Zugriff verweigert",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // Schüler löschen
            Schüler s = (Schüler)cbSchueler.SelectedItem;
            schuelerListe.Remove(s);

            MessageBox.Show(
                "Schüler wurde erfolgreich gelöscht.",
                "Erfolg",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // Form1 informieren
            DialogResult = DialogResult.OK;
            Close();
        }

        private void cbSchueler_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        




        #endregion

        private System.Windows.Forms.ComboBox cbSchueler;
        private System.Windows.Forms.TextBox txtPasswort;
        private System.Windows.Forms.Button btnLoeschen;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private Schüler zuLoeschenderSchueler;
    }
}