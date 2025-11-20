using PlayListServer;
using SoundPlayer;
using System.Collections.Generic;

namespace Network
{
    internal static class Packet
    {
        public const string MemberInsertFlag = "MemberInsert";
        public const string MemberSelectFlag = "MemberSelect";
        public const string MemberSelectAllFlag = "MemberSelectAll";
        public const string MemberInsertPlayListFlag = "MemberInsertPlayList";
        public const string GetMusic = "GetMusic";
        public const string GetMusicTracks = "GetMusicTrack";
        public const string GetMusicTrackByUser = "GetMusicTrackByUser";
        public const string GetUserTrackFlag = "GetUserTrack";
        public const string DeletePlayListSongFlag = "DeletePlayListSong";

        // Client -> Server 
        public static string MemberInsert(string id, string pw, string name)
        {
            string packet = string.Empty;

            packet += MemberInsertFlag + "\a";
            packet += id + "㏂";
            packet += pw + "㏂"; 
            packet += name;

            return packet;
        }
        public static string MemberSelect(string id, string pw)
        {
            string packet = string.Empty;

            packet += MemberSelectFlag + "\a";
            packet += id + "㏂";
            packet += pw;

            return packet;
        }
        public static string MemberInsertPlayList(string name, string playlist_name, string song_id)
        {
            string packet = string.Empty;

            packet += MemberInsertPlayListFlag + "\a";
            packet += name + "㏂";
            packet += playlist_name + "㏂";
            packet += song_id;

            return packet;
        }
        public static string GetSong(string select_song_word)
        {
            string packet = string.Empty;

            packet += GetMusic + "\a";
            packet += select_song_word;

            return packet;
        }
        public static string GetMusicTrack(string select_track_word)
        {
            string packet = string.Empty;

            packet += GetMusicTracks + "\a";
            packet += select_track_word;

            return packet;
        }
        public static string GetMusicTracksByUser()
        {
            string packet = string.Empty;

            packet += GetMusicTrackByUser;

            return packet;
        }
        public static string GetUserTrack(string playlist_name)
        {
            string packet = string.Empty;
            packet += GetUserTrackFlag + "\a";
            packet += playlist_name;

            return packet;
        }
        public static string DeleteInPlayListSong(string playList_name, string music_id)
        {
            string packet = string.Empty;
            packet += DeletePlayListSongFlag + "\a";
            packet += playList_name + "㏂";
            packet += music_id;

            return packet;
        }


        // Server -> Client 
        public static string MemberInsertAck(bool isResult, string id, string name)
        {
            string packet = string.Empty;

            packet += MemberInsertFlag + "\a";
            packet += isResult + "㏂";
            packet += id + "㏂";
            packet += name;

            return packet;
        }
        public static string MemberSelectAck(bool isResult, string name)
        {
            string packet = string.Empty;

            packet += MemberSelectFlag + "\a";
            packet += isResult + "㏂";
            packet += name;

            return packet;
        }
        public static string MemberInsertPlayListAck(bool isResult, string playlist_name)
        {
            string packet = string.Empty;

            packet += MemberInsertPlayListFlag + "\a";
            packet += isResult + "㏂";
            packet += playlist_name;

            return packet;
        }
        public static string GetSongAck(bool isResult, string song)
        {
            string packet = string.Empty;

            packet += GetMusic + "\a";
            packet += isResult + "㏂";
            packet += song;

            return packet;
        }
        public static string GetMusicTrackAck(bool isResult, List<Music> songtrack)
        {
            string packet = string.Empty;

            packet += GetMusicTracks + "\a";
            packet += isResult + "㏂";

            foreach (var track in songtrack)
            {
                packet += track.ToString() + "▤";
            }
            packet = packet.TrimEnd('▤');

            packet += songtrack;

            return packet;
        }
        public static string GetMusicTracksByUserAck(List<PlayLists> playLists)
        {
            string packet = string.Empty;

            packet += GetMusicTrackByUser + "\a";

            if(playLists == null)
                return packet;

            foreach (var playlist in playLists)
            {
                packet += playlist.ToString() + "㏂";
            }

            packet = packet.TrimEnd('㏂');

            return packet;
        }
        public static string GetUserTrackAck(List<Music> musics)
        {
            string packet = string.Empty;

            packet += GetUserTrackFlag + "\a";

            if (musics == null)
                return packet;

            foreach (var music in musics)
            {
                packet += music.ToString() + "㏂";
            }

            packet = packet.TrimEnd('㏂');

            return packet;
        }
        public static string DeleteInPlayListSongAck(bool isResult)
        {
            string packet = string.Empty;
            packet += DeletePlayListSongFlag + "\a";
            packet += isResult;

            return packet;
        }
    }
}
