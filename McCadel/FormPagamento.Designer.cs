namespace McCadel
{
    partial class FormPagamento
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
            ltitolo = new Label();
            lprezzo = new Label();
            lristorante = new Label();
            cristorante = new ComboBox();
            bristorante = new Button();
            lcliente = new Label();
            ccliente = new ComboBox();
            bcliente = new Button();
            baggiornar = new Button();
            baggiornac = new Button();
            beliminar = new Button();
            beliminac = new Button();
            bordina = new Button();
            ltavolo = new Label();
            ttavolo = new TextBox();
            lerrore = new Label();
            lbFeature = new Label();
            SuspendLayout();
            // 
            // ltitolo
            // 
            ltitolo.AutoSize = true;
            ltitolo.Font = new Font("Segoe UI Black", 20F);
            ltitolo.Location = new Point(351, 32);
            ltitolo.Name = "ltitolo";
            ltitolo.Size = new Size(210, 46);
            ltitolo.TabIndex = 0;
            ltitolo.Text = "Pagamento";
            // 
            // lprezzo
            // 
            lprezzo.AutoSize = true;
            lprezzo.Location = new Point(423, 84);
            lprezzo.Name = "lprezzo";
            lprezzo.Size = new Size(50, 20);
            lprezzo.TabIndex = 1;
            lprezzo.Text = "label1";
            // 
            // lristorante
            // 
            lristorante.AutoSize = true;
            lristorante.Font = new Font("Segoe UI Black", 20F);
            lristorante.Location = new Point(351, 129);
            lristorante.Name = "lristorante";
            lristorante.Size = new Size(193, 46);
            lristorante.TabIndex = 2;
            lristorante.Text = "Ristorante";
            // 
            // cristorante
            // 
            cristorante.FormattingEnabled = true;
            cristorante.Location = new Point(370, 196);
            cristorante.Margin = new Padding(3, 4, 3, 4);
            cristorante.Name = "cristorante";
            cristorante.Size = new Size(138, 28);
            cristorante.TabIndex = 3;
            // 
            // bristorante
            // 
            bristorante.Font = new Font("Segoe UI", 9F);
            bristorante.Location = new Point(370, 235);
            bristorante.Margin = new Padding(3, 4, 3, 4);
            bristorante.Name = "bristorante";
            bristorante.Size = new Size(138, 31);
            bristorante.TabIndex = 4;
            bristorante.Text = "Aggiungi ristorante";
            bristorante.UseVisualStyleBackColor = true;
            bristorante.Click += bristorante_Click;
            // 
            // lcliente
            // 
            lcliente.AutoSize = true;
            lcliente.Font = new Font("Segoe UI Black", 20F);
            lcliente.Location = new Point(351, 281);
            lcliente.Name = "lcliente";
            lcliente.Size = new Size(134, 46);
            lcliente.TabIndex = 5;
            lcliente.Text = "Cliente";
            // 
            // ccliente
            // 
            ccliente.FormattingEnabled = true;
            ccliente.Location = new Point(370, 335);
            ccliente.Margin = new Padding(3, 4, 3, 4);
            ccliente.Name = "ccliente";
            ccliente.Size = new Size(138, 28);
            ccliente.TabIndex = 6;
            // 
            // bcliente
            // 
            bcliente.Font = new Font("Segoe UI", 9F);
            bcliente.Location = new Point(370, 373);
            bcliente.Margin = new Padding(3, 4, 3, 4);
            bcliente.Name = "bcliente";
            bcliente.Size = new Size(138, 31);
            bcliente.TabIndex = 7;
            bcliente.Text = "Aggiungi cliente";
            bcliente.UseVisualStyleBackColor = true;
            bcliente.Click += bcliente_Click;
            // 
            // baggiornar
            // 
            baggiornar.Enabled = false;
            baggiornar.Location = new Point(526, 195);
            baggiornar.Margin = new Padding(3, 4, 3, 4);
            baggiornar.Name = "baggiornar";
            baggiornar.Size = new Size(86, 31);
            baggiornar.TabIndex = 8;
            baggiornar.Text = "Aggiorna";
            baggiornar.UseVisualStyleBackColor = true;
            baggiornar.Click += baggiornar_Click;
            // 
            // baggiornac
            // 
            baggiornac.Location = new Point(526, 333);
            baggiornac.Margin = new Padding(3, 4, 3, 4);
            baggiornac.Name = "baggiornac";
            baggiornac.Size = new Size(86, 31);
            baggiornac.TabIndex = 9;
            baggiornac.Text = "Aggiorna";
            baggiornac.UseVisualStyleBackColor = true;
            baggiornac.Click += baggiornac_Click;
            // 
            // beliminar
            // 
            beliminar.Location = new Point(526, 235);
            beliminar.Margin = new Padding(3, 4, 3, 4);
            beliminar.Name = "beliminar";
            beliminar.Size = new Size(86, 31);
            beliminar.TabIndex = 10;
            beliminar.Text = "Elimina";
            beliminar.UseVisualStyleBackColor = true;
            beliminar.Click += beliminar_Click;
            // 
            // beliminac
            // 
            beliminac.Location = new Point(526, 372);
            beliminac.Margin = new Padding(3, 4, 3, 4);
            beliminac.Name = "beliminac";
            beliminac.Size = new Size(86, 31);
            beliminac.TabIndex = 11;
            beliminac.Text = "Elimina";
            beliminac.UseVisualStyleBackColor = true;
            beliminac.Click += beliminac_Click;
            // 
            // bordina
            // 
            bordina.Location = new Point(370, 524);
            bordina.Margin = new Padding(3, 4, 3, 4);
            bordina.Name = "bordina";
            bordina.Size = new Size(176, 48);
            bordina.TabIndex = 12;
            bordina.Text = "Ordina";
            bordina.UseVisualStyleBackColor = true;
            bordina.Click += bordina_Click;
            // 
            // ltavolo
            // 
            ltavolo.AutoSize = true;
            ltavolo.Font = new Font("Segoe UI Black", 20F);
            ltavolo.Location = new Point(351, 407);
            ltavolo.Name = "ltavolo";
            ltavolo.Size = new Size(273, 46);
            ltavolo.TabIndex = 13;
            ltavolo.Text = "Numero tavolo";
            // 
            // ttavolo
            // 
            ttavolo.Location = new Point(389, 460);
            ttavolo.Margin = new Padding(3, 4, 3, 4);
            ttavolo.Name = "ttavolo";
            ttavolo.Size = new Size(138, 27);
            ttavolo.TabIndex = 14;
            // 
            // lerrore
            // 
            lerrore.AutoSize = true;
            lerrore.ForeColor = Color.Red;
            lerrore.Location = new Point(370, 12);
            lerrore.Name = "lerrore";
            lerrore.Size = new Size(0, 20);
            lerrore.TabIndex = 15;
            // 
            // lbFeature
            // 
            lbFeature.AutoSize = true;
            lbFeature.ForeColor = SystemColors.Desktop;
            lbFeature.Location = new Point(618, 200);
            lbFeature.Name = "lbFeature";
            lbFeature.Size = new Size(214, 20);
            lbFeature.TabIndex = 16;
            lbFeature.Text = "Feature non ancora disponibile";
            // 
            // FormPagamento
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(lbFeature);
            Controls.Add(lerrore);
            Controls.Add(ttavolo);
            Controls.Add(ltavolo);
            Controls.Add(bordina);
            Controls.Add(beliminac);
            Controls.Add(beliminar);
            Controls.Add(baggiornac);
            Controls.Add(baggiornar);
            Controls.Add(bcliente);
            Controls.Add(ccliente);
            Controls.Add(lcliente);
            Controls.Add(bristorante);
            Controls.Add(cristorante);
            Controls.Add(lristorante);
            Controls.Add(lprezzo);
            Controls.Add(ltitolo);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormPagamento";
            Text = "FormPagamento";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label ltitolo;
        private Label lprezzo;
        private Label lristorante;
        private ComboBox cristorante;
        private Button bristorante;
        private Label lcliente;
        private ComboBox ccliente;
        private Button bcliente;
        private Button baggiornar;
        private Button baggiornac;
        private Button beliminar;
        private Button beliminac;
        private Button bordina;
        private Label ltavolo;
        private TextBox ttavolo;
        private Label lerrore;
        private Label lbFeature;
    }
}