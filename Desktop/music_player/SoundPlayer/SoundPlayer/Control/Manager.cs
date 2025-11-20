using NAudio.Wave;
using Network;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SoundPlayer
{
    internal partial class Manager : IDisposable
    {
        #region 싱글톤 패턴
        private Manager() {
            if (ServerConnect() == false)
                Environment.Exit(0);
        }
        private static Manager singleton;
        public static Manager Instance { get { return singleton; } }
        static Manager()
        {
            singleton = new Manager();//단일체 생성
        }
        ~Manager()
        {
            Dispose();
        }
        public void Dispose()
        {
            Disconnect();
            GC.SuppressFinalize(this);
        }
        #endregion

        #region 사용 변수
        List<Music> musics = new List<Music>();
        private CancellationTokenSource _cancellationTokenSource; // 재생 목록 태스크 취소용
        private Task _currentTask;                             // 현재 재생 목록 태스크
        private WaveOutEvent _outputDevice;                   // NAudio 재생 장치
        public Member member = null;
        #endregion

        public bool MemberInsert(string id, string pw, string name)
        {
            try
            {
                string pack = Packet.MemberInsert(id, pw, name);
                client.SendData(pack);

                // 스레드로 recv안 쓰고 여기서 직접 받음 -> 콘솔에서 사용하던 순서 꼬이거나 출력이 꼬이는 것을
                // 여기서 기다리면서 순서대로 (흐름대로) 기능하도록 만듦. 
                string ack_msg = string.Empty;
                client.RecvData(out ack_msg);   //****************

                return MemberInsertAck(ack_msg);

            }
            catch (Exception ex)
            {
                return false;
                throw ex;
            }
        }
        private bool MemberInsertAck(string ack_packet)
        {
            string[] sp1 = ack_packet.Split('\a');

            if (sp1[0] == Packet.MemberInsertFlag)
            {
                string[] sp2 = sp1[1].Split('㏂');
                bool isresult = bool.Parse(sp2[0]);

                return isresult;
            }
            throw new Exception("잘못된 패킷 수신");
        }

        public string MemberSelect(string id, string pw)
        {
            try
            {
                string pack = Packet.MemberSelect(id, pw);
                client.SendData(pack);

                string ack_msg = string.Empty;
                client.RecvData(out ack_msg);
                string name =  MemberSelectAck(ack_msg);

                if (name != null)
                {
                    member = new Member(id, pw, name);  
                    return name;
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
                throw ex;
            }
        }
        private string  MemberSelectAck(string ack_packet)
        {
            string[] sp1 = ack_packet.Split('\a');

            if (sp1[0] == Packet.MemberSelectFlag)
            {
                string[] sp2 = sp1[1].Split('㏂');
                bool isresult = bool.Parse(sp2[0]);

                if (isresult == true) 
                {
                    string name = sp2[1];
                    return name;
                }
                else throw new Exception("로그인 실패");
            }
            throw new Exception("잘못된 패킷 수신");
        }

        public bool MemberInsertPlayList(string name, string playlist_name, string music_name)
        {
            try
            {
                string song_id = string.Empty;  

                foreach (Music item in musics)
                {
                    if (item.Name.Equals(music_name))
                    {
                        song_id = item.Id;
                        break;
                    }
                }
                string pack = Packet.MemberInsertPlayList(name, playlist_name, song_id);
                client.SendData(pack);

                // 스레드로 recv안 쓰고 여기서 직접 받음 -> 콘솔에서 사용하던 순서 꼬이거나 출력이 꼬이는 것을
                // 여기서 기다리면서 순서대로 (흐름대로) 기능하도록 만듦. 
                string ack_msg = string.Empty;
                client.RecvData(out ack_msg);   

                return MemberInsertPlayListAck(ack_msg);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private bool MemberInsertPlayListAck(string ack_packet)
        {
            try
            {
                string[] sp1 = ack_packet.Split('\a');

                if (sp1[0] == Packet.MemberInsertPlayListFlag)
                {
                    string[] sp2 = sp1[1].Split('㏂');
                    bool isresult = bool.Parse(sp2[0]);
                    string playlsit_name = sp2[1];

                    if(playlsit_name != null)
                        return true;
                    else return false;
                }
                throw new Exception("잘못된 패킷 수신");


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        public List<Music> SelectMusicTrack(string Select_word)
        {
            List<Music> musics = null;
       
            try
            {
                string pack = Packet.GetMusicTrack(Select_word);
                client.SendData(pack);
             
                string ack_msg = string.Empty;
                client.RecvData(out ack_msg);  

                musics = SelectMusicTrackAck(ack_msg);

                return musics;

            }
            catch (Exception)
            {
                return null;
            }
        }
        private List<Music> SelectMusicTrackAck(string ack_packet)
        {
            try
            {
                string[] sp1 = ack_packet.Split('\a');

                if (sp1[0] == Packet.GetMusicTracks)
                {
                    string[] sp2 = sp1[1].Split('㏂');
                    bool isresult = bool.Parse(sp2[0]);
                    string[] track = sp2[1].Split('▤');

                    List<Music> musiclist = new List<Music>();

                    foreach (string item in track)
                    {
                        string[] musicinfo = item.Split('$');
                        musiclist.Add(new Music(musicinfo[0], musicinfo[1], musicinfo[2]));
                        musics.Add(new Music(musicinfo[0], musicinfo[1], musicinfo[2]));
                    }
                    return musiclist;
                }
                throw new Exception("잘못된 패킷 수신");


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }

        public Music SelectMusic(string Select_song)
        {

            Music song = null;
            try
            {
                string pack = Packet.GetSong(Select_song);
                client.SendData(pack);

                string ack_msg = string.Empty;
                client.RecvData(out ack_msg);   
                
                song = SelectMusicAck(ack_msg); 

                return song;

            }
            catch (Exception)
            {
                return song;
            }
        }
        private Music SelectMusicAck(string ack_packet)
        {
            string[] sp1 = ack_packet.Split('\a');

            if (sp1[0] == Packet.GetMusic)
            {
                string[] sp2 = sp1[1].Split('㏂');
                bool isresult = bool.Parse(sp2[0]);
                string[] temp = sp2[1].Split('@'); 

                return new Music(temp[0], temp[1], temp[2]);
            }
            throw new Exception("잘못된 패킷 수신");
        }

        public List<PlayLists> GetMusicTracksByUser()
        {
            try
            {
                string pack = Packet.GetMusicTracksByUser();
                client.SendData(pack);

                string ack_msg = string.Empty;
                client.RecvData(out ack_msg);

                return GetMusicTracksByUserAck(ack_msg);
            }
            catch (Exception)
            {
                return null;
            }
        }
        private List<PlayLists> GetMusicTracksByUserAck(string ack_packet)
        { 
            string[] sp1 = ack_packet.Split('\a');

            List<PlayLists> playlists= new List<PlayLists>();

            if (sp1[0] == Packet.GetMusicTrackByUser)
            {
                string[] sp2 = sp1[1].Split('㏂');

                foreach (string item in sp2)
                {
                    string[] playlistinfo = item.Split(' ');
                    playlists.Add(new PlayLists(playlistinfo[0], playlistinfo[1]));
                }
             
                return playlists;
            }
            throw new Exception("잘못된 패킷 수신");
        }

        public List<Music> GetUserTrack(string playlist_name)
        {
            try
            {
                string pack = Packet.GetUserTrack(playlist_name);
                client.SendData(pack);

                string ack_msg = string.Empty;
                client.RecvData(out ack_msg);

                return GetUserTrackAck(ack_msg);
            }
            catch (Exception)
            {
                return null;
            }
        }
        private List<Music> GetUserTrackAck(string ack_packet)
        {
            string[] sp1 = ack_packet.Split('\a');

            List<Music> musics = new List<Music>();

            if (sp1[0] == Packet.GetUserTrackFlag)
            {
                string[] sp2 = sp1[1].Split('㏂');   

                foreach (string item in sp2)
                {
                    string[] playlistinfo = item.Split('$');
                    musics.Add(new Music(playlistinfo[0], playlistinfo[1], playlistinfo[2]));
                }
                return musics;
            }
            throw new Exception("잘못된 패킷 수신");
        }

        public bool DeleteInPlayListSong(string playList_name, string music_id)
        {
            try
            {
                string pack = Packet.DeleteInPlayListSong(playList_name, music_id);
                client.SendData(pack);

                string ack_msg = string.Empty;
                client.RecvData(out ack_msg);

                return DeleteInPlayListSongAck(ack_msg);
            }
            catch (Exception)
            {
                return false;
            }
        }
        private bool DeleteInPlayListSongAck(string ack_packet)
        {
            string[] sp1 = ack_packet.Split('\a');

            if (sp1[0] == Packet.DeletePlayListSongFlag)
            {
                bool result = bool.Parse(sp1[1]);
                return result;
            }
            throw new Exception("잘못된 패킷 수신");
        }

        public void Listen(List<Music> musics, int command)
        {
            switch (command)
            {
                case 2: // Pause (일시 정지)
                        // 1. 일시 정지
                    if (_outputDevice != null && _outputDevice.PlaybackState == PlaybackState.Playing)
                    {
                        _outputDevice.Pause();
                        MessageBox.Show("음악을 일시 정지합니다.");
                    }
                    break;

                case 3: // Resume (재개)
                        // 2. 재개 (Paused 상태일 때만)
                    if (_outputDevice != null && _outputDevice.PlaybackState == PlaybackState.Paused)
                    {
                        _outputDevice.Play();
                        MessageBox.Show("음악 재생을 재개합니다.");
                    }
                    break;

                case 1: // StartNewPlaylist (새로운 재생 목록 시작)

                    CleanupResources();

                    // 새로운 토큰 소스 및 태스크 시작
                    _cancellationTokenSource = new CancellationTokenSource();
                    CancellationToken ct = _cancellationTokenSource.Token;

                    MessageBox.Show($"새로운 재생 목록({musics.Count}곡)을 시작합니다.");

                    _currentTask = Task.Run(() =>
                    {
                        try
                        {
                            for (int i = 0; i < musics.Count; i++)
                            {
                                // 1번 명령(CleanupResources)으로 취소 요청이 들어왔다면 즉시 종료
                                ct.ThrowIfCancellationRequested();
                                ListenTrack(musics[i].Id, ct);
                            }
                            MessageBox.Show("재생 목록을 모두 재생했습니다.");
                        }
                        catch (OperationCanceledException)
                        {
                            MessageBox.Show("정상 종료 후, 새 트랙을 가져오는 중...");
                        }
                        finally
                        {
                            // 재생 목록 자연 종료 시 자원 정리 (CleanupResources는 StartNewPlaylist 시 호출됨)
                            if (_outputDevice != null)
                            {
                                _outputDevice.Dispose();
                                _outputDevice = null;
                            }
                        }
                    }, ct);
                    break; // 1번 명령 처리 완료
            }
        }
        public void Listen(string musics_id, int command)
        {
            switch (command)
            {
                case 2: // Pause (일시 정지)
                        // 1. 일시 정지
                    if (_outputDevice != null && _outputDevice.PlaybackState == PlaybackState.Playing)
                    {
                        _outputDevice.Pause();
                        MessageBox.Show("음악을 일시 정지합니다.");
                    }
                    break;

                case 3: // Resume (재개)
                        // 2. 재개 (Paused 상태일 때)
                    if (_outputDevice != null && _outputDevice.PlaybackState == PlaybackState.Paused)
                    {
                        _outputDevice.Play();
                        MessageBox.Show("음악 재생을 재개합니다.");
                    }
                    break;

                case 1: // StartNewPlaylist (새로운 재생 목록 시작)

                    CleanupResources();

                    // 새로운 토큰 소스 및 태스크 시작
                    _cancellationTokenSource = new CancellationTokenSource();
                    CancellationToken ct = _cancellationTokenSource.Token;

                    _currentTask = Task.Run(() =>
                    {
                        try
                        {
                            // 1번 명령(CleanupResources)으로 취소 요청이 들어왔다면 즉시 종료
                            ct.ThrowIfCancellationRequested();
                            ListenSong(musics_id, ct);
                        }
                        catch (OperationCanceledException)
                        {
                            MessageBox.Show("정상 종료 후, 새 트랙을 가져오는 중...");
                        }
                        finally
                        {
                            // 재생 목록 자연 종료 시 자원 정리 (CleanupResources는 StartNewPlaylist 시 호출됨)
                            if (_outputDevice != null)
                            {
                                _outputDevice.Dispose();
                                _outputDevice = null;
                            }
                        }
                    }, ct);
                    break; // 1번 명령 처리 완료
            }
        }
        private void CleanupResources()
        {
            // NAudio 장치 해제 (재생 중이던 노래를 멈추고 자원 해제)
            if (_outputDevice != null)
            {
                _outputDevice.Stop();
                _outputDevice.Dispose();
                _outputDevice = null;
            }

            // 재생 목록 태스크 취소 및 자원 해제
            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Cancel();
                _cancellationTokenSource.Dispose();
                _cancellationTokenSource = null;
            }
            _currentTask = null;
        }
    }
}