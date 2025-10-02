using ClassLibraryMcCadel;
using JsonManager;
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
    public partial class FormPagamento : Form
    {
        private List<Prodotto> carrello;
        private List<Ristorante> ristoranti;
        private List<Cliente> clienti;
        
        public FormPagamento(List<Prodotto> carrello)
        {
            InitializeComponent();
            this.carrello = carrello;
            lprezzo.Text = "Totale: €" + Math.Round(aggiornaprezzo(), 2);
            aggiornadati();
        }

        public async void aggiornadati()
        {
            lerrore.Text = "";
            ristoranti = new List<Ristorante>();
            clienti = new List<Cliente>();

            DataManager dm = new DataManager();
            ristoranti = await dm.CaricaRistorantiAsync();
            clienti = await dm.CaricaClientiAsync();

            cristorante.DisplayMember = "Nome";
            cristorante.DataSource = ristoranti;
            if (ristoranti.Count > 0)
            {
                cristorante.SelectedIndex = 0;
            }

            ccliente.DisplayMember = "Nome";
            ccliente.DataSource = clienti;
            if (clienti.Count > 0)
            {
                ccliente.SelectedIndex = 0;
            }

            baggiornar.Visible = cristorante.SelectedItem != null;
            beliminar.Visible = cristorante.SelectedItem != null;
            baggiornac.Visible = ccliente.SelectedItem != null;
            beliminac.Visible = ccliente.SelectedItem != null;
        }


        public double aggiornaprezzo()
        {
            double totale = 0;
            for (int i = 0; i < carrello.Count; i++)
            {
                totale += carrello[i].Prezzo;
            }
            return totale;
        }

        private void bristorante_Click(object sender, EventArgs e)
        {
            Visible = false;
            new FormRistorante().ShowDialog();
            aggiornadati();
            Visible = true;
        }

        private void baggiornar_Click(object sender, EventArgs e)
        {
            Visible = false;
            new FormRistorante((Ristorante)cristorante.SelectedItem).ShowDialog();
            aggiornadati();
            Visible = true;
        }

        private async void beliminar_Click(object sender, EventArgs e)
        {
            if (ristoranti != null && ristoranti.Count > 0 && ristoranti.Contains(cristorante.SelectedItem))
            {
                DialogResult scelta = MessageBox.Show($"Sicuro di eliminare questo ristorante?", "Sicuro?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (scelta == DialogResult.Yes)
                {
                    var ristoranteDaEliminare = (Ristorante)cristorante.SelectedItem;

                    // Chiamata corretta al DataManager
                    DataManager dataManager = new DataManager();
                    await dataManager.EliminaRistoranteAsync(ristoranteDaEliminare);

                    // Aggiorna interfaccia
                    aggiornadati();
                }
            }
        }


        private async void beliminac_Click(object sender, EventArgs e)
        {
            if (clienti != null && clienti.Count > 0 && clienti.Contains(ccliente.SelectedItem))
            {
                DialogResult scelta = MessageBox.Show($"Sicuro di eliminare questo Cliente?", "Sicuro?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (scelta == DialogResult.Yes)
                {
                    var clienteDaEliminare = (Cliente)ccliente.SelectedItem;

                    // Chiamata corretta al DataManager
                    DataManager dataManager = new DataManager();
                    await dataManager.EliminaClienteAsync(clienteDaEliminare);

                    // Aggiorna interfaccia
                    aggiornadati();
                }
            }
        }

        private void bcliente_Click(object sender, EventArgs e)
        {
            Visible = false;
            new FormClienti().ShowDialog();
            aggiornadati();
            Visible = true;
        }

        private void baggiornac_Click(object sender, EventArgs e)
        {
            Visible = false;
            new FormClienti((Cliente)ccliente.SelectedItem).ShowDialog();
            aggiornadati();
            Visible = true;
        }

        private async void bordina_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(ttavolo.Text, out int tavolo) || tavolo <= 0)
                {
                    lerrore.Text = "Errore, inserire un numero di tavolo valido";
                    return;
                }

                if (ccliente.SelectedItem != null && cristorante.SelectedItem != null)
                {
                    Cliente clienteSelezionato = (Cliente)ccliente.SelectedItem;
                    Ristorante ristoranteSelezionato = (Ristorante)cristorante.SelectedItem;
                    Ordine ordine = new Ordine(tavolo, this.carrello);
                    //
                    if (!ristoranteSelezionato.Magazzino.OrdinaOrdine(ordine))
                    {
                        MessageBox.Show("Error", "Ingredienti mancanti nel magazzino", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        clienteSelezionato.Ordini.Add(ordine);
                        if (!ristoranteSelezionato.Clienti.Any(c => c.Codice == clienteSelezionato.Codice))
                        {
                            ristoranteSelezionato.Clienti.Add(clienteSelezionato);
                        }



                        //Salva i dati usando DataManager
                        DataManager dataManager = new DataManager();
                        await dataManager.SalvaClienteAsync(clienteSelezionato);
                        await dataManager.SalvaRistoranteAsync(ristoranteSelezionato);

                        MessageBox.Show("Ordine inviato!", "Confermato", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    
                    this.carrello = new List<Prodotto>();
                    this.Close();
                }
                else
                {
                    lerrore.Text = "Errore, inserire tutti i dati (cliente e ristorante)";
                }
            }
            catch (Exception ex)
            {
                lerrore.Text = $"Si è verificato un errore: {ex.Message}";
            }
        }
    }
}