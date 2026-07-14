namespace GemiSeferSistemi
{
    partial class VoyageForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblVesselName;
        private System.Windows.Forms.TextBox txtVesselName;
        private System.Windows.Forms.Label lblDeparture;
        private System.Windows.Forms.TextBox txtDeparture;
        private System.Windows.Forms.Label lblArrival;
        private System.Windows.Forms.TextBox txtArrival;
        private System.Windows.Forms.Label lblDistance;
        private System.Windows.Forms.TextBox txtDistance;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.TextBox txtSpeed;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnGoToAnalysis;
        private System.Windows.Forms.Button btnMap;
        private System.Windows.Forms.Button btnPortInfo;

        // Dashboard
        private System.Windows.Forms.GroupBox grpDashboard;
        private System.Windows.Forms.Label lblDashRoute;
        private System.Windows.Forms.Label lblDashRouteValue;
        private System.Windows.Forms.Label lblDashFuel;
        private System.Windows.Forms.ProgressBar pbFuelLevel;
        private System.Windows.Forms.Label lblDashCargo;
        private System.Windows.Forms.ProgressBar pbCargoLoad;
        private System.Windows.Forms.Label lblCargoVal;
        private System.Windows.Forms.Label lblDashRisk;
        private System.Windows.Forms.Label lblDashRiskValue;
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
            this.lblVesselName = new System.Windows.Forms.Label();
            this.txtVesselName = new System.Windows.Forms.TextBox();
            this.lblDeparture = new System.Windows.Forms.Label();
            this.txtDeparture = new System.Windows.Forms.TextBox();
            this.lblArrival = new System.Windows.Forms.Label();
            this.txtArrival = new System.Windows.Forms.TextBox();
            this.lblDistance = new System.Windows.Forms.Label();
            this.txtDistance = new System.Windows.Forms.TextBox();
            this.lblSpeed = new System.Windows.Forms.Label();
            this.txtSpeed = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnGoToAnalysis = new System.Windows.Forms.Button();
            this.btnMap = new System.Windows.Forms.Button();
            this.btnPortInfo = new System.Windows.Forms.Button();
            
            this.grpDashboard = new System.Windows.Forms.GroupBox();
            this.lblDashRoute = new System.Windows.Forms.Label();
            this.lblDashRouteValue = new System.Windows.Forms.Label();
            this.lblDashFuel = new System.Windows.Forms.Label();
            this.pbFuelLevel = new System.Windows.Forms.ProgressBar();
            this.lblDashCargo = new System.Windows.Forms.Label();
            this.pbCargoLoad = new System.Windows.Forms.ProgressBar();
            this.lblCargoVal = new System.Windows.Forms.Label();
            this.lblDashRisk = new System.Windows.Forms.Label();
            this.lblDashRiskValue = new System.Windows.Forms.Label();
            this.btnToggleTheme = new System.Windows.Forms.Button();
            
            this.panelTop.SuspendLayout();
            this.grpDashboard.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.btnToggleTheme);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(850, 60);
            this.panelTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.Location = new System.Drawing.Point(12, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(144, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Sefer Bilgileri";
            // 
            // lblVesselName
            // 
            this.lblVesselName.AutoSize = true;
            this.lblVesselName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblVesselName.Location = new System.Drawing.Point(50, 80);
            this.lblVesselName.Name = "lblVesselName";
            this.lblVesselName.Size = new System.Drawing.Size(65, 17);
            this.lblVesselName.TabIndex = 1;
            this.lblVesselName.Text = "Gemi Adı:";
            // 
            // txtVesselName
            // 
            this.txtVesselName.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtVesselName.Location = new System.Drawing.Point(53, 100);
            this.txtVesselName.Name = "txtVesselName";
            this.txtVesselName.Size = new System.Drawing.Size(350, 27);
            this.txtVesselName.TabIndex = 2;
            // 
            // lblDeparture
            // 
            this.lblDeparture.AutoSize = true;
            this.lblDeparture.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDeparture.Location = new System.Drawing.Point(50, 140);
            this.lblDeparture.Name = "lblDeparture";
            this.lblDeparture.Size = new System.Drawing.Size(87, 17);
            this.lblDeparture.TabIndex = 3;
            this.lblDeparture.Text = "Kalkış Limanı:";
            // 
            // txtDeparture
            // 
            this.txtDeparture.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtDeparture.Location = new System.Drawing.Point(53, 160);
            this.txtDeparture.Name = "txtDeparture";
            this.txtDeparture.Size = new System.Drawing.Size(160, 27);
            this.txtDeparture.TabIndex = 4;
            // 
            // lblArrival
            // 
            this.lblArrival.AutoSize = true;
            this.lblArrival.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblArrival.Location = new System.Drawing.Point(240, 140);
            this.lblArrival.Name = "lblArrival";
            this.lblArrival.Size = new System.Drawing.Size(82, 17);
            this.lblArrival.TabIndex = 5;
            this.lblArrival.Text = "Varış Limanı:";
            // 
            // txtArrival
            // 
            this.txtArrival.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtArrival.Location = new System.Drawing.Point(243, 160);
            this.txtArrival.Name = "txtArrival";
            this.txtArrival.Size = new System.Drawing.Size(120, 27);
            this.txtArrival.TabIndex = 6;
            // 
            // btnPortInfo
            // 
            this.btnPortInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnPortInfo.Location = new System.Drawing.Point(370, 160);
            this.btnPortInfo.Name = "btnPortInfo";
            this.btnPortInfo.Size = new System.Drawing.Size(33, 27);
            this.btnPortInfo.TabIndex = 101;
            this.btnPortInfo.Text = "i";
            this.btnPortInfo.UseVisualStyleBackColor = true;
            this.btnPortInfo.Click += new System.EventHandler(this.btnPortInfo_Click);
            // 
            // lblDistance
            // 
            this.lblDistance.AutoSize = true;
            this.lblDistance.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDistance.Location = new System.Drawing.Point(50, 200);
            this.lblDistance.Name = "lblDistance";
            this.lblDistance.Size = new System.Drawing.Size(126, 17);
            this.lblDistance.TabIndex = 7;
            this.lblDistance.Text = "Mesafe (Deniz Mili):";
            // 
            // txtDistance
            // 
            this.txtDistance.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtDistance.Location = new System.Drawing.Point(53, 220);
            this.txtDistance.Name = "txtDistance";
            this.txtDistance.Size = new System.Drawing.Size(160, 27);
            this.txtDistance.TabIndex = 8;
            // 
            // lblSpeed
            // 
            this.lblSpeed.AutoSize = true;
            this.lblSpeed.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSpeed.Location = new System.Drawing.Point(240, 200);
            this.lblSpeed.Name = "lblSpeed";
            this.lblSpeed.Size = new System.Drawing.Size(130, 17);
            this.lblSpeed.TabIndex = 9;
            this.lblSpeed.Text = "Ortalama Hız (Knot):";
            // 
            // txtSpeed
            // 
            this.txtSpeed.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtSpeed.Location = new System.Drawing.Point(243, 220);
            this.txtSpeed.Name = "txtSpeed";
            this.txtSpeed.Size = new System.Drawing.Size(160, 27);
            this.txtSpeed.TabIndex = 10;
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnSave.Location = new System.Drawing.Point(53, 280);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(350, 40);
            this.btnSave.TabIndex = 11;
            this.btnSave.Text = "Seferi Kaydet";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnGoToAnalysis
            // 
            this.btnGoToAnalysis.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnGoToAnalysis.Location = new System.Drawing.Point(53, 330);
            this.btnGoToAnalysis.Name = "btnGoToAnalysis";
            this.btnGoToAnalysis.Size = new System.Drawing.Size(350, 40);
            this.btnGoToAnalysis.TabIndex = 12;
            this.btnGoToAnalysis.Text = "Rota Analizi Sayfasına Git";
            this.btnGoToAnalysis.UseVisualStyleBackColor = true;
            this.btnGoToAnalysis.Click += new System.EventHandler(this.btnGoToAnalysis_Click);
            // 
            // btnMap
            // 
            this.btnMap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnMap.Location = new System.Drawing.Point(53, 380);
            this.btnMap.Name = "btnMap";
            this.btnMap.Size = new System.Drawing.Size(350, 40);
            this.btnMap.TabIndex = 13;
            this.btnMap.Text = "Dünya Haritası";
            this.btnMap.UseVisualStyleBackColor = true;
            this.btnMap.Click += new System.EventHandler(this.btnMap_Click);

            // 
            // grpDashboard
            // 
            this.grpDashboard.Controls.Add(this.lblDashRiskValue);
            this.grpDashboard.Controls.Add(this.lblDashRisk);
            this.grpDashboard.Controls.Add(this.lblCargoVal);
            this.grpDashboard.Controls.Add(this.pbCargoLoad);
            this.grpDashboard.Controls.Add(this.lblDashCargo);
            this.grpDashboard.Controls.Add(this.pbFuelLevel);
            this.grpDashboard.Controls.Add(this.lblDashFuel);
            this.grpDashboard.Controls.Add(this.lblDashRouteValue);
            this.grpDashboard.Controls.Add(this.lblDashRoute);
            this.grpDashboard.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.grpDashboard.Location = new System.Drawing.Point(440, 80);
            this.grpDashboard.Name = "grpDashboard";
            this.grpDashboard.Size = new System.Drawing.Size(380, 340);
            this.grpDashboard.TabIndex = 14;
            this.grpDashboard.TabStop = false;
            this.grpDashboard.Text = "Sistem Dashboard";
            
            // lblDashRoute
            this.lblDashRoute.AutoSize = true;
            this.lblDashRoute.Location = new System.Drawing.Point(20, 40);
            this.lblDashRoute.Name = "lblDashRoute";
            this.lblDashRoute.Size = new System.Drawing.Size(100, 20);
            this.lblDashRoute.Text = "Rota Durumu:";
            
            // lblDashRouteValue
            this.lblDashRouteValue.AutoSize = true;
            this.lblDashRouteValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblDashRouteValue.Location = new System.Drawing.Point(20, 65);
            this.lblDashRouteValue.Name = "lblDashRouteValue";
            this.lblDashRouteValue.Size = new System.Drawing.Size(147, 20);
            this.lblDashRouteValue.Text = "Analiz Bekleniyor...";
            
            // lblDashFuel
            this.lblDashFuel.AutoSize = true;
            this.lblDashFuel.Location = new System.Drawing.Point(20, 110);
            this.lblDashFuel.Name = "lblDashFuel";
            this.lblDashFuel.Size = new System.Drawing.Size(101, 20);
            this.lblDashFuel.Text = "Yakıt Seviyesi:";
            
            // pbFuelLevel
            this.pbFuelLevel.Location = new System.Drawing.Point(20, 135);
            this.pbFuelLevel.Name = "pbFuelLevel";
            this.pbFuelLevel.Size = new System.Drawing.Size(340, 25);
            this.pbFuelLevel.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            
            // lblDashCargo
            this.lblDashCargo.AutoSize = true;
            this.lblDashCargo.Location = new System.Drawing.Point(20, 180);
            this.lblDashCargo.Name = "lblDashCargo";
            this.lblDashCargo.Size = new System.Drawing.Size(155, 20);
            this.lblDashCargo.Text = "Yük (Kargo) Doluluğu:";
            
            // pbCargoLoad
            this.pbCargoLoad.Location = new System.Drawing.Point(20, 205);
            this.pbCargoLoad.Name = "pbCargoLoad";
            this.pbCargoLoad.Size = new System.Drawing.Size(280, 25);
            this.pbCargoLoad.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            
            // lblCargoVal
            this.lblCargoVal.AutoSize = true;
            this.lblCargoVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCargoVal.Location = new System.Drawing.Point(310, 208);
            this.lblCargoVal.Name = "lblCargoVal";
            this.lblCargoVal.Size = new System.Drawing.Size(33, 19);
            this.lblCargoVal.Text = "0%";
            
            // lblDashRisk
            this.lblDashRisk.AutoSize = true;
            this.lblDashRisk.Location = new System.Drawing.Point(20, 255);
            this.lblDashRisk.Name = "lblDashRisk";
            this.lblDashRisk.Size = new System.Drawing.Size(91, 20);
            this.lblDashRisk.Text = "Mevcut Risk:";
            
            // lblDashRiskValue
            this.lblDashRiskValue.AutoSize = true;
            this.lblDashRiskValue.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblDashRiskValue.Location = new System.Drawing.Point(20, 280);
            this.lblDashRiskValue.Name = "lblDashRiskValue";
            this.lblDashRiskValue.Size = new System.Drawing.Size(184, 25);
            this.lblDashRiskValue.Text = "Analiz Bekleniyor...";

            // 
            // btnToggleTheme
            // 
            this.btnToggleTheme.Font = new System.Drawing.Font("Segoe UI Emoji", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnToggleTheme.Location = new System.Drawing.Point(790, 10);
            this.btnToggleTheme.Name = "btnToggleTheme";
            this.btnToggleTheme.Size = new System.Drawing.Size(46, 40);
            this.btnToggleTheme.TabIndex = 15;
            this.btnToggleTheme.Text = "🌙";
            this.btnToggleTheme.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleTheme.FlatAppearance.BorderSize = 0;
            this.btnToggleTheme.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggleTheme.UseVisualStyleBackColor = true;
            this.btnToggleTheme.Click += new System.EventHandler(this.btnToggleTheme_Click);

            // VoyageForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 460);
            this.Controls.Add(this.grpDashboard);
            this.Controls.Add(this.btnMap);
            this.Controls.Add(this.btnGoToAnalysis);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtSpeed);
            this.Controls.Add(this.lblSpeed);
            this.Controls.Add(this.txtDistance);
            this.Controls.Add(this.lblDistance);
            this.Controls.Add(this.btnPortInfo);
            this.Controls.Add(this.txtArrival);
            this.Controls.Add(this.lblArrival);
            this.Controls.Add(this.txtDeparture);
            this.Controls.Add(this.lblDeparture);
            this.Controls.Add(this.txtVesselName);
            this.Controls.Add(this.lblVesselName);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "VoyageForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sefer Bilgileri";
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.grpDashboard.ResumeLayout(false);
            this.grpDashboard.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
