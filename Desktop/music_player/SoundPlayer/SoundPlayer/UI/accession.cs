using SoundPlayer;
using System;
using System.Windows.Forms;

namespace PlayList
{
    public partial class accession : Form
    {
        public accession()
        {
            InitializeComponent();
        }
        
        Manager mm = Manager.Instance;  

        public string ADD_Id { get { return textBox1.Text; } set { textBox1.Text = value; } }
        public string ADD_Pw { get { return textBox2.Text; } set { textBox2.Text = value; } }
        public string ADD_Name { get { return textBox3.Text; } set { textBox3.Text = value; } }

        // 회원가입 확인부분
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                bool result = mm.MemberInsert(ADD_Id, ADD_Pw, ADD_Name);

                if (result == true)
                    MessageBox.Show("회원가입 성공");
                else MessageBox.Show("회원가입 실패");
                
                DialogResult = DialogResult.OK;

            }catch(Exception ex)
            { 
                MessageBox.Show(ex.Message); 
            }
        }
    }
}
