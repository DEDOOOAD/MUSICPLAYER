using System;

namespace SoundPlayer
{
    internal class PlayLists
    {
        
        public string PlayList_Name { get; set; }
        public string Maker_Name { get; set; }

        public PlayLists(string playlist_name, string maker_name)
        {
            PlayList_Name = playlist_name;
            Maker_Name = maker_name;
        }

        public override string ToString()
        {
            return PlayList_Name + " " + Maker_Name;
        }
    }
}
