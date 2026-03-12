using System;
using System.Windows.Forms;

namespace QLSV__QLLH
{
    public partial class FormChonChucNang : Form
    {
        public FormChonChucNang()
        {
            InitializeComponent();
        }

        private void btnQLSV_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormQLSV formQLSV = new FormQLSV();
            formQLSV.FormClosed += (s, args) => this.Show();
            formQLSV.Show();
        }

        private void btnQLLH_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormQLLH formQLLH = new FormQLLH();
            formQLLH.FormClosed += (s, args) => this.Show();
            formQLLH.Show();
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormDangNhap formDangNhap = new FormDangNhap();
            formDangNhap.FormClosed += (s, args) => this.Close();
            formDangNhap.Show();
        }
    }
}
