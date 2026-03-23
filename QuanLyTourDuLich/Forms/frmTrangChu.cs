using QuanLyTourDuLich.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BC = BCrypt.Net.BCrypt;

namespace QuanLyTourDuLich.Forms
{
    public partial class frmTrangChu : Form
    {
        QuanLyTourDbContext context = new QuanLyTourDbContext();
        frmChuyenDi ChuyenDi = null;
        frmTuyenDuLich TuyenDuLich = null;
        frmKhachHang KhachHang = null;
        frmDatVe DatVe = null;
        frmNhanVien NhanVien = null;
        string hoVaTenNhanVien = " ";

        public frmTrangChu()
        {
            InitializeComponent();
        }

        private void trangChuToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        public static class Session
        {
            public static string Username = "";
            public static string Role = "";
            public static bool IsLogin = false;
        }
        private void txtMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnOK_Click(sender, e);
            }


        }
        private void DangNhap()
        {
           
        }


        public void ChuaDangNhap()
        {

            Login.Enabled = true;


            Logout.Enabled = false;
            mnuDoiMatKhau.Enabled = false;

            mnuTuyenDuLich.Enabled = false;
            mnuChuyenDi.Enabled = false;
            mnuDatVe.Enabled = false;
            mnuKhachHang.Enabled = false;
            mnuNhanVien.Enabled = false;

            mnuThongKeDoanhThu.Enabled = false;
        }



        public void QuyenQuanLy()
        {

            Login.Enabled = false;
            Logout.Enabled = true;

            mnuTuyenDuLich.Enabled = true;
            mnuChuyenDi.Enabled = true;
            mnuDatVe.Enabled = true;
            mnuKhachHang.Enabled = true;
            mnuNhanVien.Enabled = true;

            mnuThongKeDoanhThu.Enabled = true;


        }
        public void QuyenNhanVien()
        {

            Login.Enabled = false;

            Logout.Enabled = true;
            mnuDoiMatKhau.Enabled = true;

            mnuTuyenDuLich.Enabled = true;
            mnuChuyenDi.Enabled = true;
            mnuDatVe.Enabled = true;
            mnuKhachHang.Enabled = true;

            mnuThongKeDoanhThu.Enabled = false;

            lbTrangThai.Text = "Nhân viên: " + hoVaTenNhanVien;
        }

        private void mnuDangNhap_Click(object sender, EventArgs e)
        {
            DangNhap();
        }
        private void frmMain_Load(object sender, EventArgs e)
        {
            ChuaDangNhap();
            DangNhap();
        }

        private void Logout_Click(object sender, EventArgs e)
        {
            foreach (Form child in MdiChildren)
            {
                child.Close();
            }
            ChuaDangNhap();

        }
        private void lblLienKet_Click(object sender, EventArgs e)
        {
            ProcessStartInfo info = new ProcessStartInfo(); info.FileName = "explorer.exe"; info.Arguments = "https://fit.agu.edu.vn";
            Process.Start(info);
        }

        private void mnuTuyenDuLich_Click(object sender, EventArgs e)
        {
            if (TuyenDuLich == null || TuyenDuLich.IsDisposed)
            {
                TuyenDuLich = new frmTuyenDuLich(); TuyenDuLich.MdiParent = this; TuyenDuLich.Show();
            }
            else
                TuyenDuLich.Activate();
        }

        private void mnuChuyenDi_Click(object sender, EventArgs e)
        {
            if (ChuyenDi == null || ChuyenDi.IsDisposed)
            {
                ChuyenDi = new frmChuyenDi(); ChuyenDi.MdiParent = this; ChuyenDi.Show();
            }
            else
                ChuyenDi.Activate();
        }

        private void mnuKhachHang_Click(object sender, EventArgs e)
        {
            if (KhachHang == null || KhachHang.IsDisposed)
            {
                KhachHang = new frmKhachHang(); KhachHang.MdiParent = this; KhachHang.Show();
            }
            else
                KhachHang.Activate();
        }

        private void mnuDatVe_Click(object sender, EventArgs e)
        {
            if (DatVe == null || DatVe.IsDisposed)
            {
                DatVe = new frmDatVe(); DatVe.MdiParent = this; DatVe.Show();
            }
            else
                DatVe.Activate();
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {
            if (NhanVien == null || NhanVien.IsDisposed)
            {
                NhanVien = new frmNhanVien(); NhanVien.MdiParent = this; NhanVien.Show();
            }
            else
                NhanVien.Activate();
        }

        private void mnuThongKeDoanhThu_Click(object sender, EventArgs e)
        {
            if (TuyenDuLich == null || TuyenDuLich.IsDisposed)
            {
                TuyenDuLich = new frmTuyenDuLich(); TuyenDuLich.MdiParent = this; TuyenDuLich.Show();
            }
            else
                TuyenDuLich.Activate();
        }
    }
}
    


    

