using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SoundPlayer;

namespace PlayList
{
    public partial class Album : Form
    {
        public Album()
        {
            InitializeComponent();
            action += mm.Listen;
        }

        #region 사용 변수
        Manager mm = Manager.Instance;
        Action<List<Music>, int> action = null;
        List<Music> musics = null;
        PlayList playlist_form = null;
        #endregion

        #region 프로퍼티
        public string SelectTrack { get { return textBox1.Text; } set { textBox1.Text = value; } }
        #endregion

        // 트랙 검색     
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                listView1.Items.Clear();

                musics = mm.SelectMusicTrack(SelectTrack);


                foreach (Music music in musics)
                {
                    string[] info = music.MusicInfoNoId().Split('▩');

                    listView1.Items.Add(new ListViewItem(info));
                }
                SelectTrack = string.Empty;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        // 트랙 재생
        private void button2_Click(object sender, EventArgs e)
        {
            action(musics, 1);
        }
        // 노래 재생 일시중지
        private void button3_Click(object sender, EventArgs e)
        {
            action(musics, 2);
        }
        // 노래 재개
        private void button4_Click(object sender, EventArgs e)
        {
            action(musics, 3);
        }
        // 플레이리스트 창 열기
        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                playlist_form = new PlayList();
                playlist_form.Show();
            }
            catch (Exception)
            {
                MessageBox.Show("현재 플레이리스트가 없습니다. 플레이리스트를 추가해주세요.");
            }
        }
        // 플레이리스트에 노래 추가
        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                string playlist_Name = SpaceEleminate(txt_PlayListName.Text);

                bool result = mm.MemberInsertPlayList(mm.member.Name, playlist_Name, txt_Song.Text);
                if (result == true)
                {
                    MessageBox.Show("플레이리스트 추가 성공");
                    txt_Song.Text = string.Empty;
                }
                else MessageBox.Show("플레이리스트 추가 실패");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        // 트랙에서 노래 선택시 플레이리스트 textbox 출력
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count <= 0)
                return;

            int idx = listView1.SelectedItems[0].Index;

            for (int i = 0; i < musics.Count; i++)
            {
                if (i == idx)
                {
                    txt_Song.Text = musics[i].Name;
                    break;
                }
            }
        }
        // 더블 클릭시 노래 출력
        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (listView1.SelectedItems.Count <= 0)
                    return;

                int idx = listView1.SelectedItems[0].Index;

                for (int i = 0; i < musics.Count; i++)
                {
                    if (i == idx)
                    {
                        mm.Listen(musics[i].Id, 1);
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 플레이리스트 제목 공백 메꾸기
        private string SpaceEleminate(string text)
        {
            string[] temp = txt_PlayListName.Text.Split(' ');
            string name = string.Empty;
            for (int i = 0; i < temp.Length; i++)
            {
                name += temp[i] + "_";
            }

            return name;
        }
    }
}
