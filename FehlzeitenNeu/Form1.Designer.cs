using System;
using System.Windows.Forms;

namespace Fehlzeiten
{
    partial class Form1
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.cbBereichsleiter = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnSchuelerLoeschen = new System.Windows.Forms.Button();
            this.btnSchülerAnlegen = new System.Windows.Forms.Button();
            this.chkBuskarte = new System.Windows.Forms.CheckBox();
            this.txtAnfahrtKM = new System.Windows.Forms.TextBox();
            this.txtGeburtsdatum = new System.Windows.Forms.TextBox();
            this.txtVorname = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnFehlzeitEintragen = new System.Windows.Forms.Button();
            this.chkEntschuldigt = new System.Windows.Forms.CheckBox();
            this.txtAnzahl = new System.Windows.Forms.TextBox();
            this.txtDatum = new System.Windows.Forms.TextBox();
            this.cbSchüler = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.rtbAusgabe = new System.Windows.Forms.RichTextBox();
            this.btnBeenden = new System.Windows.Forms.Button();
            this.btnSchülerdatensichern = new System.Windows.Forms.Button();
            this.btnSchülerdatenladen = new System.Windows.Forms.Button();
            this.btnFehlzeitenAusgeben = new System.Windows.Forms.Button();
            this.cbSchülerAusgabe = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 27);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(263, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Name des Bereichsleiters:";
            // 
            // cbBereichsleiter
            // 
            this.cbBereichsleiter.FormattingEnabled = true;
            this.cbBereichsleiter.Location = new System.Drawing.Point(284, 27);
            this.cbBereichsleiter.Margin = new System.Windows.Forms.Padding(4);
            this.cbBereichsleiter.Name = "cbBereichsleiter";
            this.cbBereichsleiter.Size = new System.Drawing.Size(175, 33);
            this.cbBereichsleiter.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnSchuelerLoeschen);
            this.groupBox1.Controls.Add(this.btnSchülerAnlegen);
            this.groupBox1.Controls.Add(this.chkBuskarte);
            this.groupBox1.Controls.Add(this.txtAnfahrtKM);
            this.groupBox1.Controls.Add(this.txtGeburtsdatum);
            this.groupBox1.Controls.Add(this.txtVorname);
            this.groupBox1.Controls.Add(this.txtName);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(18, 92);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(441, 240);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Schüler Verwalten";
            // 
            // btnSchuelerLoeschen
            // 
            this.btnSchuelerLoeschen.AutoSize = true;
            this.btnSchuelerLoeschen.Location = new System.Drawing.Point(215, 194);
            this.btnSchuelerLoeschen.Name = "btnSchuelerLoeschen";
            this.btnSchuelerLoeschen.Size = new System.Drawing.Size(186, 35);
            this.btnSchuelerLoeschen.TabIndex = 11;
            this.btnSchuelerLoeschen.Text = "Schüler Löschen";
            this.btnSchuelerLoeschen.UseVisualStyleBackColor = true;
            this.btnSchuelerLoeschen.Click += new System.EventHandler(this.btnSchuelerLoeschen_Click);
            // 
            // btnSchülerAnlegen
            // 
            this.btnSchülerAnlegen.AutoSize = true;
            this.btnSchülerAnlegen.Location = new System.Drawing.Point(12, 194);
            this.btnSchülerAnlegen.Margin = new System.Windows.Forms.Padding(4);
            this.btnSchülerAnlegen.Name = "btnSchülerAnlegen";
            this.btnSchülerAnlegen.Size = new System.Drawing.Size(196, 35);
            this.btnSchülerAnlegen.TabIndex = 0;
            this.btnSchülerAnlegen.Text = "Schüler Anlegen";
            this.btnSchülerAnlegen.Click += new System.EventHandler(this.btnSchülerAnlegen_Click);
            // 
            // chkBuskarte
            // 
            this.chkBuskarte.AutoSize = true;
            this.chkBuskarte.Location = new System.Drawing.Point(288, 148);
            this.chkBuskarte.Margin = new System.Windows.Forms.Padding(4);
            this.chkBuskarte.Name = "chkBuskarte";
            this.chkBuskarte.Size = new System.Drawing.Size(28, 27);
            this.chkBuskarte.TabIndex = 10;
            this.chkBuskarte.UseVisualStyleBackColor = true;
            // 
            // txtAnfahrtKM
            // 
            this.txtAnfahrtKM.Location = new System.Drawing.Point(100, 148);
            this.txtAnfahrtKM.Margin = new System.Windows.Forms.Padding(4);
            this.txtAnfahrtKM.Name = "txtAnfahrtKM";
            this.txtAnfahrtKM.Size = new System.Drawing.Size(60, 31);
            this.txtAnfahrtKM.TabIndex = 9;
            // 
            // txtGeburtsdatum
            // 
            this.txtGeburtsdatum.Location = new System.Drawing.Point(174, 106);
            this.txtGeburtsdatum.Margin = new System.Windows.Forms.Padding(4);
            this.txtGeburtsdatum.Name = "txtGeburtsdatum";
            this.txtGeburtsdatum.Size = new System.Drawing.Size(193, 31);
            this.txtGeburtsdatum.TabIndex = 8;
            this.txtGeburtsdatum.TextChanged += new System.EventHandler(this.txtGeburtsdatum_TextChanged);
            // 
            // txtVorname
            // 
            this.txtVorname.Location = new System.Drawing.Point(174, 69);
            this.txtVorname.Margin = new System.Windows.Forms.Padding(4);
            this.txtVorname.Name = "txtVorname";
            this.txtVorname.Size = new System.Drawing.Size(193, 31);
            this.txtVorname.TabIndex = 7;
            this.txtVorname.TextChanged += new System.EventHandler(this.txtVorname_TextChanged);
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(174, 31);
            this.txtName.Margin = new System.Windows.Forms.Padding(4);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(193, 31);
            this.txtName.TabIndex = 6;
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(178, 148);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(103, 25);
            this.label6.TabIndex = 4;
            this.label6.Text = "Buskarte:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 148);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(87, 25);
            this.label5.TabIndex = 3;
            this.label5.Text = "Anfahrt:";
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(8, 112);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(160, 23);
            this.label4.TabIndex = 5;
            this.label4.Text = "Geburtsdatum:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 67);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 25);
            this.label3.TabIndex = 1;
            this.label3.Text = "Vorname:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 31);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "Name:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnFehlzeitEintragen);
            this.groupBox2.Controls.Add(this.chkEntschuldigt);
            this.groupBox2.Controls.Add(this.txtAnzahl);
            this.groupBox2.Controls.Add(this.txtDatum);
            this.groupBox2.Controls.Add(this.cbSchüler);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Location = new System.Drawing.Point(516, 92);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(426, 240);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Fehlzeiten Verwalten";
            // 
            // btnFehlzeitEintragen
            // 
            this.btnFehlzeitEintragen.AutoSize = true;
            this.btnFehlzeitEintragen.Location = new System.Drawing.Point(12, 194);
            this.btnFehlzeitEintragen.Margin = new System.Windows.Forms.Padding(4);
            this.btnFehlzeitEintragen.Name = "btnFehlzeitEintragen";
            this.btnFehlzeitEintragen.Size = new System.Drawing.Size(196, 38);
            this.btnFehlzeitEintragen.TabIndex = 7;
            this.btnFehlzeitEintragen.Text = "Fehlzeit Eintragen";
            this.btnFehlzeitEintragen.UseVisualStyleBackColor = true;
            this.btnFehlzeitEintragen.Click += new System.EventHandler(this.btnFehlzeitEintragen_Click_1);
            // 
            // chkEntschuldigt
            // 
            this.chkEntschuldigt.AutoSize = true;
            this.chkEntschuldigt.Location = new System.Drawing.Point(100, 165);
            this.chkEntschuldigt.Margin = new System.Windows.Forms.Padding(4);
            this.chkEntschuldigt.Name = "chkEntschuldigt";
            this.chkEntschuldigt.Size = new System.Drawing.Size(162, 29);
            this.chkEntschuldigt.TabIndex = 6;
            this.chkEntschuldigt.Text = "Entschuldigt";
            this.chkEntschuldigt.UseVisualStyleBackColor = true;
            // 
            // txtAnzahl
            // 
            this.txtAnzahl.Location = new System.Drawing.Point(100, 112);
            this.txtAnzahl.Margin = new System.Windows.Forms.Padding(4);
            this.txtAnzahl.Name = "txtAnzahl";
            this.txtAnzahl.Size = new System.Drawing.Size(162, 31);
            this.txtAnzahl.TabIndex = 5;
            // 
            // txtDatum
            // 
            this.txtDatum.Location = new System.Drawing.Point(100, 71);
            this.txtDatum.Margin = new System.Windows.Forms.Padding(4);
            this.txtDatum.Name = "txtDatum";
            this.txtDatum.Size = new System.Drawing.Size(162, 31);
            this.txtDatum.TabIndex = 4;
            // 
            // cbSchüler
            // 
            this.cbSchüler.FormattingEnabled = true;
            this.cbSchüler.Location = new System.Drawing.Point(100, 31);
            this.cbSchüler.Margin = new System.Windows.Forms.Padding(4);
            this.cbSchüler.Name = "cbSchüler";
            this.cbSchüler.Size = new System.Drawing.Size(162, 33);
            this.cbSchüler.TabIndex = 3;
            this.cbSchüler.SelectedIndexChanged += new System.EventHandler(this.cbSchüler_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(8, 106);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(78, 25);
            this.label9.TabIndex = 2;
            this.label9.Text = "Anzahl";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(8, 69);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(74, 25);
            this.label8.TabIndex = 1;
            this.label8.Text = "Datum";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(8, 31);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(85, 25);
            this.label7.TabIndex = 0;
            this.label7.Text = "Schüler";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.rtbAusgabe);
            this.groupBox3.Controls.Add(this.btnBeenden);
            this.groupBox3.Controls.Add(this.btnSchülerdatensichern);
            this.groupBox3.Controls.Add(this.btnSchülerdatenladen);
            this.groupBox3.Controls.Add(this.btnFehlzeitenAusgeben);
            this.groupBox3.Controls.Add(this.cbSchülerAusgabe);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Location = new System.Drawing.Point(18, 388);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox3.Size = new System.Drawing.Size(924, 469);
            this.groupBox3.TabIndex = 4;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = " Fehlzeiten ausgeben";
            // 
            // rtbAusgabe
            // 
            this.rtbAusgabe.Location = new System.Drawing.Point(16, 104);
            this.rtbAusgabe.Margin = new System.Windows.Forms.Padding(4);
            this.rtbAusgabe.Name = "rtbAusgabe";
            this.rtbAusgabe.Size = new System.Drawing.Size(886, 279);
            this.rtbAusgabe.TabIndex = 7;
            this.rtbAusgabe.Text = "";
            // 
            // btnBeenden
            // 
            this.btnBeenden.AutoSize = true;
            this.btnBeenden.Location = new System.Drawing.Point(794, 407);
            this.btnBeenden.Margin = new System.Windows.Forms.Padding(4);
            this.btnBeenden.Name = "btnBeenden";
            this.btnBeenden.Size = new System.Drawing.Size(108, 35);
            this.btnBeenden.TabIndex = 6;
            this.btnBeenden.Text = "Beenden";
            this.btnBeenden.UseVisualStyleBackColor = true;
            this.btnBeenden.Click += new System.EventHandler(this.btnBeenden_Click_1);
            // 
            // btnSchülerdatensichern
            // 
            this.btnSchülerdatensichern.AutoSize = true;
            this.btnSchülerdatensichern.Location = new System.Drawing.Point(216, 410);
            this.btnSchülerdatensichern.Margin = new System.Windows.Forms.Padding(4);
            this.btnSchülerdatensichern.Name = "btnSchülerdatensichern";
            this.btnSchülerdatensichern.Size = new System.Drawing.Size(225, 35);
            this.btnSchülerdatensichern.TabIndex = 5;
            this.btnSchülerdatensichern.Text = "Schülerdaten sichern";
            this.btnSchülerdatensichern.UseVisualStyleBackColor = true;
            this.btnSchülerdatensichern.Click += new System.EventHandler(this.btnSchülerdatensichern_Click_1);
            // 
            // btnSchülerdatenladen
            // 
            this.btnSchülerdatenladen.AutoSize = true;
            this.btnSchülerdatenladen.Location = new System.Drawing.Point(0, 410);
            this.btnSchülerdatenladen.Margin = new System.Windows.Forms.Padding(4);
            this.btnSchülerdatenladen.Name = "btnSchülerdatenladen";
            this.btnSchülerdatenladen.Size = new System.Drawing.Size(208, 35);
            this.btnSchülerdatenladen.TabIndex = 4;
            this.btnSchülerdatenladen.Text = "Schülerdaten laden";
            this.btnSchülerdatenladen.UseVisualStyleBackColor = true;
            this.btnSchülerdatenladen.Click += new System.EventHandler(this.btnSchülerdatenladen_Click_1);
            // 
            // btnFehlzeitenAusgeben
            // 
            this.btnFehlzeitenAusgeben.Location = new System.Drawing.Point(324, 50);
            this.btnFehlzeitenAusgeben.Margin = new System.Windows.Forms.Padding(4);
            this.btnFehlzeitenAusgeben.Name = "btnFehlzeitenAusgeben";
            this.btnFehlzeitenAusgeben.Size = new System.Drawing.Size(230, 50);
            this.btnFehlzeitenAusgeben.TabIndex = 3;
            this.btnFehlzeitenAusgeben.Text = "Fehlzeiten ausgeben";
            this.btnFehlzeitenAusgeben.UseVisualStyleBackColor = true;
            this.btnFehlzeitenAusgeben.Click += new System.EventHandler(this.btnFehlzeitenAusgeben_Click_1);
            // 
            // cbSchülerAusgabe
            // 
            this.cbSchülerAusgabe.FormattingEnabled = true;
            this.cbSchülerAusgabe.Location = new System.Drawing.Point(100, 58);
            this.cbSchülerAusgabe.Margin = new System.Windows.Forms.Padding(4);
            this.cbSchülerAusgabe.Name = "cbSchülerAusgabe";
            this.cbSchülerAusgabe.Size = new System.Drawing.Size(196, 33);
            this.cbSchülerAusgabe.TabIndex = 1;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(12, 58);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(85, 25);
            this.label10.TabIndex = 0;
            this.label10.Text = "Schüler";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1125, 870);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.cbBereichsleiter);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Fehlzeitenverwaltung";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtVorname_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtGeburtsdatum_TextChanged(object sender, EventArgs e)
        {
            
        }
        private void txtAnzahl_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }


        private void txtAnfahrtKM_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtAnfahrtKM.Text, out int km))
            {
                chkBuskarte.Visible = false;
                chkBuskarte.Checked = false;
                return;
            }

            if (km >= 5)
            {
                chkBuskarte.Visible = true;
                chkBuskarte.Checked = true;
            }
            else
            {
                chkBuskarte.Visible = false;
                chkBuskarte.Checked = false;
            }
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbBereichsleiter;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtGeburtsdatum;
        private System.Windows.Forms.TextBox txtVorname;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.CheckBox chkBuskarte;
        private System.Windows.Forms.TextBox txtAnfahrtKM;
        private System.Windows.Forms.Button btnSchülerAnlegen;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtAnzahl;
        private System.Windows.Forms.TextBox txtDatum;
        private System.Windows.Forms.ComboBox cbSchüler;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.CheckBox chkEntschuldigt;
        private System.Windows.Forms.Button btnFehlzeitEintragen;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ComboBox cbSchülerAusgabe;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnBeenden;
        private System.Windows.Forms.Button btnSchülerdatensichern;
        private System.Windows.Forms.Button btnSchülerdatenladen;
        private System.Windows.Forms.Button btnFehlzeitenAusgeben;
        private System.Windows.Forms.RichTextBox rtbAusgabe;
        private System.Windows.Forms.Button btnSchuelerLoeschen;
    }
}

