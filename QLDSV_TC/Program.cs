using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.UserSkins;
using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace QLDSV_TC
{
    internal static class Program
    {

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        public static SqlConnection conn = new SqlConnection();
        public static String connstr;
        public static SqlDataAdapter da;
        public static String connstr_publisher = "Data Source=DESKTOP-0GK4BFU\\HAN;Initial Catalog=QLDSV_TC;Persist Security Info=True;User ID= sa ;Password =123 ";
        
        public static SqlCommand sqlcmd = new SqlCommand();
        
        public static SqlDataReader myReader;
        public static String servername = "";
        public static String username = "";
        public static String mlogin = "";
        public static String mpassword = "";
        //
        public static String database = "QLDSV_TC";
        public static String[] NhomQuyen = new string[4] { "PGV", "KHOA", "PKT", "SV" };
        //
        
        public static String remotelogin = "HTKN";
        public static String remotepassword = "123";
        public static String mloginDN = "";
        public static String passwordDN = "";
        public static String mHoten = "";
        public static String mGroup = "";
        public static String Control = "";
        public static String mMAKHOA = "";
        public static int mChinhanh = 0;
        public static BindingSource bds_dspm = new BindingSource(); // giữ bdsPM  khi đăng nhâpj
        public static frmDangNhap FrmDangNhap;
        public static FrmMain frmMain;
        public static FrmLopTinC FrmLopTC;
        public static FormMonH FrmMH;
    
        public static int KetNoi(Boolean isShow = true)
        {
            if (Program.connstr != null &&Program.conn.State == ConnectionState.Open) 
                Program.conn.Close();
            try
            {
                Program.connstr = "Data Source=" + Program.servername + "; Initial Catalog=" +
                    Program.database + ";User ID= " +
                    Program.mlogin + ";Password = " + Program.mpassword;

                Program.conn.ConnectionString = Program.connstr;

                Program.conn.Open();

                return 1;
                
            }
            catch (Exception e)
            {
                if (isShow) XtraMessageBox.Show("FDSFSandnd \n" + e.Message, "Lỗi đăng nhập", MessageBoxButtons.OK);
                return 0;
            }
            
        }

        // Hàm kiểm tra giá trị trả về có phải duy nhất hay không
        public static int CheckPrimaryKey(String query)
        {
            SqlDataReader dataReader = Program.ExecSqlDataReader(query);
            if (dataReader == null)
                return -1;

            dataReader.Read();
            int result = dataReader.GetInt32(0);
            dataReader.Close();
            return result;
        }
        public static SqlDataReader ExecSqlDataReader(String strCmd)
        {
            SqlDataReader myreader;
            SqlCommand sqlCmd = new SqlCommand(strCmd, Program.conn);
            sqlCmd.CommandType = CommandType.Text;  

            if(conn !=  null && conn.State == ConnectionState.Open)
                conn.Close();
            try
            {
                conn.ConnectionString = Program.connstr;
                conn.Open();
                myreader = sqlCmd.ExecuteReader();
                return myreader;
            }

            catch (Exception e)
            {
                Program.conn.Close();
                MessageBox.Show("Lỗi abc: " + e.Message);
                return null;
            }
        }
        public static DataTable ExecSqlQuery(String cmd, String connectionstring)
        {
            DataTable dt1 = new DataTable();
            conn = new SqlConnection(connectionstring); 
            da = new SqlDataAdapter(cmd, conn);
            da.Fill(dt1);
            return dt1;

        }
        public static DataTable ExecSqlDataTable(String cmd) 
        {
            DataTable dt = new DataTable();
            if (Program.conn.State == ConnectionState.Closed) Program.conn.Open();
            SqlDataAdapter da = new SqlDataAdapter(cmd, conn);
            da.Fill(dt);
            conn.Close();
            return dt;
        }

        public static int ExecSqlNonQuery(String cmd, String connectionstring)
        {
            conn = new SqlConnection(connectionstring);
            SqlCommand Sqlcmd = new SqlCommand();
            Sqlcmd.Connection = conn;
            Sqlcmd.CommandText = cmd;
            Sqlcmd.CommandType = CommandType.Text;
            Sqlcmd.CommandTimeout = 300;
            if (conn.State == ConnectionState.Closed) conn.Open();
            try
            {

                Sqlcmd.ExecuteNonQuery(); 
                conn.Close();
                return 1;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
                return 0;
            }
        }
        public static void SetEnableOfButton(Form frm, Boolean Active)
        {

            foreach (Control ctl in frm.Controls)
                if ((ctl) is Button)
                    ctl.Enabled = Active;
        }


        public static int CheckDataHelper(String query)
        {
            SqlDataReader dataReader = Program.ExecSqlDataReader(query);

            // nếu null thì thoát luôn  ==> lỗi kết nối
            if (dataReader == null)
            {
                return -1;
            }
            dataReader.Read();
            int result = int.Parse(dataReader.GetValue(0).ToString());
            dataReader.Close();
            return result;
        }



        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmDangNhap());

            Application.Run(FrmDangNhap);
         
        }
    }
}
