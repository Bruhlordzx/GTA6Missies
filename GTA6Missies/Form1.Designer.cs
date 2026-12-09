namespace GTA6Missies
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
            this.lblSelecteer = new System.Windows.Forms.Label();
            this.cboSpelers = new System.Windows.Forms.ComboBox();
            this.lblMissies = new System.Windows.Forms.Label();
            this.dgMissies = new System.Windows.Forms.DataGridView();
            this.btnVerwijder = new System.Windows.Forms.Button();
            this.lblVoegToe = new System.Windows.Forms.Label();
            this.lblMissienaam = new System.Windows.Forms.Label();
            this.txtMissienaam = new System.Windows.Forms.TextBox();
            this.lblSpeeltijd = new System.Windows.Forms.Label();
            this.txtSpeeltijd = new System.Windows.Forms.TextBox();
            this.lblBeloning = new System.Windows.Forms.Label();
            this.txtBeloning = new System.Windows.Forms.TextBox();
            this.btnVoegToe = new System.Windows.Forms.Button();
            this.lblStatistieken = new System.Windows.Forms.Label();
            this.lblAantal = new System.Windows.Forms.Label();
            this.lblTotaal = new System.Windows.Forms.Label();
            this.lblGemiddelde = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgMissies)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSelecteer
            // 
            this.lblSelecteer.AutoSize = true;
            this.lblSelecteer.Location = new System.Drawing.Point(47, 30);
            this.lblSelecteer.Name = "lblSelecteer";
            this.lblSelecteer.Size = new System.Drawing.Size(120, 15);
            this.lblSelecteer.TabIndex = 1;
            this.lblSelecteer.Text = "Selecteer een speler:";
            // 
            // cboSpelers
            // 
            this.cboSpelers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSpelers.FormattingEnabled = true;
            this.cboSpelers.Location = new System.Drawing.Point(50, 50);
            this.cboSpelers.Name = "cboSpelers";
            this.cboSpelers.Size = new System.Drawing.Size(160, 23);
            this.cboSpelers.TabIndex = 2;
            // 
            // lblMissies
            // 
            this.lblMissies.AutoSize = true;
            this.lblMissies.Location = new System.Drawing.Point(47, 95);
            this.lblMissies.Name = "lblMissies";
            this.lblMissies.Size = new System.Drawing.Size(110, 15);
            this.lblMissies.TabIndex = 3;
            this.lblMissies.Text = "Volbrachte missies:";
            // 
            // dgMissies
            // 
            this.dgMissies.AllowUserToAddRows = false;
            this.dgMissies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgMissies.Location = new System.Drawing.Point(50, 115);
            this.dgMissies.Name = "dgMissies";
            this.dgMissies.Size = new System.Drawing.Size(450, 250);
            this.dgMissies.TabIndex = 4;
            // 
            // btnVerwijder
            // 
            this.btnVerwijder.Location = new System.Drawing.Point(50, 380);
            this.btnVerwijder.Name = "btnVerwijder";
            this.btnVerwijder.Size = new System.Drawing.Size(240, 27);
            this.btnVerwijder.TabIndex = 5;
            this.btnVerwijder.Text = "Verwijder de geselecteerde missie";
            this.btnVerwijder.UseVisualStyleBackColor = true;
            // 
            // lblVoegToe
            // 
            this.lblVoegToe.AutoSize = true;
            this.lblVoegToe.Location = new System.Drawing.Point(530, 115);
            this.lblVoegToe.Name = "lblVoegToe";
            this.lblVoegToe.Size = new System.Drawing.Size(160, 15);
            this.lblVoegToe.TabIndex = 6;
            this.lblVoegToe.Text = "Voeg een volbrachte missie toe:";
            // 
            // lblMissienaam
            // 
            this.lblMissienaam.AutoSize = true;
            this.lblMissienaam.Location = new System.Drawing.Point(530, 153);
            this.lblMissienaam.Name = "lblMissienaam";
            this.lblMissienaam.Size = new System.Drawing.Size(90, 15);
            this.lblMissienaam.TabIndex = 7;
            this.lblMissienaam.Text = "Missienaam:";
            // 
            // txtMissienaam
            // 
            this.txtMissienaam.Location = new System.Drawing.Point(630, 150);
            this.txtMissienaam.Name = "txtMissienaam";
            this.txtMissienaam.Size = new System.Drawing.Size(150, 23);
            this.txtMissienaam.TabIndex = 8;
            // 
            // lblSpeeltijd
            // 
            this.lblSpeeltijd.AutoSize = true;
            this.lblSpeeltijd.Location = new System.Drawing.Point(530, 185);
            this.lblSpeeltijd.Name = "lblSpeeltijd";
            this.lblSpeeltijd.Size = new System.Drawing.Size(90, 15);
            this.lblSpeeltijd.TabIndex = 9;
            this.lblSpeeltijd.Text = "Speeltijd (min):";
            // 
            // txtSpeeltijd
            // 
            this.txtSpeeltijd.Location = new System.Drawing.Point(630, 182);
            this.txtSpeeltijd.Name = "txtSpeeltijd";
            this.txtSpeeltijd.Size = new System.Drawing.Size(150, 23);
            this.txtSpeeltijd.TabIndex = 10;
            // 
            // lblBeloning
            // 
            this.lblBeloning.AutoSize = true;
            this.lblBeloning.Location = new System.Drawing.Point(530, 217);
            this.lblBeloning.Name = "lblBeloning";
            this.lblBeloning.Size = new System.Drawing.Size(90, 15);
            this.lblBeloning.TabIndex = 11;
            this.lblBeloning.Text = "Beloning ($):";
            // 
            // txtBeloning
            // 
            this.txtBeloning.Location = new System.Drawing.Point(630, 214);
            this.txtBeloning.Name = "txtBeloning";
            this.txtBeloning.Size = new System.Drawing.Size(150, 23);
            this.txtBeloning.TabIndex = 12;
            // 
            // btnVoegToe
            // 
            this.btnVoegToe.Location = new System.Drawing.Point(530, 250);
            this.btnVoegToe.Name = "btnVoegToe";
            this.btnVoegToe.Size = new System.Drawing.Size(90, 27);
            this.btnVoegToe.TabIndex = 13;
            this.btnVoegToe.Text = "Voeg toe";
            this.btnVoegToe.UseVisualStyleBackColor = true;
            // 
            // lblStatistieken
            // 
            this.lblStatistieken.AutoSize = true;
            this.lblStatistieken.Location = new System.Drawing.Point(530, 300);
            this.lblStatistieken.Name = "lblStatistieken";
            this.lblStatistieken.Size = new System.Drawing.Size(70, 15);
            this.lblStatistieken.TabIndex = 14;
            this.lblStatistieken.Text = "Statistieken:";
            // 
            // lblAantal
            // 
            this.lblAantal.AutoSize = true;
            this.lblAantal.Location = new System.Drawing.Point(530, 325);
            this.lblAantal.Name = "lblAantal";
            this.lblAantal.Size = new System.Drawing.Size(150, 15);
            this.lblAantal.TabIndex = 15;
            this.lblAantal.Text = "Aantal volbrachte missies:";
            // 
            // lblTotaal
            // 
            this.lblTotaal.AutoSize = true;
            this.lblTotaal.Location = new System.Drawing.Point(530, 350);
            this.lblTotaal.Name = "lblTotaal";
            this.lblTotaal.Size = new System.Drawing.Size(150, 15);
            this.lblTotaal.TabIndex = 16;
            this.lblTotaal.Text = "Totale speeltijd:";
            // 
            // lblGemiddelde
            // 
            this.lblGemiddelde.AutoSize = true;
            this.lblGemiddelde.Location = new System.Drawing.Point(530, 375);
            this.lblGemiddelde.Name = "lblGemiddelde";
            this.lblGemiddelde.Size = new System.Drawing.Size(150, 15);
            this.lblGemiddelde.TabIndex = 17;
            this.lblGemiddelde.Text = "Gemiddelde speeltijd per missie:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(840, 435);
            this.Controls.Add(this.lblGemiddelde);
            this.Controls.Add(this.lblTotaal);
            this.Controls.Add(this.lblAantal);
            this.Controls.Add(this.lblStatistieken);
            this.Controls.Add(this.btnVoegToe);
            this.Controls.Add(this.txtBeloning);
            this.Controls.Add(this.lblBeloning);
            this.Controls.Add(this.txtSpeeltijd);
            this.Controls.Add(this.lblSpeeltijd);
            this.Controls.Add(this.txtMissienaam);
            this.Controls.Add(this.lblMissienaam);
            this.Controls.Add(this.lblVoegToe);
            this.Controls.Add(this.btnVerwijder);
            this.Controls.Add(this.dgMissies);
            this.Controls.Add(this.lblMissies);
            this.Controls.Add(this.cboSpelers);
            this.Controls.Add(this.lblSelecteer);
            this.Name = "Form1";
            this.Text = "GTA VI - Missietracker";
            ((System.ComponentModel.ISupportInitialize)(this.dgMissies)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblSelecteer;
        private System.Windows.Forms.ComboBox cboSpelers;
        private System.Windows.Forms.Label lblMissies;
        private System.Windows.Forms.DataGridView dgMissies;
        private System.Windows.Forms.Button btnVerwijder;
        private System.Windows.Forms.Label lblVoegToe;
        private System.Windows.Forms.Label lblMissienaam;
        private System.Windows.Forms.TextBox txtMissienaam;
        private System.Windows.Forms.Label lblSpeeltijd;
        private System.Windows.Forms.TextBox txtSpeeltijd;
        private System.Windows.Forms.Label lblBeloning;
        private System.Windows.Forms.TextBox txtBeloning;
        private System.Windows.Forms.Button btnVoegToe;
        private System.Windows.Forms.Label lblStatistieken;
        private System.Windows.Forms.Label lblAantal;
        private System.Windows.Forms.Label lblTotaal;
        private System.Windows.Forms.Label lblGemiddelde;
    }
}
