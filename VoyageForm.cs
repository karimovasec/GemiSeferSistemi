using System;
using System.Drawing;
using System.Windows.Forms;

namespace GemiSeferSistemi
{
    public partial class VoyageForm : Form
    {
        private VoyageData currentVoyage;

        public VoyageForm()
        {
            InitializeComponent();
            ThemeManager.ThemeChanged += ApplyTheme;
            ApplyTheme();
            ApplyLocalization();
        }

        private void ApplyTheme()
        {
            this.BackColor = ThemeManager.PrimaryBackground;
            panelTop.BackColor = ThemeManager.TopPanelBackground;
            lblTitle.ForeColor = ThemeManager.TextColor;
            
            // Labels
            lblVesselName.ForeColor = ThemeManager.TextColor;
            lblDeparture.ForeColor = ThemeManager.TextColor;
            lblArrival.ForeColor = ThemeManager.TextColor;
            lblDistance.ForeColor = ThemeManager.TextColor;
            lblSpeed.ForeColor = ThemeManager.TextColor;
            
            // Textboxes
            txtVesselName.BackColor = ThemeManager.TextBoxBackground;
            txtVesselName.ForeColor = ThemeManager.TextBoxForeground;
            txtDeparture.BackColor = ThemeManager.TextBoxBackground;
            txtDeparture.ForeColor = ThemeManager.TextBoxForeground;
            txtArrival.BackColor = ThemeManager.TextBoxBackground;
            txtArrival.ForeColor = ThemeManager.TextBoxForeground;
            txtDistance.BackColor = ThemeManager.TextBoxBackground;
            txtDistance.ForeColor = ThemeManager.TextBoxForeground;
            txtSpeed.BackColor = ThemeManager.TextBoxBackground;
            txtSpeed.ForeColor = ThemeManager.TextBoxForeground;
            
            // Buttons
            btnSave.BackColor = ThemeManager.ButtonBackground;
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Cursor = Cursors.Hand;

            // Use secondary if disabled, else primary
            btnGoToAnalysis.BackColor = btnGoToAnalysis.Enabled ? ThemeManager.ButtonBackground : ThemeManager.ButtonSecondaryBackground;
            btnGoToAnalysis.ForeColor = Color.White;
            btnGoToAnalysis.FlatStyle = FlatStyle.Flat;
            btnGoToAnalysis.FlatAppearance.BorderSize = 0;
            btnGoToAnalysis.Cursor = Cursors.Hand;

            btnMap.BackColor = ThemeManager.ButtonBackground;
            btnMap.ForeColor = Color.White;
            btnMap.FlatStyle = FlatStyle.Flat;
            btnMap.FlatAppearance.BorderSize = 0;
            btnMap.Cursor = Cursors.Hand;
            
            btnPortInfo.BackColor = ThemeManager.ButtonSecondaryBackground;
            btnPortInfo.ForeColor = Color.White;
            btnPortInfo.FlatStyle = FlatStyle.Flat;
            btnPortInfo.FlatAppearance.BorderSize = 0;
            btnPortInfo.Cursor = Cursors.Hand;
            ToolTip tipPort = new ToolTip();
            tipPort.SetToolTip(btnPortInfo, LocalizationManager.GetString("PortInfoBtn"));
            
            btnToggleTheme.BackColor = ThemeManager.TopPanelBackground;
            btnToggleTheme.ForeColor = ThemeManager.TextColor;
            btnToggleTheme.Text = ThemeManager.CurrentTheme == AppTheme.Light ? "🌙" : "☀️";
            ToolTip t = new ToolTip();
            t.SetToolTip(btnToggleTheme, LocalizationManager.GetString("ThemeBtn"));
            
            // Dashboard
            grpDashboard.ForeColor = ThemeManager.TextColor;
            lblDashRoute.ForeColor = ThemeManager.TextColor;
            lblDashFuel.ForeColor = ThemeManager.TextColor;
            lblDashCargo.ForeColor = ThemeManager.TextColor;
            lblDashRisk.ForeColor = ThemeManager.TextColor;
            lblCargoVal.ForeColor = ThemeManager.TextColor;
            
            // We shouldn't override localized dynamically colored text if we can avoid it.
            // But we can call UpdateDashboard to repaint colored text!
            UpdateDashboard();
        }

        private void ApplyLocalization()
        {
            this.Text = LocalizationManager.GetString("VoyageTitle");
            lblTitle.Text = LocalizationManager.GetString("VoyageTitle");
            lblVesselName.Text = LocalizationManager.GetString("VesselName");
            lblDeparture.Text = LocalizationManager.GetString("DeparturePort");
            lblArrival.Text = LocalizationManager.GetString("ArrivalPort");
            lblDistance.Text = LocalizationManager.GetString("Distance");
            lblSpeed.Text = LocalizationManager.GetString("Speed");
            btnSave.Text = LocalizationManager.GetString("SaveBtn");
            btnGoToAnalysis.Text = LocalizationManager.GetString("AnalysisBtn");
            btnMap.Text = LocalizationManager.GetString("MapBtn");

            // Dashboard
            grpDashboard.Text = LocalizationManager.GetString("DashboardTitle");
            lblDashRoute.Text = LocalizationManager.GetString("DashRoute");
            lblDashFuel.Text = LocalizationManager.GetString("DashFuel");
            lblDashCargo.Text = LocalizationManager.GetString("DashCargo");
            lblDashRisk.Text = LocalizationManager.GetString("DashRisk");

            UpdateDashboard();
        }

