using System;
using System.Xml.Linq;
namespace SoundPlayer
{
    internal class Music
    {
        public string Name { get; set; }
        public string Singer { get; set; }
        public string Id { get; set; }

        public Music(string name, string artist, string id)
        {
            Name = name;
            Singer = artist;
            Id = id;
        }

        public override string ToString()
        {
            return Name + " " + Singer + " " + Id;
        }
        public string MusicInfo()
        {
            return Id + "▩" + Name + "▩" + Singer;
        }
        public string MusicInfoNoId()
        {
            return Name + "▩" + Singer;
        }
    }
}
