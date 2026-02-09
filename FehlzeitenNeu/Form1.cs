using FehlzeitenNeu;
using FehlzeitenNeu.Klassen;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Fehlzeiten
{
    public partial class Form1 : Form
    {

        private void AktualisiereComboBoxen()
        {
            cbSchüler.Items.Clear();
            cbSchülerAusgabe.Items.Clear();

            foreach (Schüler s in schuelerListe)
            {
                cbSchüler.Items.Add(s);
                cbSchülerAusgabe.Items.Add(s);
            }
        }

        private void SchuelerDatenSpeichern()
        {
            List<string> zeilen = new List<string>();

            foreach (Schüler s in schuelerListe)
            {
                if (s.Fehlzeiten.Count == 0)
                {
                    zeilen.Add(
                        $"{s.Vorname};{s.Name};{s.Geburtsdatum:yyyy-MM-dd};{s.AnfahrtKM};{s.Buskarte};;;;"
                    );
                }
                else
                {
                    foreach (Fehlzeit f in s.Fehlzeiten)
                    {
                        zeilen.Add(
                            $"{s.Vorname};{s.Name};{s.Geburtsdatum:yyyy-MM-dd};{s.AnfahrtKM};{s.Buskarte};" +
                            $"{f.Datum:yyyy-MM-dd};{f.Anzahl};{f.Entschuldigt}"
                        );
                    }
                }
            }

            File.WriteAllLines(csvPfad, zeilen);
        }

        private void SpeichernAutomatisch()
        {
            using (StreamWriter sw = new StreamWriter(csvPfad, false))
            {
                foreach (var s in schuelerListe)
                {
                    string fehlzeiten = string.Join(",",
                        s.Fehlzeiten.Select(f =>
                            $"{f.Datum:yyyy-MM-dd}|{f.Anzahl}|{f.Entschuldigt}"
                        )
                    );

                    sw.WriteLine(
                        $"{s.Name};{s.Vorname};{s.Geburtsdatum:yyyy-MM-dd};{s.AnfahrtKM};{s.Buskarte};{fehlzeiten}"
                    );
                }
            }
        }

        private void LadenAutomatisch()
        {
            if (!File.Exists(csvPfad))
                return;

            schuelerListe.Clear();
            cbSchüler.Items.Clear();
            cbSchülerAusgabe.Items.Clear();

            foreach (string zeile in File.ReadAllLines(csvPfad))
            {
                var teile = zeile.Split(';');

                Schüler s = new Schüler(
                    teile[0],
                    teile[1],
                    DateTime.Parse(teile[2]),
                    int.Parse(teile[3])
                );

                s.Buskarte = bool.Parse(teile[4]);

                if (teile.Length > 5 && !string.IsNullOrWhiteSpace(teile[5]))
                {
                    foreach (string fz in teile[5].Split(','))
                    {
                        string[] f = fz.Split('|');

                        // WICHTIG: Schutz vor kaputten Einträgen
                        if (f.Length != 3)
                            continue;

                        if (DateTime.TryParse(f[0], out DateTime datum) &&
                            int.TryParse(f[1], out int anzahl) &&
                            bool.TryParse(f[2], out bool entschuldigt))
                        {
                            s.Fehlzeiten.Add(new Fehlzeit(datum, anzahl, entschuldigt));
                        }
                    }
                }

                schuelerListe.Add(s);
                cbSchüler.Items.Add(s);
                cbSchülerAusgabe.Items.Add(s);
            }
        }


        List<Rectangle> konfetti = new List<Rectangle>();
        Random rand = new Random();
        Timer konfettiTimer = new Timer();

        private void StartKonfetti()
        {
            konfetti.Clear();
            konfettiTimer.Interval = 30;

            for (int i = 0; i < 120; i++)
            {
                konfetti.Add(new Rectangle(
                    rand.Next(0, Width),
                    rand.Next(-300, 0),
                    rand.Next(6, 12),
                    rand.Next(6, 12)
                ));
            }

            konfettiTimer.Tick += (s, e) =>
            {
                for (int i = 0; i < konfetti.Count; i++)
                {
                    var r = konfetti[i];
                    konfetti[i] = new Rectangle(r.X, r.Y + 8, r.Width, r.Height);
                }
                Invalidate();
            };

            konfettiTimer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            foreach (var r in konfetti)
            {
                using (Brush b = new SolidBrush(
                    Color.FromArgb(rand.Next(255), rand.Next(255), rand.Next(255))))
                {
                    e.Graphics.FillEllipse(b, r);
                }
            }
        }



        private void WriteLine(string text, Color color, bool bold = false)
        {
            rtbAusgabe.SelectionStart = rtbAusgabe.TextLength;
            rtbAusgabe.SelectionColor = color;
            rtbAusgabe.SelectionFont = new Font(
                rtbAusgabe.Font,
                bold ? FontStyle.Bold : FontStyle.Regular);

            rtbAusgabe.AppendText(text + Environment.NewLine);
            rtbAusgabe.SelectionColor = rtbAusgabe.ForeColor;
        }
        // =======================
        // DATENLISTEN
        // =======================
        private List<Schüler> schuelerListe = new List<Schüler>();
        private List<Lehrer> lehrerListe = new List<Lehrer>();

        // CSV-Dateipfad
        private string csvPfad = "schueler.csv";

        // =========================
        // KONSTRUKTOR
        // =========================
        public Form1()
        {
            InitializeComponent();
        }

        // =========================
        // FORM LOAD
        // =========================
        private void Form1_Load(object sender, EventArgs e)
        {
            // nichts nötig am Anfang
        }

        // =========================
        // SCHÜLER ANLEGEN
        // =========================
        private void btnSchülerAnlegen_Click(object sender, EventArgs e)
        {
            // Name prüfen
            if (!IstGueltigerName(txtName.Text))
            {
                MessageBox.Show("Nachname darf nur Buchstaben enthalten und muss mindestens 2 Zeichen lang sein!");
                return;
            }

            if (!IstGueltigerName(txtVorname.Text))
            {
                MessageBox.Show("Vorname darf nur Buchstaben enthalten und muss mindestens 2 Zeichen lang sein!");
                return;
            }

            // Geburtsdatum prüfen
            if (!DateTime.TryParse(txtGeburtsdatum.Text, out DateTime geburt))
            {
                MessageBox.Show("Ungültiges Geburtsdatum!");
                return;
            }

            // Alter prüfen
            if (!IstMindestens16(geburt))
            {
                MessageBox.Show("Schüler müssen mindestens 16 Jahre alt sein!");
                return;
            }

            // Anfahrt prüfen
            if (!int.TryParse(txtAnfahrtKM.Text, out int anfahrt))
            {
                MessageBox.Show("Anfahrt muss eine Zahl sein!");
                return;
            }

            // Schüler anlegen
            Schüler s = new Schüler(
                txtName.Text,
                txtVorname.Text,
                geburt,
                anfahrt
            );

            schuelerListe.Add(s);
            cbSchüler.Items.Add(s);
            cbSchülerAusgabe.Items.Add(s);

            MessageBox.Show("Schüler erfolgreich angelegt!");

            // Felder leeren
            txtName.Clear();
            txtVorname.Clear();
            txtGeburtsdatum.Clear();
            txtAnfahrtKM.Clear();
        }

        // =========================
        // FEHLZEIT EINTRAGEN
        // =========================
        private void btnFehlzeitEintragen_Click_1(object sender, EventArgs e)
        {
            if (cbSchüler.SelectedItem == null)
            {
                MessageBox.Show("Bitte zuerst einen Schüler auswählen!");
                return;
            }

            Schüler schueler = (Schüler)cbSchüler.SelectedItem;

            // Datum aus TextBox
            if (!DateTime.TryParse(txtDatum.Text, out DateTime datum))
            {
                MessageBox.Show("Ungültiges Datum!");
                return;
            }

            if (datum.Date > DateTime.Today)
            {
                MessageBox.Show("Fehlzeiten in der Zukunft sind nicht erlaubt!");
                return;
            }

            // Anzahl
            if (!int.TryParse(txtAnzahl.Text, out int anzahl) || anzahl <= 0)
            {
                MessageBox.Show("Ungültige Stundenanzahl!");
                return;
            }

            // Alle Fehlzeiten dieses Tages
            var fehlzeitenTag = schueler.Fehlzeiten
                .Where(f => f.Datum.Date == datum.Date)
                .ToList();

            int gesamt = fehlzeitenTag.Sum(f => f.Anzahl);

            // 👉 Maximal 8 Stunden pro Tag
            if (gesamt < anzahl)
                anzahl = 8;

            bool neuEntschuldigt = chkEntschuldigt.Checked;

            if (neuEntschuldigt)
            {
                // 🔁 ZUERST unentschuldigte Stunden UMWANDELN
                var unentschuldigt = fehlzeitenTag
                    .FirstOrDefault(f => !f.Entschuldigt);

                if (unentschuldigt != null)
                {
                    int wechsel = Math.Min(unentschuldigt.Anzahl, anzahl);
                    unentschuldigt.Anzahl -= wechsel;
                    anzahl -= wechsel;

                    if (unentschuldigt.Anzahl == 0)
                        schueler.Fehlzeiten.Remove(unentschuldigt);
                }
            }

            // ➕ Restliche Stunden hinzufügen
            if (anzahl > 0)
            {
                var vorhanden = fehlzeitenTag
                    .FirstOrDefault(f => f.Entschuldigt == neuEntschuldigt);

                if (vorhanden != null)
                    vorhanden.Anzahl = Math.Min(8, vorhanden.Anzahl + anzahl);
                else
                    schueler.Fehlzeiten.Add(new Fehlzeit(datum, anzahl, neuEntschuldigt));
            }

            MessageBox.Show($"Fehlzeiten für {schueler} aktualisiert!");
        }

        // =========================
        // FEHLZEITEN AUSGEBEN
        // =========================
        private void btnFehlzeitenAusgeben_Click_1(object sender, EventArgs e)
        {
            if (cbSchülerAusgabe.SelectedItem == null)
            {
                MessageBox.Show("Bitte einen Schüler auswählen!");
                return;
            }

            Schüler s = (Schüler)cbSchülerAusgabe.SelectedItem;
            rtbAusgabe.Clear();

            // ===== SCHÜLERDATEN =====
            WriteLine("SCHÜLERDATEN", Color.DarkBlue, true);
            WriteLine("----------------------------", Color.DarkBlue);

            WriteLine($"Name: {s.Name}", Color.Black);
            WriteLine($"Vorname: {s.Vorname}", Color.Black);
            WriteLine($"Geburtsdatum: {s.Geburtsdatum:dd.MM.yyyy}", Color.Black);
            WriteLine($"Anfahrt: {s.AnfahrtKM} km", Color.Black);
            WriteLine($"Buskarte: {(s.Buskarte ? "Ja" : "Nein")}", Color.Black);
            WriteLine("", Color.Black);

            if (s.Fehlzeiten.Count == 0)
            {
                WriteLine("🎉 Keine Fehlzeiten vorhanden!", Color.Green, true);
                StartKonfetti();
                return;
            }

            int gesamtEntschuldigt = 0;
            int gesamtUnentschuldigt = 0;

            WriteLine("FEHLZEITEN PRO TAG", Color.DarkBlue, true);
            WriteLine("----------------------------", Color.DarkBlue);

            var tage = s.Fehlzeiten
                .GroupBy(f => f.Datum.Date)
                .OrderBy(g => g.Key);

            foreach (var tag in tage)
            {
                int entsch = tag.Where(f => f.Entschuldigt).Sum(f => f.Anzahl);
                int unentsch = tag.Where(f => !f.Entschuldigt).Sum(f => f.Anzahl);

                gesamtEntschuldigt += entsch;
                gesamtUnentschuldigt += unentsch;

                WriteLine($"{tag.Key:dd.MM.yyyy}", Color.Black, true);
                WriteLine($"  ✔ Entschuldigt: {entsch} Std", Color.Green);
                WriteLine($"  ✖ Unentschuldigt: {unentsch} Std", Color.Red);
                WriteLine($"  ➜ Gesamt: {entsch + unentsch} Std", Color.Black);
                WriteLine("", Color.Black);
            }

            // ===== STATISTIK =====
            WriteLine("GESAMTSTATISTIK", Color.DarkBlue, true);
            WriteLine("----------------------------", Color.DarkBlue);

            WriteLine($"✔ Entschuldigt gesamt: {gesamtEntschuldigt} Std", Color.Green, true);
            WriteLine($"✖ Unentschuldigt gesamt: {gesamtUnentschuldigt} Std", Color.Red, true);
            WriteLine($"➜ FEHLSTUNDEN GESAMT: {gesamtEntschuldigt + gesamtUnentschuldigt} Std",
                      Color.Black, true);

            // 🎉 KONFETTI
            if (gesamtUnentschuldigt == 0)
            {
                WriteLine("", Color.Black);
                WriteLine("🎉 PERFEKT! Keine unentschuldigten Fehlstunden!", Color.DarkGreen, true);
                StartKonfetti();
            }
        }
        private void btnSchülerdatensichern_Click_1(object sender, EventArgs e)
        {
            using (StreamWriter sw = new StreamWriter(csvPfad))
            {
                foreach (var s in schuelerListe)
                {
                    string fehlzeiten = string.Join(",",
                        s.Fehlzeiten.Select(f =>
                            $"{f.Datum:dd.MM.yyyy}|{f.Anzahl}|{f.Entschuldigt}"
                        ));

                    sw.WriteLine(
                        $"{s.Name};{s.Vorname};{s.Geburtsdatum:dd.MM.yyyy};" +
                        $"{s.AnfahrtKM};{s.Buskarte};{fehlzeiten}"
                    );
                }
            }

            MessageBox.Show("Schülerdaten gespeichert!");
        }

        private void btnSchülerdatenladen_Click_1(object sender, EventArgs e)
        {
            if (!File.Exists(csvPfad))
            {
                MessageBox.Show("Keine gespeicherten Daten gefunden!");
                return;
            }

            schuelerListe.Clear();
            cbSchüler.Items.Clear();
            cbSchülerAusgabe.Items.Clear();

            var zeilen = File.ReadAllLines(csvPfad);

            foreach (var z in zeilen)
            {
                var teile = z.Split(';');

                Schüler s = new Schüler(
                    teile[0], // Name
                    teile[1], // Vorname
                    DateTime.Parse(teile[2]), // Geburtsdatum
                    int.Parse(teile[3]) // AnfahrtKM
                )
                {
                    Buskarte = bool.Parse(teile[4])
                };

                if (teile.Length > 5 && !string.IsNullOrEmpty(teile[5]))
                {
                    var fehlzeiten = teile[5].Split(',');

                    foreach (var fz in fehlzeiten)
                    {
                        var f = fz.Split('|');
                        s.Fehlzeiten.Add(new Fehlzeit
                            (
                            DateTime.Parse(f[0]),
                            int.Parse(f[1]),
                            bool.Parse(f[2])
                              ));
                    }
                }

                schuelerListe.Add(s);
                cbSchüler.Items.Add(s);
                cbSchülerAusgabe.Items.Add(s);
            }

            MessageBox.Show("Schülerdaten geladen!");
        }


        // =========================
        // BEENDEN
        // =========================
        private void btnBeenden_Click_1(object sender, EventArgs e)
        {
           DialogResult result = MessageBox.Show(
               "Möchten Sie das Programm wirklich beenden?",
             "Programm beenden",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question
             );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private bool IstGueltigerName(string text)
        {
            return !string.IsNullOrWhiteSpace(text)
                   && text.Length >= 2
                   && text.All(char.IsLetter);
        }

        private bool IstMindestens16(DateTime geburtsdatum)
        {
            int alter = DateTime.Now.Year - geburtsdatum.Year;

            if (geburtsdatum > DateTime.Now.AddYears(-alter))
                alter--;

            return alter >= 16;
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            lehrerListe.Add(new Lehrer("Herr", "Bertram", true));
            lehrerListe.Add(new Lehrer("Herr", "Müller", false));

            cbBereichsleiter.Items.Clear();

            foreach (Lehrer l in lehrerListe)
                cbBereichsleiter.Items.Add(l);

            cbBereichsleiter.SelectedIndex = 0;

            LadenAutomatisch();
        }

        private void btnSchuelerLoeschen_Click(object sender, EventArgs e)
        {
            FormSchuelerLoeschen f = new FormSchuelerLoeschen(schuelerListe);

            if (f.ShowDialog() == DialogResult.OK)
            {
                // 1️⃣ CSV neu schreiben
                SchuelerDatenSpeichern();

                // 2️⃣ ALLES neu laden (Liste + ComboBoxen)
                LadenAutomatisch();

                // 3️⃣ Ausgabe leeren (optional, aber sauber)
                rtbAusgabe.Clear();

                MessageBox.Show("Schüler wurde gelöscht und automatisch aktualisiert!");
            }
        }
        private void UpdateComboBoxen()
        {

        }

        private void cbSchüler_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}


