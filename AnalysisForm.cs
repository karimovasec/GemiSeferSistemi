using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GemiSeferSistemi
{
    public partial class AnalysisForm : Form
    {
        private VoyageData voyage;
        private double baseFuelPerHour = 10.0; // 10 ton saat başına örnek tüketim
        private double lastCalculatedFuel = 0;
        private bool isInitializing = false;

        public AnalysisForm(VoyageData voyageData)
        {
            this.voyage = voyageData;
            InitializeComponent();
            ThemeManager.ThemeChanged += ApplyTheme;
            ApplyTheme();
            ApplyLocalization();
            LoadVoyageInfo();
        }

        private void ApplyTheme()
        {
            this.BackColor = ThemeManager.PrimaryBackground;
            panelTop.BackColor = ThemeManager.TopPanelBackground;
            lblTitle.ForeColor = ThemeManager.TextColor;
            lblVoyageInfo.ForeColor = ThemeManager.TextColor;
            
            // GroupBoxes
            grpRisks.ForeColor = ThemeManager.TextColor;
            grpNavtex.ForeColor = ThemeManager.TextColor;
            grpFuel.ForeColor = ThemeManager.TextColor;
            grpRiskScore.ForeColor = ThemeManager.TextColor;
            
            // Textboxes
            txtCurrentFuel.BackColor = ThemeManager.TextBoxBackground;
            txtCurrentFuel.ForeColor = ThemeManager.TextBoxForeground;
            txtCargoLoad.BackColor = ThemeManager.TextBoxBackground;
            txtCargoLoad.ForeColor = ThemeManager.TextBoxForeground;
            
            // Text Colors for specific labels inside GroupBoxes might need to be explicitly set
            // Since GroupBox.ForeColor cascades down, we generally don't need to specify every label unless dynamically overridden (like lblFuelResult)
            
            // Buttons
            btnUpdateNavtex.BackColor = ThemeManager.ButtonSecondaryBackground;
            btnUpdateNavtex.ForeColor = Color.White;
            btnUpdateNavtex.FlatStyle = FlatStyle.Flat;
            btnUpdateNavtex.FlatAppearance.BorderSize = 0;
            btnUpdateNavtex.Cursor = Cursors.Hand;

            btnCalculateFuel.BackColor = ThemeManager.ButtonBackground;
            btnCalculateFuel.ForeColor = Color.White;
            btnCalculateFuel.FlatStyle = FlatStyle.Flat;
            btnCalculateFuel.FlatAppearance.BorderSize = 0;
            btnCalculateFuel.Cursor = Cursors.Hand;
            
            btnCalculateRisk.BackColor = ThemeManager.ButtonBackground;
            btnCalculateRisk.ForeColor = Color.White;
            btnCalculateRisk.FlatStyle = FlatStyle.Flat;
            btnCalculateRisk.FlatAppearance.BorderSize = 0;
            btnCalculateRisk.Cursor = Cursors.Hand;
            
            btnAlternatives.BackColor = ThemeManager.ButtonSecondaryBackground;
            btnAlternatives.ForeColor = Color.White;
            btnAlternatives.FlatStyle = FlatStyle.Flat;
            btnAlternatives.FlatAppearance.BorderSize = 0;
            btnAlternatives.Cursor = Cursors.Hand;
            
            btnClose.BackColor = Color.FromArgb(180, 80, 80); // Keep close red always
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Cursor = Cursors.Hand;
            
            btnToggleTheme.BackColor = ThemeManager.TopPanelBackground;
            btnToggleTheme.ForeColor = ThemeManager.TextColor;
            btnToggleTheme.Text = ThemeManager.CurrentTheme == AppTheme.Light ? "🌙" : "☀️";
            ToolTip t = new ToolTip();
            t.SetToolTip(btnToggleTheme, LocalizationManager.GetString("ThemeBtn"));
        }

        private void ApplyLocalization()
        {
            isInitializing = true;
            this.Text = LocalizationManager.GetString("AnalysisTitle");
            lblTitle.Text = LocalizationManager.GetString("AnalysisTitle");
            grpRisks.Text = LocalizationManager.GetString("Section1Risks");
            chkRisk1.Text = LocalizationManager.GetString("Risk1");
            chkRisk2.Text = LocalizationManager.GetString("Risk2");
            chkRisk3.Text = LocalizationManager.GetString("Risk3");
            chkRisk4.Text = LocalizationManager.GetString("Risk4");
            
            grpNavtex.Text = LocalizationManager.GetString("Section2Navtex");
            btnUpdateNavtex.Text = LocalizationManager.GetString("NavtexUpdateBtn");
            
            grpFuel.Text = LocalizationManager.GetString("Section3Fuel");
            lblSeaState.Text = LocalizationManager.GetString("SeaStateLabel");
            lblWindDirection.Text = LocalizationManager.GetString("WindDirectionLabel");
            btnCalculateFuel.Text = LocalizationManager.GetString("CalculateFuelBtn");
            
            grpRiskScore.Text = LocalizationManager.GetString("Section5Risk");
            lblCurrentFuel.Text = LocalizationManager.GetString("CurrentFuel");
            lblCargoLoad.Text = LocalizationManager.GetString("CargoLoad");
            lblLoadBalance.Text = LocalizationManager.GetString("LoadBalanceLbl");
            btnCalculateRisk.Text = LocalizationManager.GetString("CalculateRiskBtn");
            btnAlternatives.Text = LocalizationManager.GetString("AlternativesBtn");
            
            btnClose.Text = LocalizationManager.GetString("CloseBtn");
            
            int seaIdx = cmbSeaState.SelectedIndex;
            int windIdx = cmbWindDirection.SelectedIndex;
            
            cmbSeaState.Items.Clear();
            cmbSeaState.Items.AddRange(new object[] { 
                LocalizationManager.GetString("SeaState0"), 
                LocalizationManager.GetString("SeaState1"), 
                LocalizationManager.GetString("SeaState2") 
            });
            cmbSeaState.SelectedIndex = seaIdx >= 0 ? seaIdx : 0;
            
            cmbWindDirection.Items.Clear();
            cmbWindDirection.Items.AddRange(new object[] {
                LocalizationManager.GetString("Wind0"),
                LocalizationManager.GetString("Wind1"),
                LocalizationManager.GetString("Wind2")
            });
            cmbWindDirection.SelectedIndex = windIdx >= 0 ? windIdx : 0;
            
            int balIdx = cmbLoadBalance.SelectedIndex;
            cmbLoadBalance.Items.Clear();
            cmbLoadBalance.Items.AddRange(new object[] {
                LocalizationManager.GetString("LoadBalanced"),
                LocalizationManager.GetString("LoadStarboardHeavy"),
                LocalizationManager.GetString("LoadPortHeavy"),
                LocalizationManager.GetString("LoadForeAftHeavy")
            });
            cmbLoadBalance.SelectedIndex = balIdx >= 0 ? balIdx : 0;
            
            isInitializing = false;
        }

        private void LoadVoyageInfo()
        {
            lblVoyageInfo.Text = string.Format(LocalizationManager.GetString("VoyageInfoFormat"), 
                voyage.DeparturePort, voyage.ArrivalPort, voyage.VesselName, voyage.DistanceNM, voyage.SpeedKnot);
            
            // ETA Calculation
            double totalHours = voyage.DistanceNM / voyage.SpeedKnot;
            int hours = (int)Math.Floor(totalHours);
            int minutes = (int)((totalHours - hours) * 60);

            lblETA.Text = $"{LocalizationManager.GetString("ETAPrefix")} {hours} {LocalizationManager.GetString("Hour")} {minutes} {LocalizationManager.GetString("Minute")}";
        }

        private void chkRisks_CheckedChanged(object sender, EventArgs e)
        {
            lstRiskSummary.Items.Clear();
            if (chkRisk1.Checked) lstRiskSummary.Items.Add(chkRisk1.Text);
            if (chkRisk2.Checked) lstRiskSummary.Items.Add(chkRisk2.Text);
            if (chkRisk3.Checked) lstRiskSummary.Items.Add(chkRisk3.Text);
            if (chkRisk4.Checked) lstRiskSummary.Items.Add(chkRisk4.Text);
        }

        private void btnUpdateNavtex_Click(object sender, EventArgs e)
        {
            lstNavtex.Items.Clear();
            lstNavtex.Items.Add(LocalizationManager.GetString("NavtexMsg1"));
            lstNavtex.Items.Add(LocalizationManager.GetString("NavtexMsg2"));
            lstNavtex.Items.Add(LocalizationManager.GetString("NavtexMsg3"));
            MessageBox.Show(LocalizationManager.GetString("NavtexSuccessMsg"), LocalizationManager.GetString("InfoTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCalculateFuel_Click(object sender, EventArgs e)
        {
            double totalHours = voyage.DistanceNM / voyage.SpeedKnot;
            
            double seaStateMultiplier = 1.0;
            if (cmbSeaState.SelectedIndex == 1) seaStateMultiplier = 1.2;
            else if (cmbSeaState.SelectedIndex == 2) seaStateMultiplier = 1.5;

            double windMultiplier = 1.0;
            if (cmbWindDirection.SelectedIndex == 1) windMultiplier = 0.9;
            else if (cmbWindDirection.SelectedIndex == 2) windMultiplier = 1.1;

            double estimatedFuel = totalHours * baseFuelPerHour * seaStateMultiplier * windMultiplier;
            lastCalculatedFuel = estimatedFuel;

            lblFuelResult.Text = $"{LocalizationManager.GetString("TotalFuelPrefix")} {estimatedFuel:F2} {LocalizationManager.GetString("Ton")}";
            lblFuelResult.ForeColor = Color.DarkGreen;
        }

        private void btnCalculateRisk_Click(object sender, EventArgs e)
        {
            if (lastCalculatedFuel <= 0)
            {
                MessageBox.Show(LocalizationManager.GetString("RiskNeedsFuelCalc"), LocalizationManager.GetString("InfoTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtCurrentFuel.Text, out double currentFuel) || !double.TryParse(txtCargoLoad.Text, out double cargoLoad))
            {
                MessageBox.Show(LocalizationManager.GetString("RiskInvalidInput"), LocalizationManager.GetString("InfoTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int riskScore = 0;
            
            // Hava Durumu Etkisi (Sea State)
            if (cmbSeaState.SelectedIndex == 1) riskScore += 10;
            else if (cmbSeaState.SelectedIndex == 2) riskScore += 20;

            // Rüzgar Etkisi
            if (cmbWindDirection.SelectedIndex == 2) riskScore += 10; // Karşıdan
            else if (cmbWindDirection.SelectedIndex == 0) riskScore += 5; // Yandan

            // Yük Etkisi (Capacity Exceeded)
            if (cargoLoad > 100)
            {
                // Immediate Error! Capacity cannot exceed 100%
                MessageBox.Show(LocalizationManager.GetString("CapExceededMsg"), LocalizationManager.GetString("CapExceededTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Force an astronomically high risk or just abort
                riskScore += 500; 
            }
            else if (cargoLoad >= 80) riskScore += 20;
            else if (cargoLoad >= 50) riskScore += 10;
            
            // Dengesizlik Etkisi (Load Balance)
            if (cmbLoadBalance.SelectedIndex > 0) // Anything other than "Balanced"
            {
                riskScore += 40;
                MessageBox.Show(LocalizationManager.GetString("UnbalancedMsg"), LocalizationManager.GetString("UnbalancedTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Yakıt Etkisi
            if (currentFuel < lastCalculatedFuel)
            {
                riskScore += 100; // Yeterli yakıt yoksa direkt kırmızı
            }
            else if (currentFuel < lastCalculatedFuel * 1.20)
            {
                // %20 safety factor yoksa sarı/ortaya iter
                riskScore += 40;
            }

            // Sonuçları yazdır
            if (riskScore <= 30)
            {
                lblRiskResult.Text = LocalizationManager.GetString("RiskLow");
                lblRiskResult.ForeColor = Color.DarkGreen;
                this.voyage.RiskStatus = LocalizationManager.GetString("RiskLow");
            }
            else if (riskScore <= 60)
            {
                lblRiskResult.Text = LocalizationManager.GetString("RiskMedium");
                lblRiskResult.ForeColor = Color.DarkGoldenrod;
                this.voyage.RiskStatus = LocalizationManager.GetString("RiskMedium");
            }
            else
            {
                lblRiskResult.Text = LocalizationManager.GetString("RiskHigh");
                lblRiskResult.ForeColor = Color.DarkRed;
                this.voyage.RiskStatus = LocalizationManager.GetString("RiskHigh");
            }

            // Voyage modeline kaydet (Dashboard için)
            // Fuel percent (estimated / current_capacity) limit it to 100 max visually, but for the true value:
            // Let's store pure percent for progress bar.
            // Wait, we can just store the raw values and calculate percent in the dashboard.
            this.voyage.CurrentFuelLevel = currentFuel; 
            this.voyage.CargoLoadPercent = cargoLoad;

            // Explicit Warnings
            if (currentFuel < lastCalculatedFuel)
            {
                MessageBox.Show(LocalizationManager.GetString("AlertLowFuel"), LocalizationManager.GetString("WarnTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (riskScore > 60)
            {
                MessageBox.Show(LocalizationManager.GetString("AlertHighRisk"), LocalizationManager.GetString("WarnTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            
            // Show Alternative button if risk is Medium or High
            if (riskScore > 30)
            {
                btnAlternatives.Visible = true;
            }
            else
            {
                btnAlternatives.Visible = false;
            }
        }
        
        private void btnAlternatives_Click(object sender, EventArgs e)
        {
            RouteSuggestionForm rsf = new RouteSuggestionForm(this.voyage);
            rsf.ShowDialog();
            
            if (rsf.RouteChanged)
            {
                // Unhide alternatives, since voyage distance has changed, we should re-calculate fuel.
                // Or just show a message.
                MessageBox.Show("Rota güncellendi! Lütfen YAKIT analizinizi yeni mesafeye göre baştan yapın (Hesapla butonlarına tekrar basın).", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnAlternatives.Visible = false;
                lastCalculatedFuel = 0;
                lblFuelResult.Text = "Tahmini Toplam Yakıt: -";
                lblRiskResult.Text = string.Empty;
                LoadVoyageInfo();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbSeaState_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isInitializing) return;
            if (cmbSeaState.SelectedIndex == 2) // Fırtınalı
            {
                MessageBox.Show(LocalizationManager.GetString("WeatherWarnStorm"), LocalizationManager.GetString("InfoTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void cmbWindDirection_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isInitializing) return;
            if (cmbWindDirection.SelectedIndex == 2) // Karşıdan
            {
                MessageBox.Show(LocalizationManager.GetString("WeatherWarnWind"), LocalizationManager.GetString("InfoTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnToggleTheme_Click(object sender, EventArgs e)
        {
            ThemeManager.ToggleTheme();
        }
    }
}
