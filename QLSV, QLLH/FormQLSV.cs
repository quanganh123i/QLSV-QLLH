using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace QLSV__QLLH
{
    public partial class FormQLSV : Form
    {
        private List<SinhVien> danhSachSV = new List<SinhVien>();

        public FormQLSV()
        {
            InitializeComponent();
            TaoDuLieuMau();
            HienThiDanhSach();
        }

        private void TaoDuLieuMau()
        {
            danhSachSV.Add(new SinhVien("SV001", "Nguyễn Văn A", "CNTT01", "01/01/2003", "Nam"));
            danhSachSV.Add(new SinhVien("SV002", "Trần Thị B", "CNTT01", "15/05/2003", "Nữ"));
            danhSachSV.Add(new SinhVien("SV003", "Lê Văn C", "CNTT02", "20/08/2002", "Nam"));
        }

        private void HienThiDanhSach()
        {
            dgvSinhVien.Rows.Clear();
            foreach (var sv in danhSachSV)
            {
                dgvSinhVien.Rows.Add(sv.MaSV, sv.HoTen, sv.MaLop, sv.NgaySinh, sv.GioiTinh);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text) || string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã SV và Họ tên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (danhSachSV.Any(s => s.MaSV == txtMaSV.Text.Trim()))
            {
                MessageBox.Show("Mã sinh viên đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var sv = new SinhVien(txtMaSV.Text.Trim(), txtHoTen.Text.Trim(), txtMaLop.Text.Trim(),
                txtNgaySinh.Text.Trim(), cboGioiTinh.Text);
            danhSachSV.Add(sv);
            HienThiDanhSach();
            XoaTrangNhap();
            MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string maSV = dgvSinhVien.SelectedRows[0].Cells["colMaSV"].Value?.ToString();
            var sv = danhSachSV.FirstOrDefault(s => s.MaSV == maSV);
            if (sv != null)
            {
                sv.HoTen = txtHoTen.Text.Trim();
                sv.MaLop = txtMaLop.Text.Trim();
                sv.NgaySinh = txtNgaySinh.Text.Trim();
                sv.GioiTinh = cboGioiTinh.Text;
                HienThiDanhSach();
                XoaTrangNhap();
                MessageBox.Show("Cập nhật sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string maSV = dgvSinhVien.SelectedRows[0].Cells["colMaSV"].Value?.ToString();
                danhSachSV.RemoveAll(s => s.MaSV == maSV);
                HienThiDanhSach();
                XoaTrangNhap();
                MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            XoaTrangNhap();
        }

        private void dgvSinhVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSinhVien.SelectedRows.Count > 0)
            {
                var row = dgvSinhVien.SelectedRows[0];
                txtMaSV.Text = row.Cells["colMaSV"].Value?.ToString();
                txtHoTen.Text = row.Cells["colHoTen"].Value?.ToString();
                txtMaLop.Text = row.Cells["colMaLop"].Value?.ToString();
                txtNgaySinh.Text = row.Cells["colNgaySinh"].Value?.ToString();
                cboGioiTinh.Text = row.Cells["colGioiTinh"].Value?.ToString();
            }
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void XoaTrangNhap()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtMaLop.Clear();
            txtNgaySinh.Clear();
            cboGioiTinh.SelectedIndex = -1;
            dgvSinhVien.ClearSelection();
        }
    }

    public class SinhVien
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public string MaLop { get; set; }
        public string NgaySinh { get; set; }
        public string GioiTinh { get; set; }

        public SinhVien(string maSV, string hoTen, string maLop, string ngaySinh, string gioiTinh)
        {
            MaSV = maSV;
            HoTen = hoTen;
            MaLop = maLop;
            NgaySinh = ngaySinh;
            GioiTinh = gioiTinh;
        }
    }
}
