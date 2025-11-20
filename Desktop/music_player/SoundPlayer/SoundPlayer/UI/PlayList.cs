using SoundPlayer;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace PlayList
{
    public partial class PlayList : Form
    {
        public PlayList()
        {
            InitializeComponent();
            Init();
            PlayListPrint();
        }

        #region 사용 변수
        Manager mm = Manager.Instance;  
        private TextBox[] textBoxes = new TextBox[10];
        #endregion

        #region 내부사용 변수
        private void Init()
        {
            textBoxes[0] = textBox1;
            textBoxes[1] = textBox2;
            textBoxes[2] = textBox3;
            textBoxes[3] = textBox4;
            textBoxes[4] = textBox5;
            textBoxes[5] = textBox6;
            textBoxes[6] = textBox7;
            textBoxes[7] = textBox8;
            textBoxes[8] = textBox9;
            textBoxes[9] = textBox10;
        }
        private void PlayListPrint()
        { 
            try
            {
                List<PlayLists> playLists = mm.GetMusicTracksByUser();

                // 최대 5개까지만 
                if (playLists == null)
                    MessageBox.Show("현재 플레이 리스트가 없습니다. 리스트를 추가해주세요.");
                else if (playLists.Count > 5)
                {
                    for (int i = 5; i < playLists.Count; i++)
                    {
                        playLists.RemoveAt(i);
                    }
                }
                else if (playLists.Count < 5 && playLists.Count != 0)
                {
                    for (int i = 0; i < playLists.Count && i < 10; i++)
                    {
                        textBoxes[i].Text = playLists[i].PlayList_Name;
                        textBoxes[i + 5].Text = playLists[i].Maker_Name;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void GetSongList(int i)
        {
            if (textBoxes[i].Text == string.Empty)
                return;
            else
            {
                label1.Text = textBoxes[i].Text;

                string playList_name = textBoxes[i].Text;
                PrintPlayList(playList_name);
            }
        }
        private void PrintPlayList(string playList_name)
        {
            listView1.Items.Clear();

            List<Music> musics = mm.GetUserTrack(playList_name);

            foreach (Music music in musics)
            {
                string[] info = music.MusicInfo().Split('▩');

                listView1.Items.Add(new ListViewItem(info));
            }
        }
        #endregion

        #region 유저 플레이리스트 가져오는 버튼
        private void button1_Click(object sender, EventArgs e)
        {
            GetSongList(0);
        }
        private void button2_Click(object sender, EventArgs e)
        {
            GetSongList(1);
        }
        private void button3_Click(object sender, EventArgs e)
        {
            GetSongList(2);
        }
        private void button4_Click(object sender, EventArgs e)
        {
            GetSongList(3);
        }
        private void button5_Click(object sender, EventArgs e)
        {
            GetSongList(4);
        }
        #endregion

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                if (listView1.SelectedIndices.Count <= 0)
                    return;

                ListView.SelectedListViewItemCollection col = listView1.SelectedItems;

                ListViewItem item = col[0];
                string music_id = item.SubItems[0].Text;

                string playlist_name = label1.Text;

                bool result = false;

                if (playlist_name == null)
                    throw new Exception();
                else
                {
                    result = mm.DeleteInPlayListSong(playlist_name, music_id);
                    if (result)
                    {
                        PrintPlayList(label1.Text);
                        PlayListPrint();
                        MessageBox.Show("삭제 성공");
                    }else throw new Exception("삭제 실패");    
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            if (listView1.SelectedIndices.Count <= 0)
                return;

            ListView.SelectedListViewItemCollection col = listView1.SelectedItems;

            ListViewItem item = col[0];
            string music = item.SubItems[0].Text;

            mm.Listen(music, 1);
        }

    }
}
