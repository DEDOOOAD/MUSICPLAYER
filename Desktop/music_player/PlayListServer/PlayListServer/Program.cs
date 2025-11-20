using System;
using Manager;
using System.Net.Http;
using System.Xml.Linq;
using System.IO;
using System.Linq; // Descendants, FirstOrDefault 등을 위해 필요

namespace Main
{
    internal class Program
    {
        private MusicManager mm = MusicManager.Instance; 

        public void Start()
        {
            mm.Start();
        }

        // Main 메서드 (동기)
        static void Main(string[] args)
        {
            Program p = new Program();

            // Main 메서드 내부의 비동기 처리를 동기적으로 실행합니다.
            p.Start();
        }

        
    }
}