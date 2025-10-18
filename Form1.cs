using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using LAB06_QLSV.Models;

namespace LAB06_QLSV
{
    public partial class Form1 : Form
    {
        Model1 db = new Model1();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadKhoa();
            LoadSinhVien();
        }

        private void LoadKhoa()
        {
            cboKhoa.DataSource = db.Faculties.ToList();
            cboKhoa.DisplayMember = "FacultyName";
            cboKhoa.ValueMember = "FacultyID";
        }

        private void LoadSinhVien()
        {
            dgvSinhVien.DataSource = db.Students
                .Select(s => new
                {
                    s.StudentID,
                    s.FullName,
                    s.AverageScore,
                    s.Faculty.FacultyName
                }).ToList();
        }

        private void ResetForm()
        {
            txtMSSV.Clear();
            txtTen.Clear();
            txtDiem.Clear();
            cboKhoa.SelectedIndex = 0;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string id = txtMSSV.Text.Trim();
                string name = txtTen.Text.Trim();
                string scoreText = txtDiem.Text.Trim();

                if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(scoreText))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

                if (id.Length != 10)
                {
                    MessageBox.Show("Mã số sinh viên phải có 10 ký tự!");
                    return;
                }

                if (!double.TryParse(scoreText, out double score))
                {
                    MessageBox.Show("Điểm trung bình phải là số!");
                    return;
                }

                if (score < 0 || score > 10)
                {
                    MessageBox.Show("Điểm trung bình phải nằm trong khoảng 0–10!");
                    return;
                }

                if (cboKhoa.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn khoa!");
                    return;
                }

                if (db.Students.Any(s => s.StudentID == id))
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại!");
                    return;
                }

                Student sv = new Student
                {
                    StudentID = id,
                    FullName = name,
                    AverageScore = score,
                    FacultyID = cboKhoa.SelectedValue.ToString()
                };

                db.Students.Add(sv);
                db.SaveChanges();

                MessageBox.Show("Thêm mới dữ liệu thành công!");

                LoadSinhVien();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm sinh viên: " + ex.Message);
            }
        }


        private void btnSua_Click(object sender, EventArgs e)
        {
            string id = txtMSSV.Text.Trim();
            var sv = db.Students.Find(id);

            if (sv == null)
            {
                MessageBox.Show("Không tìm thấy MSSV cần sửa!");
                return;
            }

            if (!double.TryParse(txtDiem.Text.Trim(), out double score))
            {
                MessageBox.Show("Điểm trung bình phải là số!");
                return;
            }

            sv.FullName = txtTen.Text.Trim();
            sv.AverageScore = score;
            sv.FacultyID = cboKhoa.SelectedValue.ToString();
            db.SaveChanges();

            MessageBox.Show("Cập nhật dữ liệu thành công!");
            LoadSinhVien();
            ResetForm();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string id = txtMSSV.Text.Trim();
            var sv = db.Students.Find(id);

            if (sv == null)
            {
                MessageBox.Show("Không tìm thấy MSSV cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa sinh viên này không?",
                "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                db.Students.Remove(sv);
                db.SaveChanges();
                MessageBox.Show("Xóa sinh viên thành công!");
                LoadSinhVien();
                ResetForm();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMSSV.Text = dgvSinhVien.Rows[e.RowIndex].Cells["StudentID"].Value.ToString();
                txtTen.Text = dgvSinhVien.Rows[e.RowIndex].Cells["FullName"].Value.ToString();
                txtDiem.Text = dgvSinhVien.Rows[e.RowIndex].Cells["AverageScore"].Value.ToString();

                string facultyName = dgvSinhVien.Rows[e.RowIndex].Cells["FacultyName"].Value.ToString();
                cboKhoa.SelectedIndex = cboKhoa.FindStringExact(facultyName);
            }
        }
    }
}
