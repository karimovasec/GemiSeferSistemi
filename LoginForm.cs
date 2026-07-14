using System;
using System.Drawing;
using System.Windows.Forms;

namespace GemiSeferSistemi
{
    public partial class LoginForm : Form
    {
        private ComboBox cmbLanguage;

        public LoginForm()
        {
            InitializeComponent();
            ThemeManager.ThemeChanged += ApplyTheme;
            ApplyTheme();
            InitializeLanguageSelector();
            ApplyLocalization();
        }

        private void ApplyTheme()
        {
            this.BackColor = ThemeManager.PrimaryBackground;
            panelTop.BackColor = ThemeManager.TopPanelBackground;
            
            lblTitle.ForeColor = ThemeManager.TextColor;
            lblUsername.ForeColor = ThemeManager.TextColor;
            lblPassword.ForeColor = ThemeManager.TextColor;
            
            txtUsername.BackColor = ThemeManager.TextBoxBackground;
            txtUsername.ForeColor = ThemeManager.TextBoxForeground;
            txtPassword.BackColor = ThemeManager.TextBoxBackground;
            txtPassword.ForeColor = ThemeManager.TextBoxForeground;
            
            btnLogin.BackColor = ThemeManager.ButtonBackground;
            btnLogin.ForeColor = Color.White; // ThemeManager.TextColor wouldn't look good if buttons are dark blue
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Cursor = Cursors.Hand;

            btnExit.BackColor = ThemeManager.ButtonSecondaryBackground;
            btnExit.ForeColor = Color.White;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Cursor = Cursors.Hand;
            
            btnToggleTheme.BackColor = ThemeManager.TopPanelBackground;
            btnToggleTheme.ForeColor = ThemeManager.TextColor;
            btnToggleTheme.Text = ThemeManager.CurrentTheme == AppTheme.Light ? "🌙" : "☀️";
        }

        private void InitializeLanguageSelector()
        {
            cmbLanguage = new ComboBox();
            cmbLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLanguage.Items.AddRange(new object[] { "Türkçe", "English", "Deutsch", "العربية" });
            
            int langIndex = (int)LocalizationManager.CurrentLanguage;
            if (langIndex >= 0 && langIndex < cmbLanguage.Items.Count)
                cmbLanguage.SelectedIndex = langIndex;
            else
                cmbLanguage.SelectedIndex = 0;
            
            cmbLanguage.Size = new Size(100, 25);
            cmbLanguage.Location = new Point(this.ClientSize.Width - 110, 15);
            cmbLanguage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbLanguage.SelectedIndexChanged += CmbLanguage_SelectedIndexChanged;
            
            this.Controls.Add(cmbLanguage);
            cmbLanguage.BringToFront();
        }

        private void CmbLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            LocalizationManager.CurrentLanguage = (LocalizationManager.AppLanguage)cmbLanguage.SelectedIndex;
            ApplyLocalization();
        }

        private void ApplyLocalization()
        {
            lblTitle.Text = LocalizationManager.GetString("LoginTitle");
            lblUsername.Text = LocalizationManager.GetString("Username");
            lblPassword.Text = LocalizationManager.GetString("Password");
            btnLogin.Text = LocalizationManager.GetString("LoginBtn");
            btnExit.Text = LocalizationManager.GetString("ExitBtn");
            this.Text = LocalizationManager.GetString("LoginTitle");
            
            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(btnToggleTheme, LocalizationManager.GetString("ThemeBtn"));
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "admin" && txtPassword.Text == "1234")
            {
                VoyageForm voyageForm = new VoyageForm();
                this.Hide();
                voyageForm.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show(LocalizationManager.GetString("LoginError"), LocalizationManager.GetString("ErrorTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnToggleTheme_Click(object sender, EventArgs e)
        {
            ThemeManager.ToggleTheme();
        }
    }
}
