using SoundPlayer;
using SoundPlayer.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using WoosongBit.DataBase;

namespace Manager
{
    internal partial class MusicManager
    {
        MyDB db = new MyDB();

        public bool ConnectDB()
        {
            try
            {
                return db.Start();
            }
            catch (Exception ex)
            {
                return false;
                throw ex;
            }
        }

        // 회원가입 //DB에 회원정보 저장
        public bool MemberInsert(string id, string pw, string name)
        {
            try
            {
                return db.MemberInsert(id, pw, name);
            }
            catch (Exception ex)
            {
                return false;
                throw ex;
            }
        }
        public string MemberSelect(string id, string pw)
        {
            try
            {
                return db.MemberSelect(id, pw);
            }
            catch (Exception ex)
            {
                return null;
                throw ex;
            }
        }
   
        public List<PlayLists> PlayListByUser()
        {
            try
            {
                return db.PlayListByUser();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
