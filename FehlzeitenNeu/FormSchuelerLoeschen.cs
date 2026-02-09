using FehlzeitenNeu.Klassen;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace FehlzeitenNeu
{
    public partial class FormSchuelerLoeschen : Form
    {
        private List<Schüler> schuelerListe;

        // Einfaches Passwort (bewusst ohne Hash)
        private const string PASSWORT = "bereichsleiter";

        public FormSchuelerLoeschen(List<Schüler> liste)
        {
            InitializeComponent();
            schuelerListe = liste;

            cbSchueler.DataSource = null;
            cbSchueler.DataSource = schuelerListe;
        }


        // ==========================
        // FORM LOAD
        // ==========================
        private void FormSchuelerLoeschen_Load(object sender, EventArgs e)
        {
            cbSchueler.DataSource = null;
            cbSchueler.DataSource = schuelerListe;
        }

        // ==========================
        // SCHÜLER LÖSCHEN
        // ==========================


        

    }
}
