using HtmlAgilityPack;
using NAudio.Wave;
using System;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Linq;

namespace SoundPlayer
{
	internal partial class Manager
	{
		private const string JamendoClientId = "3e0f8a84";
		private string SearchQuery = null; // 검색 음악 키워드

		public void ListenSong(string query, CancellationToken ct)
		{
			try
			{
				SearchQuery = query;

				string audioUrl = GetMusicSong(SearchQuery);

                if (!string.IsNullOrEmpty(audioUrl))
				{
					PlayAudioStream(audioUrl, ct);
                }
				else
				{
					MessageBox.Show("\n❌ 음악 트랙을 찾거나 스트림 URL을 가져오지 못했습니다.");
				}
			}
			catch (Exception ex)
			{
                throw ex;
			}
		}
        private string GetMusicSong(string query)
        {
            try
            {
                string apiUrl = $"https://api.jamendo.com/v3.0/tracks/?client_id={JamendoClientId}&id={query}&format=xml&limit=1";

                using (var client = new HttpClient())
                {
                    var responseXml = client.GetStringAsync(apiUrl).GetAwaiter().GetResult();

                    XDocument doc = XDocument.Parse(responseXml);

                    var audioElement = doc.Descendants("track")
                                          .FirstOrDefault()?
                                          .Element("audio");

                    if (audioElement != null && !string.IsNullOrWhiteSpace(audioElement.Value))
                    {
                        return audioElement.Value;
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"\n❌ Jamendo API 호출 중 오류가 발생했습니다: {ex.Message}");
                return null;
            }
        }

        public bool ListenTrack(string query, CancellationToken ct)
        {
            try
            {
                SearchQuery = query;
                string audioUrl = GetMusicTrack(SearchQuery);

                if (!string.IsNullOrEmpty(audioUrl))
                {
                    PlayAudioStream(audioUrl, ct);
                }
                else
                {
                    MessageBox.Show("음악 트랙을 찾거나 스트림 URL을 가져오지 못했습니다.");
                }
                return true;
            }
            catch (OperationCanceledException)
            {
                throw; // 취소 요청은 Listen으로 다시 던져서 태스크를 종료해야 함
            }
        }
        private string GetMusicTrack(string query)
		{
            try
            {
                string apiUrl = $"https://api.jamendo.com/v3.0/tracks/?client_id={JamendoClientId}&id={query}&format=xml&limit=1";

                using (var client = new HttpClient())
                {
                    var responseXml = client.GetStringAsync(apiUrl).GetAwaiter().GetResult();

                    XDocument doc = XDocument.Parse(responseXml);

                    var audioElement = doc.Descendants("track")
                                          .FirstOrDefault()?
                                          .Element("audio");

                    if (audioElement != null && !string.IsNullOrWhiteSpace(audioElement.Value))
                    {
                        return audioElement.Value;
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"\n❌ Jamendo API 호출 중 오류가 발생했습니다: {ex.Message}");
                return null;
            }
        }

        private void PlayAudioStream(string audioUrl, CancellationToken ct)
        {
            // 이전 재생 장치 정리 (새로운 곡을 재생하기 위해)
            if (_outputDevice != null)
            {
                _outputDevice.Dispose();
                _outputDevice = null;
            }

            try
            {
                _outputDevice = new WaveOutEvent(); // 필드에 할당
                using (var audioFile = new MediaFoundationReader(audioUrl))
                {
                    _outputDevice.Init(audioFile);
                    _outputDevice.Play();

                    // 재생이 '재생 중' 또는 '일시 정지' 상태일 때까지 대기
                    while (_outputDevice.PlaybackState == PlaybackState.Playing || _outputDevice.PlaybackState == PlaybackState.Paused)
                    {
                        // 태스크 취소
                        if (ct.IsCancellationRequested)
                        {
                            _outputDevice.Stop();
                            ct.ThrowIfCancellationRequested(); // 태스크 종료
                        }

                        // 현재 상태가 중지인지  
                        if (_outputDevice.PlaybackState == PlaybackState.Stopped)
                        {
                            break;                         }

                        // 다음 노래 틀기까지 좀 기다리는거
                        Thread.Sleep(100);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // 취소 요청으로 인한 정상 종료
            }
            
            finally
            {
                // 리소스 정리부분
                if (_outputDevice != null)
                {   
                    _outputDevice.Dispose();
                    _outputDevice = null;
                }
            }
        }
    }
}