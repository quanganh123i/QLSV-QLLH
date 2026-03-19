using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLSV__QLLH
{
    public partial class FormQLLH : Form
    {
        public FormQLLH()
        {
            InitializeComponent();
            HienThiDanhSach();
        }

        private void HienThiDanhSach()
        {
            dgvLopHoc.Rows.Clear();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(
                       "SELECT MaLop, TenLop, Khoa, SiSo FROM LopHoc", conn))
            {
                DataTable dt = new DataTable();

                try
                {
                    da.Fill(dt);
                    foreach (DataRow row in dt.Rows)
                    {
                        dgvLopHoc.Rows.Add(
                            row["MaLop"],
                            row["TenLop"],
                            row["Khoa"],
                            row["SiSo"]);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải danh sách lớp học:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLop.Text) || string.IsNullOrWhiteSpace(txtTenLop.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã lớp và Tên lớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int siSo = 0;
            int.TryParse(txtSiSo.Text, out siSo);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                       "INSERT INTO LopHoc (MaLop, TenLop, Khoa, SiSo) " +
                       "VALUES (@MaLop, @TenLop, @Khoa, @SiSo)", conn))
            {
                cmd.Parameters.AddWithValue("@MaLop", txtMaLop.Text.Trim());
                cmd.Parameters.AddWithValue("@TenLop", txtTenLop.Text.Trim());
                cmd.Parameters.AddWithValue("@Khoa", txtKhoa.Text.Trim());
                cmd.Parameters.AddWithValue("@SiSo", siSo);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    HienThiDanhSach();
                    XoaTrangNhap();
                    MessageBox.Show("Thêm lớp học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (SqlException ex) when (ex.Number == 2627)
                {
                    MessageBox.Show("Mã lớp đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi thêm lớp học:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvLopHoc.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn lớp cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string maLop = dgvLopHoc.SelectedRows[0].Cells["colMaLop"].Value?.ToString();

            int siSo = 0;
            int.TryParse(txtSiSo.Text, out siSo);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                       "UPDATE LopHoc SET TenLop = @TenLop, Khoa = @Khoa, SiSo = @SiSo WHERE MaLop = @MaLop", conn))
            {
                cmd.Parameters.AddWithValue("@MaLop", maLop);
                cmd.Parameters.AddWithValue("@TenLop", txtTenLop.Text.Trim());
                cmd.Parameters.AddWithValue("@Khoa", txtKhoa.Text.Trim());
                cmd.Parameters.AddWithValue("@SiSo", siSo);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    HienThiDanhSach();
                    XoaTrangNhap();
                    MessageBox.Show("Cập nhật lớp học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi cập nhật lớp học:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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

                using (SqlConnection conn = DatabaseHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand("DELETE FROM LopHoc WHERE MaLop = @MaLop", conn))
                {
                    cmd.Parameters.AddWithValue("@MaLop", maLop);

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        HienThiDanhSach();
                        XoaTrangNhap();
                        MessageBox.Show("Xóa lớp học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi xóa lớp học:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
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
}
