namespace GemiSeferSistemi
{
    partial class AnalysisForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblVoyageInfo;
        
        // Risks
        private System.Windows.Forms.GroupBox grpRisks;
        private System.Windows.Forms.CheckBox chkRisk1;
        private System.Windows.Forms.CheckBox chkRisk2;
        private System.Windows.Forms.CheckBox chkRisk3;
        private System.Windows.Forms.CheckBox chkRisk4;
        private System.Windows.Forms.ListBox lstRiskSummary;
        
        // Navtex
        private System.Windows.Forms.GroupBox grpNavtex;
        private System.Windows.Forms.ListBox lstNavtex;
        private System.Windows.Forms.Button btnUpdateNavtex;
        
        // ETA & Fuel
        private System.Windows.Forms.GroupBox grpFuel;
        private System.Windows.Forms.Label lblETA;
        private System.Windows.Forms.Label lblSeaState;
        private System.Windows.Forms.ComboBox cmbSeaState;
        private System.Windows.Forms.Label lblWindDirection;
        private System.Windows.Forms.ComboBox cmbWindDirection;
        private System.Windows.Forms.Button btnCalculateFuel;
        private System.Windows.Forms.Label lblFuelResult;
        
        // Risk Score
        private System.Windows.Forms.GroupBox grpRiskScore;
        private System.Windows.Forms.Label lblCurrentFuel;
        private System.Windows.Forms.TextBox txtCurrentFuel;
        private System.Windows.Forms.Label lblCargoLoad;
        private System.Windows.Forms.TextBox txtCargoLoad;
        private System.Windows.Forms.Label lblLoadBalance;
        private System.Windows.Forms.ComboBox cmbLoadBalance;
        private System.Windows.Forms.Button btnCalculateRisk;
        private System.Windows.Forms.Label lblRiskResult;
        private System.Windows.Forms.Button btnAlternatives;
        
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnToggleTheme;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblVoyageInfo = new System.Windows.Forms.Label();
            
            this.grpRisks = new System.Windows.Forms.GroupBox();
            this.chkRisk1 = new System.Windows.Forms.CheckBox();
            this.chkRisk2 = new System.Windows.Forms.CheckBox();
            this.chkRisk3 = new System.Windows.Forms.CheckBox();
            this.chkRisk4 = new System.Windows.Forms.CheckBox();
            this.lstRiskSummary = new System.Windows.Forms.ListBox();
            
            this.grpNavtex = new System.Windows.Forms.GroupBox();
            this.lstNavtex = new System.Windows.Forms.ListBox();
            this.btnUpdateNavtex = new System.Windows.Forms.Button();
            
            this.grpFuel = new System.Windows.Forms.GroupBox();
            this.lblETA = new System.Windows.Forms.Label();
            this.lblSeaState = new System.Windows.Forms.Label();
            this.cmbSeaState = new System.Windows.Forms.ComboBox();
            this.lblWindDirection = new System.Windows.Forms.Label();
            this.cmbWindDirection = new System.Windows.Forms.ComboBox();
            this.btnCalculateFuel = new System.Windows.Forms.Button();
            this.lblFuelResult = new System.Windows.Forms.Label();
            
            this.grpRiskScore = new System.Windows.Forms.GroupBox();
            this.lblCurrentFuel = new System.Windows.Forms.Label();
            this.txtCurrentFuel = new System.Windows.Forms.TextBox();
            this.lblCargoLoad = new System.Windows.Forms.Label();
            this.txtCargoLoad = new System.Windows.Forms.TextBox();
            this.lblLoadBalance = new System.Windows.Forms.Label();
            this.cmbLoadBalance = new System.Windows.Forms.ComboBox();
            this.btnCalculateRisk = new System.Windows.Forms.Button();
            this.lblRiskResult = new System.Windows.Forms.Label();
            this.btnAlternatives = new System.Windows.Forms.Button();
            
            this.btnClose = new System.Windows.Forms.Button();
            this.btnToggleTheme = new System.Windows.Forms.Button();

            // panelTop
            this.panelTop.Controls.Add(this.btnToggleTheme);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(780, 60);

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(325, 30);
            this.lblTitle.Text = "Rota Analizi ve Akıllı Sistem";

            // lblVoyageInfo
            this.lblVoyageInfo.AutoSize = true;
            this.lblVoyageInfo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblVoyageInfo.Location = new System.Drawing.Point(20, 75);
            this.lblVoyageInfo.Name = "lblVoyageInfo";
            this.lblVoyageInfo.Size = new System.Drawing.Size(100, 20);
            this.lblVoyageInfo.Text = "Sefer Bilgisi";

