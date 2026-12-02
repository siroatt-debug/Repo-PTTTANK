using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Security.Cryptography;
using System.IO;
using System.Text;
using System.Net.Mail;

namespace RequestSafety.App_Code
{
    public class MyFunction
    {
        public static class Global
        {
            // set password
            public const string strPassword = "RequestSafety9$8@";

            // set permutations
            public const String strPermutation = "okdsxoioxbs";
            public const Int32 bytePermutation1 = 0x19;
            public const Int32 bytePermutation2 = 0x59;
            public const Int32 bytePermutation3 = 0x17;
            public const Int32 bytePermutation4 = 0x41;
        }

        // encoding
        public static string Encrypt(string strData)
        {
            string res = "";
            if (strData != "") res = Convert.ToBase64String(Encrypt(Encoding.UTF8.GetBytes(strData)));
            return res;
        }


        // decoding
        public static string Decrypt(string strData)
        {
            string res = "";
            if (strData != "") res = Encoding.UTF8.GetString(Decrypt(Convert.FromBase64String(strData)));
            return res;
        }

        // encrypt
        public static byte[] Encrypt(byte[] strData)
        {
            PasswordDeriveBytes passbytes =
            new PasswordDeriveBytes(Global.strPermutation,
            new byte[] { Global.bytePermutation1,
                         Global.bytePermutation2,
                         Global.bytePermutation3,
                         Global.bytePermutation4
            });

            MemoryStream memstream = new MemoryStream();
            Aes aes = new AesManaged();
            aes.Key = passbytes.GetBytes(aes.KeySize / 8);
            aes.IV = passbytes.GetBytes(aes.BlockSize / 8);

            CryptoStream cryptostream = new CryptoStream(memstream,
            aes.CreateEncryptor(), CryptoStreamMode.Write);
            cryptostream.Write(strData, 0, strData.Length);
            cryptostream.Close();
            return memstream.ToArray();
        }

        // decrypt
        public static byte[] Decrypt(byte[] strData)
        {
            PasswordDeriveBytes passbytes =
            new PasswordDeriveBytes(Global.strPermutation,
            new byte[] { Global.bytePermutation1,
                         Global.bytePermutation2,
                         Global.bytePermutation3,
                         Global.bytePermutation4
            });

            MemoryStream memstream = new MemoryStream();
            Aes aes = new AesManaged();
            aes.Key = passbytes.GetBytes(aes.KeySize / 8);
            aes.IV = passbytes.GetBytes(aes.BlockSize / 8);

            CryptoStream cryptostream = new CryptoStream(memstream,
            aes.CreateDecryptor(), CryptoStreamMode.Write);
            cryptostream.Write(strData, 0, strData.Length);
            cryptostream.Close();
            return memstream.ToArray();
        }

        public static string thaiDate(DateTime dt)
        {
            string res = "";
            if (dt != DateTime.MinValue)
            {
                int dy = dt.Day;
                int mnt = dt.Month;
                int yr = dt.Year;
                if (yr < 2500) yr += 543;
                res = dy.ToString();
                string mstr = "";
                switch (mnt)
                {
                    case 1: mstr = "มกราคม"; break;
                    case 2: mstr = "กุมภาพันธ์"; break;
                    case 3: mstr = "มีนาคม"; break;
                    case 4: mstr = "เมษายน"; break;
                    case 5: mstr = "พฤษภาคม"; break;
                    case 6: mstr = "มิถุนายน"; break;
                    case 7: mstr = "กรกฎาคม"; break;
                    case 8: mstr = "สิงหาคม"; break;
                    case 9: mstr = "กันยายน"; break;
                    case 10: mstr = "ตุลาคม"; break;
                    case 11: mstr = "พฤศจิกายน"; break;
                    case 12: mstr = "ธันวาคม"; break;
                }
                res += " " + mstr + " " + yr.ToString();
            }
            return res;
        }
        public static string SaveGetString(SqlDataReader rd, string fname)
        {
            string str = "";
            if (!rd.IsDBNull(rd.GetOrdinal(fname))) str = (string)rd[fname];
            return str;
        }

        public static Int32 SaveGetInt32(SqlDataReader rd, string fname)
        {
            Int32 i = 0;
            if (!rd.IsDBNull(rd.GetOrdinal(fname))) i = Convert.ToInt32(rd[fname]);
            return i;
        }

        public static Int32 SaveGetInt32(DataRow dr, string fname)
        {
            Int32 i = 0;
            if (!dr.IsNull(fname)) i = Convert.ToInt32(dr[fname]);
            return i;
        }

        public static Int64 SaveGetInt64(SqlDataReader rd, string fname)
        {
            Int64 i = 0;
            if (!rd.IsDBNull(rd.GetOrdinal(fname))) i = Convert.ToInt64(rd[fname]);
            return i;
        }

        public static Boolean SaveGetBoolean(SqlDataReader rd, string fname)
        {
            Boolean b = false;
            if (!rd.IsDBNull(rd.GetOrdinal(fname))) b = Convert.ToBoolean(rd[fname]);
            return b;
        }
        public static Boolean SaveGetBoolean(DataRow dr, string fname)
        {
            Boolean b = false;
            
            if (!dr.IsNull(fname)) b = Convert.ToBoolean(dr[fname]);
            return b;
        }

        public static DateTime SaveGetDateTime(SqlDataReader rd, string fname)
        {
            DateTime dt = DateTime.MinValue;
            if (!rd.IsDBNull(rd.GetOrdinal(fname))) dt = Convert.ToDateTime(rd[fname]);
            return dt;
        }

        public static SqlConnection GetDbConnection()
        {
            string connectionstring = ConfigurationManager.ConnectionStrings["dbconnection"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionstring);
            connection.Open();
            return connection;
        }

    }
}