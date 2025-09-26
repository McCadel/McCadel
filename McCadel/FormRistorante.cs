using ClassLibraryMcCadel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using Classi.Services;

namespace McCadel
{
    public partial class FormRistorante : Form
    {
        Ristorante r;
        public FormRistorante()
        {
            InitializeComponent();
            r = new Ristorante();
            r.Clienti = new List<Cliente>();
            r.Dipendenti = new List<Dipendente>();
        }
        public FormRistorante(Ristorante r)
        {
            InitializeComponent();
            this.r = r ?? new Ristorante();
            tnome.Text = this.r.Nome;
            tindirizzo.Text = this.r.Indirizzo;
        }



        private async void bfine_Click(object sender, EventArgs e)
        {
            lerrore.Text = "";
            string nuovoNome = tnome.Text;
            string nuovoIndirizzo = tindirizzo.Text;
            if (string.IsNullOrWhiteSpace(nuovoNome) || string.IsNullOrWhiteSpace(nuovoIndirizzo))
            {
                lerrore.Text = "Errore, completare tutti i campi";
                return;
            }

            try
            {
                lerrore.Text = "";

                r.Nome = tnome.Text.Trim();
                r.Indirizzo = tindirizzo.Text.Trim();

                var dataManager = new JsonManager.DataManager();
                var ristoranti = await dataManager.CaricaRistorantiAsync();

                // Controlla se il codice è zero o è già usato da un altro ristorante (diverso da quello corrente)
                bool codiceInUso = r.Codice == 0 || ristoranti.Any(x => x.Codice == r.Codice && x != r);

                if (codiceInUso)
                {
                    r.Codice = await dataManager.GetNextCodiceRistoranteAsync();
                    r.Clienti = new List<Cliente>();
                    r.Dipendenti = new List<Dipendente>();
                }


                await dataManager.SalvaRistoranteAsync(r);

                this.Close();
            }
            catch (Exception ex)
            {
                lerrore.Text = $"Errore: {ex.Message}";
            }
        }


    }
}