            // grpRisks
            this.grpRisks.Controls.Add(this.lstRiskSummary);
            this.grpRisks.Controls.Add(this.chkRisk4);
            this.grpRisks.Controls.Add(this.chkRisk3);
            this.grpRisks.Controls.Add(this.chkRisk2);
            this.grpRisks.Controls.Add(this.chkRisk1);
            this.grpRisks.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpRisks.Location = new System.Drawing.Point(20, 110);
            this.grpRisks.Name = "grpRisks";
            this.grpRisks.Size = new System.Drawing.Size(350, 180);
            this.grpRisks.Text = "Bölüm 1: Rota Riskleri";

            // chkRisk1
            this.chkRisk1.AutoSize = true;
            this.chkRisk1.Location = new System.Drawing.Point(20, 30);
            this.chkRisk1.Name = "chkRisk1";
            this.chkRisk1.Size = new System.Drawing.Size(130, 23);
            this.chkRisk1.Text = "Tehlikeli Bölgeler";
            this.chkRisk1.CheckedChanged += new System.EventHandler(this.chkRisks_CheckedChanged);

            // chkRisk2
            this.chkRisk2.AutoSize = true;
            this.chkRisk2.Location = new System.Drawing.Point(20, 60);
            this.chkRisk2.Name = "chkRisk2";
            this.chkRisk2.Size = new System.Drawing.Size(155, 23);
            this.chkRisk2.Text = "Girilmesi Yasak Alanlar";
            this.chkRisk2.CheckedChanged += new System.EventHandler(this.chkRisks_CheckedChanged);

            // chkRisk3
            this.chkRisk3.AutoSize = true;
            this.chkRisk3.Location = new System.Drawing.Point(20, 90);
            this.chkRisk3.Name = "chkRisk3";
            this.chkRisk3.Size = new System.Drawing.Size(140, 23);
            this.chkRisk3.Text = "Yoğun Trafik Alanı";
            this.chkRisk3.CheckedChanged += new System.EventHandler(this.chkRisks_CheckedChanged);

            // chkRisk4
            this.chkRisk4.AutoSize = true;
            this.chkRisk4.Location = new System.Drawing.Point(20, 120);
            this.chkRisk4.Name = "chkRisk4";
            this.chkRisk4.Size = new System.Drawing.Size(115, 23);
            this.chkRisk4.Text = "Korsanlık Riski";
            this.chkRisk4.CheckedChanged += new System.EventHandler(this.chkRisks_CheckedChanged);

            // lstRiskSummary
            this.lstRiskSummary.FormattingEnabled = true;
            this.lstRiskSummary.ItemHeight = 17;
            this.lstRiskSummary.Location = new System.Drawing.Point(180, 25);
            this.lstRiskSummary.Name = "lstRiskSummary";
            this.lstRiskSummary.Size = new System.Drawing.Size(150, 123);

            // grpNavtex
            this.grpNavtex.Controls.Add(this.btnUpdateNavtex);
            this.grpNavtex.Controls.Add(this.lstNavtex);
            this.grpNavtex.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpNavtex.Location = new System.Drawing.Point(390, 110);
            this.grpNavtex.Name = "grpNavtex";
            this.grpNavtex.Size = new System.Drawing.Size(370, 180);
            this.grpNavtex.Text = "Bölüm 2: NAVTEX Mesajları";

            // lstNavtex
            this.lstNavtex.FormattingEnabled = true;
            this.lstNavtex.ItemHeight = 17;
            this.lstNavtex.Location = new System.Drawing.Point(20, 25);
            this.lstNavtex.Name = "lstNavtex";
            this.lstNavtex.Size = new System.Drawing.Size(330, 89);

            // btnUpdateNavtex
            this.btnUpdateNavtex.Location = new System.Drawing.Point(20, 125);
            this.btnUpdateNavtex.Name = "btnUpdateNavtex";
            this.btnUpdateNavtex.Size = new System.Drawing.Size(330, 35);
            this.btnUpdateNavtex.Text = "Navtex Güncelle";
            this.btnUpdateNavtex.UseVisualStyleBackColor = true;
            this.btnUpdateNavtex.Click += new System.EventHandler(this.btnUpdateNavtex_Click);

            // grpFuel
            this.grpFuel.Controls.Add(this.lblFuelResult);
            this.grpFuel.Controls.Add(this.btnCalculateFuel);
            this.grpFuel.Controls.Add(this.cmbWindDirection);
            this.grpFuel.Controls.Add(this.lblWindDirection);
            this.grpFuel.Controls.Add(this.cmbSeaState);
            this.grpFuel.Controls.Add(this.lblSeaState);
            this.grpFuel.Controls.Add(this.lblETA);
            this.grpFuel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpFuel.Location = new System.Drawing.Point(20, 310);
            this.grpFuel.Name = "grpFuel";
            this.grpFuel.Size = new System.Drawing.Size(740, 150);
            this.grpFuel.Text = "Bölüm 3 & 4: ETA ve Akıllı Yakıt Hesabı";

