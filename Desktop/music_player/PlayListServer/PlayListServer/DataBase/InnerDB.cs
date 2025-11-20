using System;
using System.Data;
using System.Data.SqlClient;

namespace WoosongBit.DataBase
{
    internal class InnerDB
    {
        private SqlConnection scon = null;

        #region 연결 및 종료 (수정 필요없음)
        public bool Start(string SERVER_NAME, string DB_NAME, string CONNECT_ID, string CONNECT_PW)
        {
            try
            {
                string constr = string.Format(@"Data Source={0};Initial Catalog={1};User ID={2};Password={3}",
                    SERVER_NAME, DB_NAME, CONNECT_ID, CONNECT_PW);

                //string constr = string.Format(@"Server={0};Database={1};UID={2};PWD={3}",
                // SERVER_NAME, DB_NAME, CONNECT_ID, CONNECT_PW);

                scon = new SqlConnection(constr);
                scon.Open(); //연결 열기
                             //작업 수행
                return true;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }

        }
        public void ConnectionInfo()
        {
            if (scon.State == ConnectionState.Open)
            {

                Console.WriteLine(scon.WorkstationId);
                Console.WriteLine(scon.ServerVersion);
                Console.WriteLine(scon.PacketSize);
                Console.WriteLine(scon.ConnectionTimeout);
                Console.WriteLine(scon.ConnectionString);
                Console.WriteLine(scon.Database);
                Console.WriteLine(scon.DataSource);
                Console.WriteLine(scon.State);

            }
            else
            {
                Console.WriteLine("Close 상태");
            }
        }
        public bool Close()
        {
            try
            {
                scon.Close();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }
        #endregion

        #region 명령 (수정 필요없음)
        // insert, update, delete 용도로 사용
        public bool ExSqlCommand(SqlCommand scom)
        {
            try
            {
                scom.Connection = scon;

                int ret = scom.ExecuteNonQuery();
                if (ret == 0) throw new Exception("영향받은 행이 없다");

                return true;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;

            }
            finally // 무조건 실행되는 영역 (try -> finally or try->catch->finally)
            {
                scom.Dispose();
            }
        }
        // select 용도로 사용 ( 하나의 값을 반환 )
        public object ExSqlScalarCommand(string comstr)
        {
            SqlCommand scom = null;

            try
            {
                scom = new SqlCommand(comstr, scon);

                scom.CommandType = CommandType.Text; // 쿼리문 (디폴트)

                object ret = scom.ExecuteScalar();
                if (ret == null) throw new Exception("정보가 없다");

                return ret;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;

            }
            finally // 무조건 실행되는 영역 (try -> finally or try->catch->finally)
            {
                scom.Dispose();
            }
        }

        // 삭제
        // selecct 용도로 사용 ( 다중 칼럼 다중 로우 )
        public string ExSqlReaderCommand(SqlCommand scom, int col_size)
        {
            //SqlCommand scom = null;
            SqlDataReader reader = null;

            try
            {
                scom.Connection = scon;
                reader = scom.ExecuteReader();

                string temp = string.Empty;
                while (reader.Read())
                {
                    int i = 0;
                    for (i = 0; i < col_size - 1; i++)
                    {
                        temp += reader[i].ToString() + "#";
                    }
                    temp += reader[i] + "@";
                }

                temp = temp.Trim('@');


                return temp;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;

            }
            finally // 무조건 실행되는 영역 (try -> finally or try->catch->finally)
            {
                reader.Close();
                scom.Dispose();
            }
        }
        public string ExSqlReaderCommand(string comstr, int col_size)
        {
            SqlCommand scom = null;
            SqlDataReader reader = null;

            try
            {
                scom = new SqlCommand(comstr, scon);

                scom.CommandType = CommandType.Text; // 쿼리문 (디폴트)

                reader = scom.ExecuteReader();

                string temp = string.Empty;
                while (reader.Read())
                {
                    int i = 0;
                    for (i = 0; i < col_size - 1; i++)
                    {
                        temp += reader[i].ToString() + "#";
                    }
                    temp += reader[i] + "@";
                }

                temp = temp.Trim('@');


                return temp;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;

            }
            finally // 무조건 실행되는 영역 (try -> finally or try->catch->finally)
            {
                reader.Close();
                scom.Dispose();
            }
        }
        #endregion
    }
}
