using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Targil6._1_GayaAndElla_
{
    internal class DBConnection
    {
        string strCon = @"Data Source=GAYA_COMPUTER\SQLEXPRESS;Initial Catalog=StoreDB;Integrated Security=True;TrustServerCertificate=True";
        string strCmd;
        SqlConnection con;
        SqlCommand cmd;
        SqlDataReader rdr;

        public DBConnection()
        {
            con = new SqlConnection(strCon);
        }

        public string ReadItemsTable()
        {
            string res = "";

            try
            {
                con.Open();

                strCmd = @"select * from TBItems";

                cmd = new SqlCommand(strCmd, con);

                rdr = cmd.ExecuteReader();

                while (rdr.Read())
                {
                    Item i = new Item(
                        int.Parse(rdr["Code"].ToString()),
                        rdr["Name"].ToString(),
                        rdr["Description"].ToString(),
                        int.Parse(rdr["Price"].ToString())
                    );

                    res += i.ToString() + "\n";
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                if (con != null)
                    con.Close();
            }

            return res;
        }

        public int AddItemToDB(Item item)
        {
            int rowsAffected = 0;
            try
            {
                con.Open();
                strCmd = @"INSER INTO TBItems(Name,Description,Price)" + "VALUES ('{item.Name}','{item.Description}', {item.Price})";
                cmd = new SqlCommand(strCmd, con);
                rowsAffected = cmd.ExecuteNonQuery();


            }
            catch (Exception e)
            {

                Console.WriteLine(e.Message);
            }
            finally
            {
                if (con != null)
                    con.Close();
            }


            return rowsAffected;
        }

        public int DeleteItemFromDB(int code)
        {
            int delRowsAffected = 0;

            try
            {
                con.Open();
                strCmd = @"DELETE FROM TBItems WHERE Code = {Code}";
                cmd = new SqlCommand(strCmd, con);
                delRowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {

                Console.WriteLine(e.Message);
            }
            finally
            {
                if (con != null)
                    con.Close();
            }
            return delRowsAffected;
        }

    }

}
