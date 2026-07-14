using System;
using System.Drawing;
using System.Windows.Forms;

namespace GemiSeferSistemi
{
    public partial class PortInfoForm : Form
    {
        private string portName;

        public PortInfoForm(string portName)
        {
            this.portName = portName;
            InitializeComponent();
            ThemeManager.ThemeChanged += ApplyTheme;
            ApplyTheme();
            ApplyLocalization();
            SimulatePortData();
        }

        private void ApplyTheme()
        {
            this.BackColor = ThemeManager.PrimaryBackground;
            panelTop.BackColor = ThemeManager.TopPanelBackground;
            lblTitle.ForeColor = ThemeManager.TextColor;

            lblPortName.ForeColor = ThemeManager.TextColor;
            grpInfo.ForeColor = ThemeManager.TextColor;

            lblCongestionTitle.ForeColor = ThemeManager.TextColor;
            lblWaitTimeTitle.ForeColor = ThemeManager.TextColor;
            lblRiskTitle.ForeColor = ThemeManager.TextColor;
            
            // value colors are dynamically set, but textcolor is fallback
            btnClose.BackColor = ThemeManager.ButtonSecondaryBackground;
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            
            btnToggleTheme.BackColor = ThemeManager.TopPanelBackground;
            btnToggleTheme.ForeColor = ThemeManager.TextColor;
            btnToggleTheme.Text = ThemeManager.CurrentTheme == AppTheme.Light ? "🌙" : "☀️";
        }

        private void ApplyLocalization()
        {
            this.Text = LocalizationManager.GetString("PortInfoTitle");
            lblTitle.Text = LocalizationManager.GetString("PortInfoTitle");
            lblPortName.Text = portName.ToUpper();
            
            lblCongestionTitle.Text = LocalizationManager.GetString("PortCongestion");
            lblWaitTimeTitle.Text = LocalizationManager.GetString("PortWaitTime");
            lblRiskTitle.Text = LocalizationManager.GetString("PortRisk");
            btnClose.Text = LocalizationManager.GetString("CloseBtn");
        }

        private void SimulatePortData()
        {
            // Deterministik simulasyon
            Random rand = new Random(portName.ToLower().GetHashCode());
            
            int congestion = rand.Next(10, 100);
            pbCongestion.Value = congestion;
            lblCongestionValue.Text = $"%{congestion}";

            if (congestion > 85) lblCongestionValue.ForeColor = Color.DarkRed;
            else if (congestion > 50) lblCongestionValue.ForeColor = Color.DarkGoldenrod;
            else lblCongestionValue.ForeColor = Color.DarkGreen;

            int waitTimeHours = (int)(congestion * 0.5 * rand.NextDouble() + rand.Next(0, 10));
            lblWaitTimeValue.Text = $"{waitTimeHours} Saat";
            if (waitTimeHours > 24) lblWaitTimeValue.ForeColor = Color.DarkRed;
            else if (waitTimeHours > 10) lblWaitTimeValue.ForeColor = Color.DarkGoldenrod;
            else lblWaitTimeValue.ForeColor = Color.DarkGreen;

            int riskRoll = rand.Next(1, 101);
            if (riskRoll > 80)
            {
                lblRiskValue.Text = LocalizationManager.GetString("RiskHigh");
                lblRiskValue.ForeColor = Color.DarkRed;
            }
            else if (riskRoll > 40)
            {
                lblRiskValue.Text = LocalizationManager.GetString("RiskMedium");
                lblRiskValue.ForeColor = Color.DarkGoldenrod;
            }
            else
            {
                lblRiskValue.Text = LocalizationManager.GetString("RiskLow");
                lblRiskValue.ForeColor = Color.DarkGreen;
            }
        }

        private void btnToggleTheme_Click(object sender, EventArgs e)
        {
            ThemeManager.ToggleTheme();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
