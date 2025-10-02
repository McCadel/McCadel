using System.Drawing;
using System.Windows.Forms;

namespace WinFormsRistorante
{
    partial class FormAdmin
    {
        private DataGridView dgvDipendenti;
        private Button btnAggiungiDipendente;

        private void InitializeComponent()
        {
            dgvDipendenti = new DataGridView();
            btnAggiungiDipendente = new Button();
            dgvMagazzino = new DataGridView();
            btAggiungi1 = new DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)dgvDipendenti).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMagazzino).BeginInit();
            SuspendLayout();
            // 
            // dgvDipendenti
            // 
            dgvDipendenti.ColumnHeadersHeight = 29;
            dgvDipendenti.Location = new Point(12, 12);
            dgvDipendenti.Name = "dgvDipendenti";
            dgvDipendenti.RowHeadersWidth = 51;
            dgvDipendenti.Size = new Size(560, 250);
            dgvDipendenti.TabIndex = 0;
            dgvDipendenti.CellContentClick += DgvDipendenti_CellContentClick;
            // 
            // btnAggiungiDipendente
            // 
            btnAggiungiDipendente.Location = new Point(180, 280);
            btnAggiungiDipendente.Name = "btnAggiungiDipendente";
            btnAggiungiDipendente.Size = new Size(200, 40);
            btnAggiungiDipendente.TabIndex = 1;
            btnAggiungiDipendente.Text = "Aggiungi Dipendente";
            btnAggiungiDipendente.Click += btnAggiungiDipendente_Click;
            // 
            // dgvMagazzino
            // 
            dgvMagazzino.ColumnHeadersHeight = 29;
            dgvMagazzino.Columns.AddRange(new DataGridViewColumn[] { btAggiungi1 });
            dgvMagazzino.Location = new Point(722, 12);
            dgvMagazzino.Name = "dgvMagazzino";
            dgvMagazzino.RowHeadersWidth = 51;
            dgvMagazzino.Size = new Size(560, 250);
            dgvMagazzino.TabIndex = 2;
            dgvMagazzino.CellContentClick += dgvMagazzino_CellContentClick;
            // 
            // btAggiungi1
            // 
            btAggiungi1.HeaderText = "Aggiungi 1";
            btAggiungi1.MinimumWidth = 6;
            btAggiungi1.Name = "btAggiungi1";
            btAggiungi1.Text = "Aggiungi";
            btAggiungi1.Width = 125;
            // 
            // FormAdmin
            // 
            ClientSize = new Size(1359, 363);
            Controls.Add(dgvMagazzino);
            Controls.Add(dgvDipendenti);
            Controls.Add(btnAggiungiDipendente);
            Name = "FormAdmin";
            Text = "Amministrazione";
            Load += FormAdmin_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDipendenti).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMagazzino).EndInit();
            ResumeLayout(false);
        }
        private DataGridView dgvMagazzino;
        private DataGridViewButtonColumn btAggiungi1;
    }
}
