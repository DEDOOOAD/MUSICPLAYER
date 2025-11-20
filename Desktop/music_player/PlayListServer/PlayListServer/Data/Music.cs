using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayListServer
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
            return Name + "$" + Singer + "$" + Id;

        }
    }
}
