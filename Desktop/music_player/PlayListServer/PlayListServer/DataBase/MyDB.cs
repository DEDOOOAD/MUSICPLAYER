/*
 사용 절차 
--Manager 소유
private MyDB db = new MyDB();

// 시작 시점
db.Start();

// 기능 호출

/// 종료 시점
db.Dispose();
 */

using PlayListServer;
using SoundPlayer;
using SoundPlayer.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Xml.Linq;

namespace WoosongBit.DataBase
{
    internal class MyDB : IDisposable
    {
        #region 서버 연결 정보  ( 수정 )
        private const string SERVER_NAME = "SONGYI\\SONGYI";
        private const string DB_NAME = "Playlist";
        private const string CONNECT_ID = "aaaa";
        private const string CONNECT_PW = "1234";
        #endregion

        private InnerDB innerDB = new InnerDB();

        #region 연결과 종료
        public bool Start()
        {
            return innerDB.Start(SERVER_NAME, DB_NAME, CONNECT_ID, CONNECT_PW);
        }
        public void Dispose()
        {
            Close();
        }
        public void Close()
        {
            innerDB.Close();
        }
        #endregion

        //회원가입
        public bool MemberInsert(string id, string pw, string name)
        {
            //프로시저 이름, 명령 객체 생성, 명령 객체의 파라미터 설정 -> InnerDB에 전달
            string sql = "MemberInsert";

            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = sql;

            //문자열
            cmd.Parameters.Add(new SqlParameter("@Id", id));
            cmd.Parameters.Add(new SqlParameter("@Pw", pw));
            cmd.Parameters.Add(new SqlParameter("@Name", name));

            return innerDB.ExSqlCommand(cmd);

        }

        // 로그인
        public string MemberSelect(string id, string pw)
        {

            string sql = "MemberLogin";

            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = sql;

            cmd.Parameters.Add(new SqlParameter("@Id", id));
            cmd.Parameters.Add(new SqlParameter("@Pw", pw));

            //정수
            SqlParameter param = new SqlParameter("@Result", SqlDbType.VarChar, 50);
            param.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(param);
                
            bool ret = innerDB.ExSqlCommand(cmd);
            if (ret == true)
            {
                string ret_value = (string)param.Value;
                if(ret_value != null)
                {
                    return ret_value;

                }else return null;
            }
            else return null;
        }

        // 플레이리스트 출력 패킷
        public List<PlayLists> PlayListByUser()
        {
            List<PlayLists> playlists = new List<PlayLists>();
            
            string sql = string.Format("select distinct PlayListName, name from Playlist, member where PlayList.Mid = member.Mid;");

            string msg = innerDB.ExSqlReaderCommand(sql, 2);

            if (msg == "")
                return null;
            else
            {
                string[] sp1 = msg.Split('@');
                foreach (string s in sp1)
                {
                    string[] sp2 = s.Split('#');

                    //sp2[0] 은 mid라서 무시
                    PlayLists playlist = new PlayLists(sp2[0], sp2[1]);
                    playlists.Add(playlist);
                }

                return playlists;

            }

        }

        // 유적가 입력한 플레이 리스트 트랙 출력
        public List<Music> GetUserTrack(string playList_name)
        {
            string sql = "GetMusicsPerUser";

            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = sql;

            //문자열
            cmd.Parameters.Add(new SqlParameter("@PlayListName", playList_name));

            List<Music> musics = new List<Music>();
            
            string msg = innerDB.ExSqlReaderCommand(cmd, 3);

            if (msg == "")
                return null;

            string[] sp1 = msg.Split('@');
            foreach (string s in sp1)
            {
                string[] sp2 = s.Split('#');

                //sp2[0] 은 mid라서 무시
                Music music = new Music(sp2[0], sp2[2], sp2[1]);
                musics.Add(music);
            }

            return musics;
        }

        //플레이 리스트 삽입
        public bool InsertPlayList(string name, string playlist_name, string song_id)
        {
            string sql = "AddPlayList";

            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = sql;

            cmd.Parameters.Add(new SqlParameter("@Name", name));
            cmd.Parameters.Add(new SqlParameter("@PlayListName", playlist_name));
            cmd.Parameters.Add(new SqlParameter("@Song_Id", song_id));

            return innerDB.ExSqlCommand(cmd);
        }

        // 검색한 노래를 전부 songlist에 삽입
        public bool InsertSongList(string song_name, string song_id, string song_artist)
        {
            string sql = "AddSongList";

            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = sql;

            cmd.Parameters.Add(new SqlParameter("@Song_Name", song_name));
            cmd.Parameters.Add(new SqlParameter("@Song_Id", song_id));
            cmd.Parameters.Add(new SqlParameter("@Song_Artist", song_artist));

            return innerDB.ExSqlCommand(cmd);

        }

        // 플레이리스트 안에 있는 노래를 삭제 (노래 하나 삭제하는 것)
        public bool DeleteSongInList(string playlist_name, string song_id)
        {
            string sql = "DeleteSongInList";

            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = sql;

            cmd.Parameters.Add(new SqlParameter("@PlayListName", playlist_name));
            cmd.Parameters.Add(new SqlParameter("@Song_id", song_id));

            return innerDB.ExSqlCommand(cmd);

        }

    }
}
