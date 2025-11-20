using PlayListServer;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Xml.Linq;

namespace Manager
{
    internal partial class MusicManager
    {


        // 트랙 가져오기
        public List<Music> SelectTrack(string track_word)
        {
            string baseUrl = "https://api.jamendo.com/v3.0/tracks/";
            string client_id = "3e0f8a84"; // Jamendo client_id
            string searchQuery = track_word;    // 검색어
            int limit = 100;                  // 결과 개수

            string requestUrl = $"{baseUrl}?client_id={client_id}&format=xml&limit={limit}&search={searchQuery}";

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    Console.WriteLine("요청 URL: " + requestUrl);

                    // 비동기 호출을 동기적으로 블로킹하여 기다립니다.
                    HttpResponseMessage response = client.GetAsync(requestUrl).GetAwaiter().GetResult();
                    response.EnsureSuccessStatusCode();

                    // 비동기 호출을 동기적으로 블로킹하여 기다립니다.
                    string xmlData = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                    // 트랙 처리 (동기 메서드 호출)
                    return ProcessTracks(xmlData);
                }
                catch (HttpRequestException e)
                {
                    Console.WriteLine($"요청 오류: {e.Message}");
                    return null;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"예외 발생: {ex.Message}");
                    return null;
                }
            }
        }
        // 트랙 리스트 반환
        public List<Music> ProcessTracks(string xmlData)
        {
            List<Music> musicList = new List<Music>();

            XDocument doc = XDocument.Parse(xmlData);

            string tracks = string.Empty;

            foreach (var track in doc.Descendants("track"))
            {
                string name = track.Element("name")?.Value ?? "Unknown";
                string artist = track.Element("artist_name")?.Value ?? "Unknown";
                string id = track.Element("id")?.Value ?? "";

                Console.WriteLine($"{name} - {artist} - {id}");

                // 곡이름, singer, id
                musicList.Add(new Music(name, artist, id));
            }

            if (musicList.Count != 20)
            {
                musicList.RemoveAt(21);
            }

            return musicList;
        }

        // 노래 하나 반환
        public string SelectSong(string  song_name)
        {
            string baseUrl = "https://api.jamendo.com/v3.0/tracks/";
            string client_id = "3e0f8a84"; // Jamendo client_id
            string searchQuery = song_name;    // 검색어
            int limit = 1;                  // 결과 개수

            string requestUrl = $"{baseUrl}?client_id={client_id}&format=xml&limit={limit}&search={searchQuery}";

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    // 비동기 호출을 동기적으로 블로킹하여 기다립니다.
                    HttpResponseMessage response = client.GetAsync(requestUrl).GetAwaiter().GetResult();
                    response.EnsureSuccessStatusCode();

                    // 비동기 호출을 동기적으로 블로킹하여 기다립니다.
                    string xmlData = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();


                    // 트랙 처리 (동기 메서드 호출)
                    return ProcessSong(xmlData);
                }
                catch (HttpRequestException e)
                {
                    Console.WriteLine($"요청 오류: {e.Message}");
                    return null;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"예외 발생: {ex.Message}");
                    return null;
                }
            }
        }
        // 노래 하나 반환
        public string ProcessSong(string xmlData)
        {
            XDocument doc = XDocument.Parse(xmlData);

            string tracks = string.Empty;

            foreach (var track in doc.Descendants("track"))
            {
                string name = track.Element("name")?.Value ?? "Unknown"; 
                string artist = track.Element("artist_name")?.Value ?? "Unknown";
                string id = track.Element("id")?.Value ?? "";


                tracks += name + "@" + artist + "@" + id + "*";
            }
            
            tracks = tracks.Trim('*');    

            return tracks;
        }

        public bool DeleteSongInList(string playlist_name, string song_id)
        {
            try
            {
                return db.DeleteSongInList(playlist_name, song_id);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
    }
}
