using System;
namespace SoundPlayer
{
    public class Member
    {
        public string Id { get; set; }
        public string Pw { get; set; }
        public string Name { get; set; }

        public Member(string id, string pw, string name)
        {
            Id = id;
            Pw = pw;
            Name = name;
        }

        public override string ToString()
        {
            return Id+ " " + Pw+ " " + Name;
        }

    }
}