            // lblETA
            this.lblETA.AutoSize = true;
            this.lblETA.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblETA.Location = new System.Drawing.Point(20, 35);
            this.lblETA.Name = "lblETA";
            this.lblETA.Size = new System.Drawing.Size(183, 21);
            this.lblETA.Text = "ETA (Tahmini Varış): -";

            // lblSeaState
            this.lblSeaState.AutoSize = true;
            this.lblSeaState.Location = new System.Drawing.Point(20, 80);
            this.lblSeaState.Name = "lblSeaState";
            this.lblSeaState.Size = new System.Drawing.Size(102, 19);
            this.lblSeaState.Text = "Deniz Durumu:";

            // cmbSeaState
            this.cmbSeaState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSeaState.FormattingEnabled = true;
            this.cmbSeaState.Items.AddRange(new object[] { "Sakin", "Orta", "Fırtınalı" });
            this.cmbSeaState.Location = new System.Drawing.Point(125, 77);
            this.cmbSeaState.Name = "cmbSeaState";
            this.cmbSeaState.Size = new System.Drawing.Size(120, 25);
            this.cmbSeaState.SelectedIndexChanged += new System.EventHandler(this.cmbSeaState_SelectedIndexChanged);

            // lblWindDirection
            this.lblWindDirection.AutoSize = true;
            this.lblWindDirection.Location = new System.Drawing.Point(260, 80);
            this.lblWindDirection.Name = "lblWindDirection";
            this.lblWindDirection.Size = new System.Drawing.Size(91, 19);
            this.lblWindDirection.Text = "Rüzgar Yönü:";

            // cmbWindDirection
            this.cmbWindDirection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWindDirection.FormattingEnabled = true;
            this.cmbWindDirection.Items.AddRange(new object[] { "Arkadan", "Yandan", "Karşıdan" });
            this.cmbWindDirection.Location = new System.Drawing.Point(360, 77);
            this.cmbWindDirection.Name = "cmbWindDirection";
            this.cmbWindDirection.Size = new System.Drawing.Size(120, 25);
            this.cmbWindDirection.SelectedIndexChanged += new System.EventHandler(this.cmbWindDirection_SelectedIndexChanged);

            // btnCalculateFuel
            this.btnCalculateFuel.Location = new System.Drawing.Point(510, 35);
            this.btnCalculateFuel.Name = "btnCalculateFuel";
            this.btnCalculateFuel.Size = new System.Drawing.Size(210, 45);
            this.btnCalculateFuel.Text = "Yakıt Hesapla";
            this.btnCalculateFuel.UseVisualStyleBackColor = true;
            this.btnCalculateFuel.Click += new System.EventHandler(this.btnCalculateFuel_Click);

            // lblFuelResult
            this.lblFuelResult.AutoSize = true;
            this.lblFuelResult.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblFuelResult.Location = new System.Drawing.Point(510, 95);
            this.lblFuelResult.Name = "lblFuelResult";
            this.lblFuelResult.Size = new System.Drawing.Size(193, 21);
            this.lblFuelResult.Text = "Tahmini Toplam Yakıt: -";

            // grpRiskScore
            this.grpRiskScore.Controls.Add(this.btnAlternatives);
            this.grpRiskScore.Controls.Add(this.cmbLoadBalance);
            this.grpRiskScore.Controls.Add(this.lblLoadBalance);
            this.grpRiskScore.Controls.Add(this.lblRiskResult);
            this.grpRiskScore.Controls.Add(this.btnCalculateRisk);
            this.grpRiskScore.Controls.Add(this.txtCargoLoad);
            this.grpRiskScore.Controls.Add(this.lblCargoLoad);
            this.grpRiskScore.Controls.Add(this.txtCurrentFuel);
            this.grpRiskScore.Controls.Add(this.lblCurrentFuel);
            this.grpRiskScore.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpRiskScore.Location = new System.Drawing.Point(20, 480);
            this.grpRiskScore.Name = "grpRiskScore";
            this.grpRiskScore.Size = new System.Drawing.Size(740, 110);
            this.grpRiskScore.Text = "Bölüm 5: Akıllı Risk Analizi";

            // lblCurrentFuel
            this.lblCurrentFuel.AutoSize = true;
            this.lblCurrentFuel.Location = new System.Drawing.Point(20, 40);
            this.lblCurrentFuel.Name = "lblCurrentFuel";
            this.lblCurrentFuel.Size = new System.Drawing.Size(125, 19);
            this.lblCurrentFuel.Text = "Mevcut Yakıt (Ton):";

