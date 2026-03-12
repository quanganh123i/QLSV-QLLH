using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace QLSV__QLLH
{
    public partial class FormQLLH : Form
    {
        private List<LopHoc> danhSachLop = new List<LopHoc>();

        public FormQLLH()
        {
            InitializeComponent();
            TaoDuLieuMau();
            HienThiDanhSach();
        }

        private void TaoDuLieuMau()
        {
            danhSachLop.Add(new LopHoc("CNTT01", "Công nghệ thông tin 01", "K20", 45));
            danhSachLop.Add(new LopHoc("CNTT02", "Công nghệ thông tin 02", "K20", 42));
            danhSachLop.Add(new LopHoc("KT01", "Kế toán 01", "K20", 40));
        }

        private void HienThiDanhSach()
        {
            dgvLopHoc.Rows.Clear();
            foreach (var lop in danhSachLop)
            {
                dgvLopHoc.Rows.Add(lop.MaLop, lop.TenLop, lop.Khoa, lop.SiSo);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLop.Text) || string.IsNullOrWhiteSpace(txtTenLop.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã lớp và Tên lớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (danhSachLop.Any(l => l.MaLop == txtMaLop.Text.Trim()))
            {
                MessageBox.Show("Mã lớp đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int siSo = 0;
            int.TryParse(txtSiSo.Text, out siSo);
            var lop = new LopHoc(txtMaLop.Text.Trim(), txtTenLop.Text.Trim(), txtKhoa.Text.Trim(), siSo);
            danhSachLop.Add(lop);
            HienThiDanhSach();
            XoaTrangNhap();
            MessageBox.Show("Thêm lớp học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvLopHoc.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn lớp cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string maLop = dgvLopHoc.SelectedRows[0].Cells["colMaLop"].Value?.ToString();
            var lop = danhSachLop.FirstOrDefault(l => l.MaLop == maLop);
            if (lop != null)
            {
                lop.TenLop = txtTenLop.Text.Trim();
                lop.Khoa = txtKhoa.Text.Trim();
                int siSo = 0;
                int.TryParse(txtSiSo.Text, out siSo);
                lop.SiSo = siSo;
                HienThiDanhSach();
                XoaTrangNhap();
                MessageBox.Show("Cập nhật lớp học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvLopHoc.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn lớp cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa lớp này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string maLop = dgvLopHoc.SelectedRows[0].Cells["colMaLop"].Value?.ToString();
                danhSachLop.RemoveAll(l => l.MaLop == maLop);
                HienThiDanhSach();
                XoaTrangNhap();
                MessageBox.Show("Xóa lớp học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            XoaTrangNhap();
        }

        private void dgvLopHoc_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLopHoc.SelectedRows.Count > 0)
            {
                var row = dgvLopHoc.SelectedRows[0];
                txtMaLop.Text = row.Cells["colMaLop"].Value?.ToString();
                txtTenLop.Text = row.Cells["colTenLop"].Value?.ToString();
                txtKhoa.Text = row.Cells["colKhoa"].Value?.ToString();
                txtSiSo.Text = row.Cells["colSiSo"].Value?.ToString();
            }
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void XoaTrangNhap()
        {
            txtMaLop.Clear();
            txtTenLop.Clear();
            txtKhoa.Clear();
            txtSiSo.Clear();
            dgvLopHoc.ClearSelection();
        }
    }

    public class LopHoc
    {
        public string MaLop { get; set; }
        public string TenLop { get; set; }
        public string Khoa { get; set; }
        public int SiSo { get; set; }

        public LopHoc(string maLop, string tenLop, string khoa, int siSo)
        {
            MaLop = maLop;
            TenLop = tenLop;
            Khoa = khoa;
            SiSo = siSo;
        }
    }
}
