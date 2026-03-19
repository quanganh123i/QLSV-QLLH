using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLSV__QLLH
{
    public partial class FormQLSV : Form
    {
        public FormQLSV()
        {
            InitializeComponent();
            HienThiDanhSach();
        }

        private void HienThiDanhSach()
        {
            dgvSinhVien.Rows.Clear();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(
                       "SELECT MaSV, HoTen, MaLop, CONVERT(varchar(10), NgaySinh, 103) AS NgaySinh, GioiTinh FROM SinhVien", conn))
            {
                DataTable dt = new DataTable();

                try
                {
                    da.Fill(dt);
                    foreach (DataRow row in dt.Rows)
                    {
                        dgvSinhVien.Rows.Add(
                            row["MaSV"],
                            row["HoTen"],
                            row["MaLop"],
                            row["NgaySinh"],
                            row["GioiTinh"]);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải danh sách sinh viên:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text) || string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã SV và Họ tên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                       "INSERT INTO SinhVien (MaSV, HoTen, MaLop, NgaySinh, GioiTinh) " +
                       "VALUES (@MaSV, @HoTen, @MaLop, @NgaySinh, @GioiTinh)", conn))
            {
                cmd.Parameters.AddWithValue("@MaSV", txtMaSV.Text.Trim());
                cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text.Trim());
                cmd.Parameters.AddWithValue("@MaLop", txtMaLop.Text.Trim());

                DateTime ngaySinh;
                if (!DateTime.TryParse(txtNgaySinh.Text, out ngaySinh))
                {
                    MessageBox.Show("Ngày sinh không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                cmd.Parameters.AddWithValue("@NgaySinh", ngaySinh);
                cmd.Parameters.AddWithValue("@GioiTinh", cboGioiTinh.Text);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    HienThiDanhSach();
                    XoaTrangNhap();
                    MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (SqlException ex) when (ex.Number == 2627)
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi thêm sinh viên:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maSV = dgvSinhVien.SelectedRows[0].Cells["colMaSV"].Value?.ToString();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                       "UPDATE SinhVien SET HoTen = @HoTen, MaLop = @MaLop, NgaySinh = @NgaySinh, GioiTinh = @GioiTinh " +
                       "WHERE MaSV = @MaSV", conn))
            {
                cmd.Parameters.AddWithValue("@MaSV", maSV);
                cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text.Trim());
                cmd.Parameters.AddWithValue("@MaLop", txtMaLop.Text.Trim());

                DateTime ngaySinh;
                if (!DateTime.TryParse(txtNgaySinh.Text, out ngaySinh))
                {
                    MessageBox.Show("Ngày sinh không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                cmd.Parameters.AddWithValue("@NgaySinh", ngaySinh);
                cmd.Parameters.AddWithValue("@GioiTinh", cboGioiTinh.Text);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    HienThiDanhSach();
                    XoaTrangNhap();
                    MessageBox.Show("Cập nhật sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi cập nhật sinh viên:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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

                using (SqlConnection conn = DatabaseHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand("DELETE FROM SinhVien WHERE MaSV = @MaSV", conn))
                {
                    cmd.Parameters.AddWithValue("@MaSV", maSV);

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        HienThiDanhSach();
                        XoaTrangNhap();
                        MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi xóa sinh viên:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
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
}
