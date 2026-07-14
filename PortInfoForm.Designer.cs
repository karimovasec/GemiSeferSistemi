namespace GemiSeferSistemi
{
    partial class PortInfoForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Button btnToggleTheme;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnClose;

        private System.Windows.Forms.Label lblPortName;
        private System.Windows.Forms.GroupBox grpInfo;
        
        private System.Windows.Forms.Label lblCongestionTitle;
        private System.Windows.Forms.Label lblCongestionValue;
        private System.Windows.Forms.ProgressBar pbCongestion;
        
        private System.Windows.Forms.Label lblWaitTimeTitle;
        private System.Windows.Forms.Label lblWaitTimeValue;
        
        private System.Windows.Forms.Label lblRiskTitle;
        private System.Windows.Forms.Label lblRiskValue;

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
            this.lblPortName = new System.Windows.Forms.Label();
            this.grpInfo = new System.Windows.Forms.GroupBox();
            this.lblCongestionTitle = new System.Windows.Forms.Label();
            this.lblCongestionValue = new System.Windows.Forms.Label();
            this.pbCongestion = new System.Windows.Forms.ProgressBar();
            this.lblWaitTimeTitle = new System.Windows.Forms.Label();
            this.lblWaitTimeValue = new System.Windows.Forms.Label();
            this.lblRiskTitle = new System.Windows.Forms.Label();
            this.lblRiskValue = new System.Windows.Forms.Label();
            this.panelTop.SuspendLayout();
            this.grpInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.btnToggleTheme);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(400, 60);
            this.panelTop.TabIndex = 0;
            // 
            // btnToggleTheme
            // 
            this.btnToggleTheme.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggleTheme.FlatAppearance.BorderSize = 0;
            this.btnToggleTheme.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleTheme.Font = new System.Drawing.Font("Segoe UI Emoji", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnToggleTheme.Location = new System.Drawing.Point(340, 10);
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
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.Location = new System.Drawing.Point(12, 17);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(188, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Liman Bilgi Sistemi";
            // 
            // lblPortName
            // 
            this.lblPortName.AutoSize = true;
            this.lblPortName.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPortName.Location = new System.Drawing.Point(20, 80);
            this.lblPortName.Name = "lblPortName";
            this.lblPortName.Size = new System.Drawing.Size(147, 30);
            this.lblPortName.TabIndex = 1;
            this.lblPortName.Text = "Port Name...";
            // 
            // grpInfo
            // 
            this.grpInfo.Controls.Add(this.lblRiskValue);
            this.grpInfo.Controls.Add(this.lblRiskTitle);
            this.grpInfo.Controls.Add(this.lblWaitTimeValue);
            this.grpInfo.Controls.Add(this.lblWaitTimeTitle);
            this.grpInfo.Controls.Add(this.pbCongestion);
            this.grpInfo.Controls.Add(this.lblCongestionValue);
            this.grpInfo.Controls.Add(this.lblCongestionTitle);
            this.grpInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.grpInfo.Location = new System.Drawing.Point(20, 120);
            this.grpInfo.Name = "grpInfo";
            this.grpInfo.Size = new System.Drawing.Size(350, 220);
            this.grpInfo.TabIndex = 2;
            this.grpInfo.TabStop = false;
            // 
            // lblCongestionTitle
            // 
            this.lblCongestionTitle.AutoSize = true;
            this.lblCongestionTitle.Location = new System.Drawing.Point(20, 30);
            this.lblCongestionTitle.Name = "lblCongestionTitle";
            this.lblCongestionTitle.Size = new System.Drawing.Size(117, 19);
            this.lblCongestionTitle.TabIndex = 0;
            this.lblCongestionTitle.Text = "Liman Yoğunluğu:";
            // 
            // lblCongestionValue
            // 
            this.lblCongestionValue.AutoSize = true;
            this.lblCongestionValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCongestionValue.Location = new System.Drawing.Point(280, 30);
            this.lblCongestionValue.Name = "lblCongestionValue";
            this.lblCongestionValue.Size = new System.Drawing.Size(29, 19);
            this.lblCongestionValue.TabIndex = 1;
            this.lblCongestionValue.Text = "0%";
            // 
            // pbCongestion
            // 
            this.pbCongestion.Location = new System.Drawing.Point(20, 55);
            this.pbCongestion.Name = "pbCongestion";
            this.pbCongestion.Size = new System.Drawing.Size(305, 20);
            this.pbCongestion.TabIndex = 2;
            // 
            // lblWaitTimeTitle
            // 
            this.lblWaitTimeTitle.AutoSize = true;
            this.lblWaitTimeTitle.Location = new System.Drawing.Point(20, 100);
            this.lblWaitTimeTitle.Name = "lblWaitTimeTitle";
            this.lblWaitTimeTitle.Size = new System.Drawing.Size(107, 19);
            this.lblWaitTimeTitle.TabIndex = 3;
            this.lblWaitTimeTitle.Text = "Bekleme Süresi:";
            // 
            // lblWaitTimeValue
            // 
            this.lblWaitTimeValue.AutoSize = true;
            this.lblWaitTimeValue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblWaitTimeValue.Location = new System.Drawing.Point(20, 125);
            this.lblWaitTimeValue.Name = "lblWaitTimeValue";
            this.lblWaitTimeValue.Size = new System.Drawing.Size(56, 21);
            this.lblWaitTimeValue.TabIndex = 4;
            this.lblWaitTimeValue.Text = "0 Saat";
            // 
            // lblRiskTitle
            // 
            this.lblRiskTitle.AutoSize = true;
            this.lblRiskTitle.Location = new System.Drawing.Point(20, 165);
            this.lblRiskTitle.Name = "lblRiskTitle";
            this.lblRiskTitle.Size = new System.Drawing.Size(130, 19);
            this.lblRiskTitle.TabIndex = 5;
            this.lblRiskTitle.Text = "Liman Risk Durumu:";
            // 
            // lblRiskValue
            // 
            this.lblRiskValue.AutoSize = true;
            this.lblRiskValue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblRiskValue.Location = new System.Drawing.Point(20, 190);
            this.lblRiskValue.Name = "lblRiskValue";
            this.lblRiskValue.Size = new System.Drawing.Size(58, 21);
            this.lblRiskValue.TabIndex = 6;
            this.lblRiskValue.Text = "Düşük";
            // 
            // btnClose
            // 
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnClose.Location = new System.Drawing.Point(20, 360);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(350, 40);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Kapat";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // PortInfoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 420);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.grpInfo);
            this.Controls.Add(this.lblPortName);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PortInfoForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Liman Bilgi Sistemi";
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.grpInfo.ResumeLayout(false);
            this.grpInfo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
