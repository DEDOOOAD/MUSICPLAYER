using SoundPlayer;
using System;
using System.Windows.Forms;

namespace PlayList
{
    public partial class MainForm : Form
    {
        #region 싱글톤
        public MainForm()
        {
            InitializeComponent();
        }
        private static MainForm singleton;
        public static MainForm Instance { get { return singleton; } }
        static MainForm()
        {
            singleton = new MainForm();//단일체 생성
        }
        #endregion

        #region 사용변수
        Manager mm = Manager.Instance;
        #endregion

        #region 프로퍼티
        public string Login_Id { get { return textBox1.Text; } set { textBox1.Text = value; } }
        public string Login_Pw { get { return textBox2.Text; } set { textBox2.Text = value; } }
        #endregion

        // 로그인
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string name = mm.MemberSelect(Login_Id, Login_Pw);

                if (name != null)
                {
                    this.Hide();
                    using (Album album = new Album())
                    {
                        album.ShowDialog();
                    }
                    this.Show();
                }
                else throw new Exception("로그인 실패");

            } catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
        }
        // 회원가입
        private void button2_Click(object sender, EventArgs e)
        {
            accession insertmember = new accession();
            if (insertmember.ShowDialog() == DialogResult.OK) 
            {

            }
            insertmember.Dispose();
        }
    }
}
