using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QLDSV_TC
{
    public partial class frmDangNhap : DevExpress.XtraEditors.XtraForm
    {
        private SqlConnection conn_publisher = new SqlConnection();
        String strLenh = "";
        private void LayDSPM(String cmd)
        {
            DataTable dt = new DataTable();
            if (conn_publisher.State == ConnectionState.Closed) conn_publisher.Open();
            SqlDataAdapter da = new SqlDataAdapter(cmd, conn_publisher);
            da.Fill(dt);// chứa danh sách phân mãnh 
            conn_publisher.Close();
            Program.bds_dspm.DataSource = dt;
            cmbChiNhanh.DataSource = Program.bds_dspm;// đưa số liệu liên kết số liệu vs cmb tương ứng
            cmbChiNhanh.DisplayMember = "TENCN"; 
            cmbChiNhanh.ValueMember = "TENSERVER";
        }

        public frmDangNhap()
        {
            InitializeComponent();
        }
        private void FrmDangNhap_Load(Object sender, EventArgs e)
        {
            if (KetNoi_CSDLGOC() == 0) return;
            LayDSPM("SELECT * FROM dbo.Get_Subscribes");
            cmbChiNhanh.SelectedIndex = 1; 
            cmbChiNhanh.SelectedIndex = 0;
        }

       
      
        private int KetNoi_CSDLGOC()
        {
            if (conn_publisher != null && conn_publisher.State == ConnectionState.Open)
                conn_publisher.Close();

            try
            {
                conn_publisher.ConnectionString = Program.connstr_publisher;
                conn_publisher.Open();
                return 1;
            }
            catch
            {
                MessageBox.Show("Lỗi kết nối về cơ sở dữ liệu gốc.\n  xem lại Tên server của publisher.");
                return 0;        
            }
        }


        

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtLogin.Text.Trim() == "" || txtPass.Text.Trim() == "")
            {
                MessageBox.Show("Tài khoản đăng nhập không được trống", "Lỗi đăng nhập", MessageBoxButtons.OK);

                // trỏ con trỏ chuột về ô user...
                txtLogin.Focus();
                return;
            }

            if (cbSV.Checked)
            {
                String username = txtLogin.Text;
                String password = txtPass.Text;
                Program.mlogin = "SINHVIEN";
                Program.mpassword  = "123";
                if (Program.KetNoi() == 0)
                {
                    return;
                }
                strLenh = "EXEC [dbo].[SP_DANGNHAPSV]'" + Program.mlogin + "','" + username + "','" + password + "'";
            }
            else
            {
                Program.mlogin = txtLogin .Text;
                Program.mpassword = txtPass.Text;
                if (Program.KetNoi() == 0)
                {
                    return;
                }
           
                // 0: CNTT ,  1: VT, 2: HỌC PHÍ

                Program.mloginDN = Program.mlogin;
                Program.passwordDN = Program.mpassword;

                //Program.MKhoa = cmbKhoa.SelectedIndex;

                strLenh = "exec SP_DANGNHAP '" + Program.mlogin + "'";

            }
            Program.mChinhanh = cmbChiNhanh.SelectedIndex;//
            Program.myReader = Program.ExecSqlDataReader(strLenh);
            if (Program.myReader == null)
            {
                return;
            }

            Program.myReader.Read();


            Program.username = Program.myReader.GetString(0);     // Lay user name
            if (Convert.IsDBNull(Program.username))
            {
                MessageBox.Show("Login bạn nhập không có quyền truy cập dữ liệu\nBạn xem lại username, password", "", MessageBoxButtons.OK);
                return;
            }
            try
            {
                Program.username = Program.myReader.GetString(0);
                Program.mHoten = Program.myReader.GetString(1);
                Program.mGroup = Program.myReader.GetString(2);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                MessageBox.Show("Login bạn nhập không có quyền truy cập vào chương trình", "", MessageBoxButtons.OK);
                return;
            }

            Program.myReader.Close();
            Program.conn.Close();
/*
            Program.frmMain.Name.Text = Program.username;
            Program.frmChinh.HOTEN.Text = Program.mHoten;

            Program.frmChinh.KHOA.Text = Program.mGroup;*/

            Program.frmMain = new FrmMain();

             //hiện thông tin tài khoản


              Program.frmMain.Show();

              this.Visible = false;
        }
      
        

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnThoát_Click(object sender, EventArgs e)
        {       }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cmbChiNhanh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbChiNhanh.SelectedValue != null)
            {
                Program.servername = cmbChiNhanh.SelectedValue.ToString();
            }
        }
    }
}