        private void UpdateDashboard()
        {
            if (currentVoyage == null || currentVoyage.RiskStatus == string.Empty)
            {
                lblDashRouteValue.Text = LocalizationManager.GetString("AwaitingAnalysis");
                lblDashRouteValue.ForeColor = Color.Gray;

                pbFuelLevel.Value = 0;
                pbCargoLoad.Value = 0;
                lblCargoVal.Text = "0%";

                lblDashRiskValue.Text = LocalizationManager.GetString("AwaitingAnalysis");
                lblDashRiskValue.ForeColor = Color.Gray;
            }
            else
            {
                lblDashRouteValue.Text = $"{currentVoyage.DeparturePort} -> {currentVoyage.ArrivalPort}";
                lblDashRouteValue.ForeColor = Color.DarkSlateBlue;

                // Cargo Load
                int cargoPercent = (int)currentVoyage.CargoLoadPercent;
                if (cargoPercent > 100) cargoPercent = 100;
                if (cargoPercent < 0) cargoPercent = 0;
                pbCargoLoad.Value = cargoPercent;
                lblCargoVal.Text = $"{cargoPercent}%";

                // Fuel Visual Mapper (Clamping to 100 max visually)
                int fuelVal = (int)currentVoyage.CurrentFuelLevel;
                if (fuelVal > pbFuelLevel.Maximum) fuelVal = pbFuelLevel.Maximum;
                if (fuelVal < 0) fuelVal = 0;
                pbFuelLevel.Value = fuelVal;

                // Risk Status
                lblDashRiskValue.Text = currentVoyage.RiskStatus;
                
                string highRiskStr = LocalizationManager.GetString("RiskHigh");
                string mediumRiskStr = LocalizationManager.GetString("RiskMedium");

                if (currentVoyage.RiskStatus == highRiskStr)
                    lblDashRiskValue.ForeColor = Color.DarkRed;
                else if (currentVoyage.RiskStatus == mediumRiskStr)
                    lblDashRiskValue.ForeColor = Color.DarkGoldenrod;
                else
                    lblDashRiskValue.ForeColor = Color.DarkGreen;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtVesselName.Text) || 
                string.IsNullOrWhiteSpace(txtDeparture.Text) ||
                string.IsNullOrWhiteSpace(txtArrival.Text))
            {
                MessageBox.Show(LocalizationManager.GetString("MissingInfo"), LocalizationManager.GetString("MissingInfoTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtDistance.Text, out double distance) || distance <= 0)
            {
                MessageBox.Show(LocalizationManager.GetString("InvalidDistance"), LocalizationManager.GetString("InvalidInfoTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtSpeed.Text, out double speed) || speed <= 0)
            {
                MessageBox.Show(LocalizationManager.GetString("InvalidSpeed"), LocalizationManager.GetString("InvalidInfoTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentVoyage = new VoyageData
            {
                VesselName = txtVesselName.Text,
                DeparturePort = txtDeparture.Text,
                ArrivalPort = txtArrival.Text,
                DistanceNM = distance,
                SpeedKnot = speed
            };

            MessageBox.Show(LocalizationManager.GetString("SaveSuccess"), LocalizationManager.GetString("SuccessTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnGoToAnalysis.Enabled = true;
            ApplyTheme(); // Repaint to fix button color
        }

        private void btnGoToAnalysis_Click(object sender, EventArgs e)
        {
            if (currentVoyage != null)
            {
                AnalysisForm analysisForm = new AnalysisForm(currentVoyage);
                this.Hide();
                analysisForm.ShowDialog();
                ApplyTheme(); // Restore theme in case it was toggled inside AnalysisForm!
                this.Show();
                UpdateDashboard();
            }
        }

        private void btnMap_Click(object sender, EventArgs e)
        {
            MapForm mapForm = new MapForm();
            mapForm.ShowDialog();
        }

        private void btnPortInfo_Click(object sender, EventArgs e)
        {
            string portName = txtArrival.Text.Trim();
            if (string.IsNullOrEmpty(portName))
            {
                MessageBox.Show(LocalizationManager.GetString("PortInputWarning"), LocalizationManager.GetString("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            PortInfoForm pif = new PortInfoForm(portName);
            pif.ShowDialog();
        }

        private void btnToggleTheme_Click(object sender, EventArgs e)
        {
            ThemeManager.ToggleTheme();
        }
    }
}
