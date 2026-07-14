using System;
using System.Drawing;
using System.Windows.Forms;

namespace GemiSeferSistemi
{
    public partial class RouteSuggestionForm : Form
    {
        private VoyageData voyage;
        public bool RouteChanged { get; private set; } = false;

        public RouteSuggestionForm(VoyageData voyageData)
        {
            this.voyage = voyageData;
            InitializeComponent();
            ThemeManager.ThemeChanged += ApplyTheme;
            ApplyTheme();
            ApplyLocalization();
            PopulateData();
        }

        private void ApplyTheme()
        {
            this.BackColor = ThemeManager.PrimaryBackground;
            panelTop.BackColor = ThemeManager.TopPanelBackground;
            lblTitle.ForeColor = ThemeManager.TextColor;

            // Panels
            pnlOriginal.BackColor = ThemeManager.PrimaryBackground;
            pnlBalanced.BackColor = ThemeManager.PrimaryBackground;
            pnlSafest.BackColor = ThemeManager.PrimaryBackground;

            // Texts inside panels
            lblOriginalTitle.ForeColor = ThemeManager.TextColor;
            lblOriginalDistance.ForeColor = ThemeManager.TextColor;
            // Risk label has custom rigid color
            
            lblBalancedTitle.ForeColor = ThemeManager.TextColor;
            lblBalancedDistance.ForeColor = ThemeManager.TextColor;
            
            lblSafestTitle.ForeColor = ThemeManager.TextColor;
            lblSafestDistance.ForeColor = ThemeManager.TextColor;

            // Buttons
            btnSelectOriginal.BackColor = ThemeManager.ButtonBackground;
            btnSelectOriginal.ForeColor = Color.White;
            btnSelectBalanced.BackColor = ThemeManager.ButtonBackground;
            btnSelectBalanced.ForeColor = Color.White;
            btnSelectSafest.BackColor = ThemeManager.ButtonBackground;
            btnSelectSafest.ForeColor = Color.White;

            btnClose.BackColor = ThemeManager.ButtonSecondaryBackground;
            btnClose.ForeColor = Color.White;
            
            btnToggleTheme.BackColor = ThemeManager.TopPanelBackground;
            btnToggleTheme.ForeColor = ThemeManager.TextColor;
            btnToggleTheme.Text = ThemeManager.CurrentTheme == AppTheme.Light ? "🌙" : "☀️";
        }

        private void ApplyLocalization()
        {
            this.Text = LocalizationManager.GetString("RouteAlternativesTitle");
            lblTitle.Text = LocalizationManager.GetString("RouteAlternativesTitle");
            
            lblOriginalTitle.Text = LocalizationManager.GetString("RouteOriginal");
            lblBalancedTitle.Text = LocalizationManager.GetString("RouteBalanced");
            lblSafestTitle.Text = LocalizationManager.GetString("RouteSafest");
            
            btnSelectOriginal.Text = LocalizationManager.GetString("RouteSelectBtn");
            btnSelectBalanced.Text = LocalizationManager.GetString("RouteSelectBtn");
            btnSelectSafest.Text = LocalizationManager.GetString("RouteSelectBtn");

            btnClose.Text = LocalizationManager.GetString("CloseBtn");
        }

        private void PopulateData()
        {
            string distPrefix = LocalizationManager.GetString("RouteDistance");
            string riskPrefix = LocalizationManager.GetString("RouteRisk");

            // Option 1: Original
            lblOriginalDistance.Text = $"{distPrefix} {voyage.DistanceNM:F1} NM";
            lblOriginalRisk.Text = $"{riskPrefix} {voyage.RiskStatus}";
            string highRisk = LocalizationManager.GetString("RiskHigh");
            string medRisk = LocalizationManager.GetString("RiskMedium");
            string lowRisk = LocalizationManager.GetString("RiskLow");

            if (voyage.RiskStatus == highRisk) lblOriginalRisk.ForeColor = Color.DarkRed;
            else if (voyage.RiskStatus == medRisk) lblOriginalRisk.ForeColor = Color.DarkGoldenrod;
            else lblOriginalRisk.ForeColor = Color.DarkGreen;

            // Option 2: Balanced (+10% distance)
            double balancedDist = voyage.DistanceNM * 1.10;
            lblBalancedDistance.Text = $"{distPrefix} {balancedDist:F1} NM";
            lblBalancedRisk.Text = $"{riskPrefix} {medRisk}";
            lblBalancedRisk.ForeColor = Color.DarkGoldenrod;

            // Option 3: Safest (+20% distance)
            double safestDist = voyage.DistanceNM * 1.20;
            lblSafestDistance.Text = $"{distPrefix} {safestDist:F1} NM";
            lblSafestRisk.Text = $"{riskPrefix} {lowRisk}";
            lblSafestRisk.ForeColor = Color.DarkGreen;
        }

        private void btnToggleTheme_Click(object sender, EventArgs e)
        {
            ThemeManager.ToggleTheme();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSelectOriginal_Click(object sender, EventArgs e)
        {
            voyage.SelectedRouteType = LocalizationManager.GetString("RouteOriginal");
            // Values remain unchanged
            RouteChanged = true;
            this.Close();
        }

        private void btnSelectBalanced_Click(object sender, EventArgs e)
        {
            voyage.SelectedRouteType = LocalizationManager.GetString("RouteBalanced");
            voyage.DistanceNM *= 1.10;
            voyage.RiskStatus = LocalizationManager.GetString("RiskMedium");
            RouteChanged = true;
            this.Close();
        }

        private void btnSelectSafest_Click(object sender, EventArgs e)
        {
            voyage.SelectedRouteType = LocalizationManager.GetString("RouteSafest");
            voyage.DistanceNM *= 1.20;
            voyage.RiskStatus = LocalizationManager.GetString("RiskLow");
            RouteChanged = true;
            this.Close();
        }
    }
}
