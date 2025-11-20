using NAudio.CoreAudioApi;
using NAudio.Wave.SampleProviders;
using Network;
using PlayListServer;
using SoundPlayer;
using SoundPlayer.Data;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading;
using System.Xml.Linq;

namespace Manager
{
    internal partial class MusicManager
    {
        private MyServer server = new MyServer(8000);

        #region 싱글톤 패턴
        private MusicManager() 
        {
            ConnectDB();
            server.RecvDataDel = RecvData; 
        }
        private static MusicManager singleton;
        public static MusicManager Instance { get { return singleton; } }
        static MusicManager()
        {
            singleton = new MusicManager();//단일체 생성
        }
        #endregion

        public void Start()
        {
            try
            {
                Console.WriteLine("서버 초기화 성공");
                Thread t = server.Start();

                t.Join();

                
                Console.WriteLine("서버 종료");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            server.Dispose();
        }

        // 수신부 파싱부분
        public void RecvData(Socket sock, string msg)
        {
            Console.WriteLine("[MemberManager.수신]" + msg);
            string[] sp1 = msg.Split('\a');

            try
            {

                if (sp1[0] == Packet.MemberInsertFlag)
                {
                    string[] temp = sp1[1].Split('㏂');

                    string id = temp[0];
                    string pw = temp[1];
                    string name = temp[2];

                    string packet = string.Empty;

                    if (MemberInsert(id, pw, name) == true)
                    {
                        packet = Packet.MemberInsertAck(true, id, name);
                    }
                    else 
                        packet = Packet.MemberInsertAck(false, id, "");
                
                    server.SendData(sock, packet);

                }
                if (sp1[0] == Packet.MemberSelectFlag)
                {
                    string[] temp = sp1[1].Split('㏂');

                    string id = temp[0];
                    string pw = temp[1];
                
                    string packet = string.Empty;
                
                    string name = MemberSelect(id, pw);

                    if (name != null)
                    {
                        packet = Packet.MemberSelectAck(true, name);
                    }
                    else
                        packet = Packet.MemberSelectAck(false, null);


                    server.SendData(sock, packet);
                }
                else if (sp1[0] == Packet.MemberInsertPlayListFlag)
                {
                    string[] temp = sp1[1].Split('㏂');

                
                    bool result = db.InsertPlayList(temp[0], temp[1], temp[2]);
                
                    string packet = string.Empty;

                    if(result == true)
                    {
                        packet = Packet.MemberInsertPlayListAck(true, temp[1]);
                    }else 
                        packet = Packet.MemberInsertPlayListAck(false, temp[1]);

                    server.SendData(sock, packet);
                }
                else if (sp1[0] == Packet.GetMusic)
                {
                    string track_word = sp1[1];
                    string song = SelectSong(track_word);

                    string packet = string.Empty;
                    if (song != null)
                    {
                        packet = Packet.GetSongAck(true, song);
                    }
                    else packet = Packet.GetSongAck(false, "");

                    server.SendData(sock, packet);
                }
                else if (sp1[0] == Packet.GetMusicTracks)
                {
                    List<Music> track= new List<Music>();
                
                    string track_word = sp1[1];
                    track = SelectTrack(track_word);

                    foreach (var music in track)
                    {
                        db.InsertSongList(music.Name, music.Id, music.Singer);
                    }

                    string packet = string.Empty;   

                    if (track.Count != 0)
                    {
                        packet = Packet.GetMusicTrackAck(true, track);
                    }
                    else 
                        packet = Packet.GetMusicTrackAck(false, track);


                    server.SendData(sock, packet);
                }
                else if (sp1[0] == Packet.GetMusicTrackByUser)
                {
                    List<PlayLists> playlists = null;

                    playlists = db.PlayListByUser();
                
                    string packet = string.Empty;

                    packet = Packet.GetMusicTracksByUserAck(playlists);

                    server.SendData(sock, packet);
                }
                else if (sp1[0] == Packet.GetUserTrackFlag)
                {
                    List<Music> musics = null;
                    string playList_name = sp1[1];

                    musics = db.GetUserTrack(playList_name);
                
                    string packet = string.Empty;

                    if(musics != null)
                        packet = Packet.GetUserTrackAck(musics);
                    else 
                        packet = Packet.GetUserTrackAck(null);

                    server.SendData(sock, packet);
                }
                else if (sp1[0] == Packet.DeletePlayListSongFlag)
            {
                string[] sp2= sp1[1].Split('㏂');
                
                string playList_name = sp2[0];
                string song_id = sp2[1];

                bool result = DeleteSongInList(playList_name, song_id);

                string packet = Packet.DeleteInPlayListSongAck(result);

                server.SendData(sock, packet);
            }
            }catch (Exception ex) 
            {
                Console.WriteLine(ex.ToString());
             
            }
        }
    }
}
