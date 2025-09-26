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
    public partial class FormClienti : Form
    {
        private Cliente cliente;
        public FormClienti()
        {
            InitializeComponent();
            cliente= new Cliente();
        }
        public FormClienti(Cliente cliente)
        {
            InitializeComponent();
            this.cliente = cliente;
            tnome.Text = cliente.Nome;
            tcognome.Text = cliente.Cognome;
        }

        private async void binserisci_Click(object sender, EventArgs e)
        {
            lerrore.Text = "";

            if (string.IsNullOrWhiteSpace(tnome.Text) || string.IsNullOrWhiteSpace(tcognome.Text))
            {
                lerrore.Text = "Errore, completare tutti i campi";
                return;
            }

            cliente.Nome = tnome.Text.Trim();
            cliente.Cognome = tcognome.Text.Trim();
            cliente.Ordini = [];

            var dataManager = new JsonManager.DataManager();

            try
            {
                await dataManager.SalvaClienteAsync(cliente);
                MessageBox.Show("Cliente salvato correttamente!");
            }
            catch (Exception ex)
            {
                lerrore.Text = $"Errore durante il salvataggio: {ex.Message}";
                return;
            }

            this.Close();
        }
    }
}