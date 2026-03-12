namespace QLSV__QLLH
{
    partial class FormChonChucNang
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnQLSV = new System.Windows.Forms.Button();
            this.btnQLLH = new System.Windows.Forms.Button();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.lblTitle.Location = new System.Drawing.Point(90, 40);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(220, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "CHỌN CHỨC NĂNG";
            //
            // btnQLSV
            //
            this.btnQLSV.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnQLSV.FlatAppearance.BorderSize = 0;
            this.btnQLSV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQLSV.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnQLSV.ForeColor = System.Drawing.Color.White;
            this.btnQLSV.Location = new System.Drawing.Point(50, 110);
            this.btnQLSV.Name = "btnQLSV";
            this.btnQLSV.Size = new System.Drawing.Size(140, 70);
            this.btnQLSV.TabIndex = 1;
            this.btnQLSV.Text = "Quản lý\r\nSinh viên";
            this.btnQLSV.UseVisualStyleBackColor = false;
            this.btnQLSV.Click += new System.EventHandler(this.btnQLSV_Click);
            //
            // btnQLLH
            //
            this.btnQLLH.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.btnQLLH.FlatAppearance.BorderSize = 0;
            this.btnQLLH.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQLLH.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnQLLH.ForeColor = System.Drawing.Color.White;
            this.btnQLLH.Location = new System.Drawing.Point(210, 110);
            this.btnQLLH.Name = "btnQLLH";
            this.btnQLLH.Size = new System.Drawing.Size(140, 70);
            this.btnQLLH.TabIndex = 2;
            this.btnQLLH.Text = "Quản lý\r\nLớp học";
            this.btnQLLH.UseVisualStyleBackColor = false;
            this.btnQLLH.Click += new System.EventHandler(this.btnQLLH_Click);
            //
            // btnDangXuat
            //
            this.btnDangXuat.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnDangXuat.FlatAppearance.BorderSize = 0;
            this.btnDangXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangXuat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDangXuat.ForeColor = System.Drawing.Color.White;
            this.btnDangXuat.Location = new System.Drawing.Point(130, 210);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(140, 40);
            this.btnDangXuat.TabIndex = 3;
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.UseVisualStyleBackColor = false;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            //
            // panelMain
            //
            this.panelMain.BackColor = System.Drawing.Color.White;
            this.panelMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMain.Controls.Add(this.lblTitle);
            this.panelMain.Controls.Add(this.btnQLSV);
            this.panelMain.Controls.Add(this.btnQLLH);
            this.panelMain.Controls.Add(this.btnDangXuat);
            this.panelMain.Location = new System.Drawing.Point(12, 12);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(400, 270);
            this.panelMain.TabIndex = 4;
            //
            // FormChonChucNang
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.ClientSize = new System.Drawing.Size(424, 294);
            this.Controls.Add(this.panelMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FormChonChucNang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chọn chức năng";
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnQLSV;
        private System.Windows.Forms.Button btnQLLH;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Panel panelMain;
    }
}