            // txtCurrentFuel
            this.txtCurrentFuel.Location = new System.Drawing.Point(150, 37);
            this.txtCurrentFuel.Name = "txtCurrentFuel";
            this.txtCurrentFuel.Size = new System.Drawing.Size(100, 25);

            // lblCargoLoad
            this.lblCargoLoad.AutoSize = true;
            this.lblCargoLoad.Location = new System.Drawing.Point(270, 40);
            this.lblCargoLoad.Name = "lblCargoLoad";
            this.lblCargoLoad.Size = new System.Drawing.Size(115, 19);
            this.lblCargoLoad.Text = "Yük Durumu (%):";

            // txtCargoLoad
            this.txtCargoLoad.Location = new System.Drawing.Point(390, 37);
            this.txtCargoLoad.Name = "txtCargoLoad";
            this.txtCargoLoad.Size = new System.Drawing.Size(80, 25);

            // lblLoadBalance
            this.lblLoadBalance.AutoSize = true;
            this.lblLoadBalance.Location = new System.Drawing.Point(20, 75);
            this.lblLoadBalance.Name = "lblLoadBalance";
            this.lblLoadBalance.Size = new System.Drawing.Size(86, 19);
            this.lblLoadBalance.Text = "Yük Dengesi:";

            // cmbLoadBalance
            this.cmbLoadBalance.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoadBalance.FormattingEnabled = true;
            this.cmbLoadBalance.Items.AddRange(new object[] { "Dengeli", "Sancak Ağır", "İskele Ağır", "Baş/Kıç Ağır" });
            this.cmbLoadBalance.Location = new System.Drawing.Point(150, 72);
            this.cmbLoadBalance.Name = "cmbLoadBalance";
            this.cmbLoadBalance.Size = new System.Drawing.Size(120, 25);

            // btnCalculateRisk
            this.btnCalculateRisk.Location = new System.Drawing.Point(490, 35);
            this.btnCalculateRisk.Name = "btnCalculateRisk";
            this.btnCalculateRisk.Size = new System.Drawing.Size(160, 30);
            this.btnCalculateRisk.Text = "Risk Skoru Hesapla";
            this.btnCalculateRisk.UseVisualStyleBackColor = true;
            this.btnCalculateRisk.Click += new System.EventHandler(this.btnCalculateRisk_Click);

            // lblRiskResult
            this.lblRiskResult.AutoSize = true;
            this.lblRiskResult.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRiskResult.Location = new System.Drawing.Point(660, 40);
            this.lblRiskResult.Name = "lblRiskResult";
            this.lblRiskResult.Size = new System.Drawing.Size(0, 21);

            // btnAlternatives
            this.btnAlternatives.Location = new System.Drawing.Point(490, 70);
            this.btnAlternatives.Name = "btnAlternatives";
            this.btnAlternatives.Size = new System.Drawing.Size(240, 30);
            this.btnAlternatives.Text = "Alternatif Rotalar";
            this.btnAlternatives.UseVisualStyleBackColor = true;
            this.btnAlternatives.Visible = false; // Hidden until calculated
            this.btnAlternatives.Click += new System.EventHandler(this.btnAlternatives_Click);

            // btnClose
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.Location = new System.Drawing.Point(20, 600);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(740, 40);
            this.btnClose.Text = "Kapat";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // btnToggleTheme
            this.btnToggleTheme.Font = new System.Drawing.Font("Segoe UI Emoji", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnToggleTheme.Location = new System.Drawing.Point(720, 10);
            this.btnToggleTheme.Name = "btnToggleTheme";
            this.btnToggleTheme.Size = new System.Drawing.Size(46, 40);
            this.btnToggleTheme.TabIndex = 100;
            this.btnToggleTheme.Text = "🌙";
            this.btnToggleTheme.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleTheme.FlatAppearance.BorderSize = 0;
            this.btnToggleTheme.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggleTheme.UseVisualStyleBackColor = true;
            this.btnToggleTheme.Click += new System.EventHandler(this.btnToggleTheme_Click);

            // AnalysisForm
            this.ClientSize = new System.Drawing.Size(780, 660);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.grpRiskScore);
            this.Controls.Add(this.grpFuel);
            this.Controls.Add(this.grpNavtex);
            this.Controls.Add(this.grpRisks);
            this.Controls.Add(this.lblVoyageInfo);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "AnalysisForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rota Analizi";
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.grpRisks.ResumeLayout(false);
            this.grpRisks.PerformLayout();
            this.grpNavtex.ResumeLayout(false);
            this.grpFuel.ResumeLayout(false);
            this.grpFuel.PerformLayout();
            this.grpRiskScore.ResumeLayout(false);
            this.grpRiskScore.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
