namespace GemiSeferSistemi
{
    partial class RouteSuggestionForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Button btnToggleTheme;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnClose;

        // Cards
        private System.Windows.Forms.Panel pnlOriginal;
        private System.Windows.Forms.Label lblOriginalTitle;
        private System.Windows.Forms.Label lblOriginalDistance;
        private System.Windows.Forms.Label lblOriginalRisk;
        private System.Windows.Forms.Button btnSelectOriginal;

        private System.Windows.Forms.Panel pnlBalanced;
        private System.Windows.Forms.Label lblBalancedTitle;
        private System.Windows.Forms.Label lblBalancedDistance;
        private System.Windows.Forms.Label lblBalancedRisk;
        private System.Windows.Forms.Button btnSelectBalanced;

        private System.Windows.Forms.Panel pnlSafest;
        private System.Windows.Forms.Label lblSafestTitle;
        private System.Windows.Forms.Label lblSafestDistance;
        private System.Windows.Forms.Label lblSafestRisk;
        private System.Windows.Forms.Button btnSelectSafest;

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
            this.btnToggleTheme = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlOriginal = new System.Windows.Forms.Panel();
            this.lblOriginalTitle = new System.Windows.Forms.Label();
            this.lblOriginalDistance = new System.Windows.Forms.Label();
            this.lblOriginalRisk = new System.Windows.Forms.Label();
            this.btnSelectOriginal = new System.Windows.Forms.Button();
            this.pnlBalanced = new System.Windows.Forms.Panel();
            this.lblBalancedTitle = new System.Windows.Forms.Label();
            this.lblBalancedDistance = new System.Windows.Forms.Label();
            this.lblBalancedRisk = new System.Windows.Forms.Label();
            this.btnSelectBalanced = new System.Windows.Forms.Button();
            this.pnlSafest = new System.Windows.Forms.Panel();
            this.lblSafestTitle = new System.Windows.Forms.Label();
            this.lblSafestDistance = new System.Windows.Forms.Label();
            this.lblSafestRisk = new System.Windows.Forms.Label();
            this.btnSelectSafest = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            this.pnlOriginal.SuspendLayout();
            this.pnlBalanced.SuspendLayout();
            this.pnlSafest.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.btnToggleTheme);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(900, 60);
            this.panelTop.TabIndex = 0;
            // 
            // btnToggleTheme
            // 
            this.btnToggleTheme.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggleTheme.FlatAppearance.BorderSize = 0;
            this.btnToggleTheme.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleTheme.Font = new System.Drawing.Font("Segoe UI Emoji", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnToggleTheme.Location = new System.Drawing.Point(840, 10);
            this.btnToggleTheme.Name = "btnToggleTheme";
            this.btnToggleTheme.Size = new System.Drawing.Size(46, 40);
            this.btnToggleTheme.TabIndex = 100;
            this.btnToggleTheme.Text = "🌙";
            this.btnToggleTheme.UseVisualStyleBackColor = true;
            this.btnToggleTheme.Click += new System.EventHandler(this.btnToggleTheme_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.Location = new System.Drawing.Point(12, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(252, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Akıllı Rota Önerme Sistemi";
            // 
            // btnClose
            // 
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnClose.Location = new System.Drawing.Point(20, 360);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(860, 40);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Kapat / İptal";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pnlOriginal
            // 
            this.pnlOriginal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOriginal.Controls.Add(this.lblOriginalTitle);
            this.pnlOriginal.Controls.Add(this.lblOriginalDistance);
            this.pnlOriginal.Controls.Add(this.lblOriginalRisk);
            this.pnlOriginal.Controls.Add(this.btnSelectOriginal);
            this.pnlOriginal.Location = new System.Drawing.Point(20, 90);
            this.pnlOriginal.Name = "pnlOriginal";
            this.pnlOriginal.Size = new System.Drawing.Size(260, 240);
            this.pnlOriginal.TabIndex = 1;
            // 
            // lblOriginalTitle
            // 
            this.lblOriginalTitle.AutoSize = true;
            this.lblOriginalTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblOriginalTitle.Location = new System.Drawing.Point(15, 20);
            this.lblOriginalTitle.Name = "lblOriginalTitle";
            this.lblOriginalTitle.Size = new System.Drawing.Size(183, 21);
            this.lblOriginalTitle.TabIndex = 0;
            this.lblOriginalTitle.Text = "Orijinal Rota (En Kısa)";
            // 
            // lblOriginalDistance
            // 
            this.lblOriginalDistance.AutoSize = true;
            this.lblOriginalDistance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblOriginalDistance.Location = new System.Drawing.Point(15, 75);
            this.lblOriginalDistance.Name = "lblOriginalDistance";
            this.lblOriginalDistance.Size = new System.Drawing.Size(91, 19);
            this.lblOriginalDistance.TabIndex = 1;
            this.lblOriginalDistance.Text = "Mesafe: - NM";
            // 
            // lblOriginalRisk
            // 
            this.lblOriginalRisk.AutoSize = true;
            this.lblOriginalRisk.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblOriginalRisk.Location = new System.Drawing.Point(15, 120);
            this.lblOriginalRisk.Name = "lblOriginalRisk";
            this.lblOriginalRisk.Size = new System.Drawing.Size(117, 20);
            this.lblOriginalRisk.TabIndex = 2;
            this.lblOriginalRisk.Text = "Beklenen Risk: ";
            // 
            // btnSelectOriginal
            // 
            this.btnSelectOriginal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSelectOriginal.FlatAppearance.BorderSize = 0;
            this.btnSelectOriginal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelectOriginal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnSelectOriginal.Location = new System.Drawing.Point(20, 180);
            this.btnSelectOriginal.Name = "btnSelectOriginal";
            this.btnSelectOriginal.Size = new System.Drawing.Size(220, 35);
            this.btnSelectOriginal.TabIndex = 3;
            this.btnSelectOriginal.Text = "Seç";
            this.btnSelectOriginal.UseVisualStyleBackColor = true;
            this.btnSelectOriginal.Click += new System.EventHandler(this.btnSelectOriginal_Click);
            // 
            // pnlBalanced
            // 
            this.pnlBalanced.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBalanced.Controls.Add(this.lblBalancedTitle);
            this.pnlBalanced.Controls.Add(this.lblBalancedDistance);
            this.pnlBalanced.Controls.Add(this.lblBalancedRisk);
            this.pnlBalanced.Controls.Add(this.btnSelectBalanced);
            this.pnlBalanced.Location = new System.Drawing.Point(320, 90);
            this.pnlBalanced.Name = "pnlBalanced";
            this.pnlBalanced.Size = new System.Drawing.Size(260, 240);
            this.pnlBalanced.TabIndex = 2;
            // 
            // lblBalancedTitle
            // 
            this.lblBalancedTitle.AutoSize = true;
            this.lblBalancedTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblBalancedTitle.Location = new System.Drawing.Point(15, 20);
            this.lblBalancedTitle.Name = "lblBalancedTitle";
            this.lblBalancedTitle.Size = new System.Drawing.Size(196, 21);
            this.lblBalancedTitle.TabIndex = 0;
            this.lblBalancedTitle.Text = "Dengeli Rota (Orta Yol)";
            // 
            // lblBalancedDistance
            // 
            this.lblBalancedDistance.AutoSize = true;
            this.lblBalancedDistance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblBalancedDistance.Location = new System.Drawing.Point(15, 75);
            this.lblBalancedDistance.Name = "lblBalancedDistance";
            this.lblBalancedDistance.Size = new System.Drawing.Size(91, 19);
            this.lblBalancedDistance.TabIndex = 1;
            this.lblBalancedDistance.Text = "Mesafe: - NM";
            // 
            // lblBalancedRisk
            // 
            this.lblBalancedRisk.AutoSize = true;
            this.lblBalancedRisk.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblBalancedRisk.Location = new System.Drawing.Point(15, 120);
            this.lblBalancedRisk.Name = "lblBalancedRisk";
            this.lblBalancedRisk.Size = new System.Drawing.Size(117, 20);
            this.lblBalancedRisk.TabIndex = 2;
            this.lblBalancedRisk.Text = "Beklenen Risk: ";
            // 
            // btnSelectBalanced
            // 
            this.btnSelectBalanced.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSelectBalanced.FlatAppearance.BorderSize = 0;
            this.btnSelectBalanced.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelectBalanced.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnSelectBalanced.Location = new System.Drawing.Point(20, 180);
            this.btnSelectBalanced.Name = "btnSelectBalanced";
            this.btnSelectBalanced.Size = new System.Drawing.Size(220, 35);
            this.btnSelectBalanced.TabIndex = 3;
            this.btnSelectBalanced.Text = "Seç";
            this.btnSelectBalanced.UseVisualStyleBackColor = true;
            this.btnSelectBalanced.Click += new System.EventHandler(this.btnSelectBalanced_Click);
            // 
            // pnlSafest
            // 
            this.pnlSafest.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSafest.Controls.Add(this.lblSafestTitle);
            this.pnlSafest.Controls.Add(this.lblSafestDistance);
            this.pnlSafest.Controls.Add(this.lblSafestRisk);
            this.pnlSafest.Controls.Add(this.btnSelectSafest);
            this.pnlSafest.Location = new System.Drawing.Point(620, 90);
            this.pnlSafest.Name = "pnlSafest";
            this.pnlSafest.Size = new System.Drawing.Size(260, 240);
            this.pnlSafest.TabIndex = 3;
            // 
            // lblSafestTitle
            // 
            this.lblSafestTitle.AutoSize = true;
            this.lblSafestTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSafestTitle.Location = new System.Drawing.Point(15, 20);
            this.lblSafestTitle.Name = "lblSafestTitle";
            this.lblSafestTitle.Size = new System.Drawing.Size(211, 21);
            this.lblSafestTitle.TabIndex = 0;
            this.lblSafestTitle.Text = "Güvenli Rota (En Az Risk)";
            // 
            // lblSafestDistance
            // 
            this.lblSafestDistance.AutoSize = true;
            this.lblSafestDistance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSafestDistance.Location = new System.Drawing.Point(15, 75);
            this.lblSafestDistance.Name = "lblSafestDistance";
            this.lblSafestDistance.Size = new System.Drawing.Size(91, 19);
            this.lblSafestDistance.TabIndex = 1;
            this.lblSafestDistance.Text = "Mesafe: - NM";
            // 
            // lblSafestRisk
            // 
            this.lblSafestRisk.AutoSize = true;
            this.lblSafestRisk.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSafestRisk.Location = new System.Drawing.Point(15, 120);
            this.lblSafestRisk.Name = "lblSafestRisk";
            this.lblSafestRisk.Size = new System.Drawing.Size(117, 20);
            this.lblSafestRisk.TabIndex = 2;
            this.lblSafestRisk.Text = "Beklenen Risk: ";
            // 
            // btnSelectSafest
            // 
            this.btnSelectSafest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSelectSafest.FlatAppearance.BorderSize = 0;
            this.btnSelectSafest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelectSafest.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnSelectSafest.Location = new System.Drawing.Point(20, 180);
            this.btnSelectSafest.Name = "btnSelectSafest";
            this.btnSelectSafest.Size = new System.Drawing.Size(220, 35);
            this.btnSelectSafest.TabIndex = 3;
            this.btnSelectSafest.Text = "Seç";
            this.btnSelectSafest.UseVisualStyleBackColor = true;
            this.btnSelectSafest.Click += new System.EventHandler(this.btnSelectSafest_Click);
            // 
            // RouteSuggestionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 430);
            this.Controls.Add(this.pnlSafest);
            this.Controls.Add(this.pnlBalanced);
            this.Controls.Add(this.pnlOriginal);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "RouteSuggestionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Akıllı Rota Önerme Sistemi";
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.pnlOriginal.ResumeLayout(false);
            this.pnlOriginal.PerformLayout();
            this.pnlBalanced.ResumeLayout(false);
            this.pnlBalanced.PerformLayout();
            this.pnlSafest.ResumeLayout(false);
            this.pnlSafest.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
