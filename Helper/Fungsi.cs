using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.IO;

namespace Jmcareadmin.Helper
{
    public class Fungsi
    {
        public static int safetyReaderNullInt(SqlDataReader rider, string namaField)
        {
            int hasil = rider.IsDBNull(rider.GetOrdinal(namaField)) ? 0 : Convert.ToInt32(rider[namaField]);
            return hasil;
        }

        public static string safetyReaderNullString(SqlDataReader rider, string namaField)
        {
            string hasil = rider.IsDBNull(rider.GetOrdinal(namaField)) ? "" : Convert.ToString(rider[namaField]);
            return hasil;
        }

        public static string Encrypt(string strText, string strEncrKey)
        {
            byte[] byKey;
            byte[] IV = new byte[] { 18, 52, 86, 120, 144, 171, 205, 239 };
            try
            {
                byKey = System.Text.Encoding.UTF8.GetBytes(strEncrKey.Substring(0, 8));
                DESCryptoServiceProvider des = new DESCryptoServiceProvider();
                byte[] inputByteArray = Encoding.UTF8.GetBytes(strText);
                MemoryStream ms = new MemoryStream();
                CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(byKey, IV), CryptoStreamMode.Write);
                cs.Write(inputByteArray, 0, inputByteArray.Length);
                cs.FlushFinalBlock();
                return Convert.ToBase64String(ms.ToArray());
            }
            catch (Exception ex)
            {
                return ex.Message;
            }

        }

        //public static List<T> ConvertToListObject<T>(SqlDataReader rd) where T : class, new()
        //{
        //    Type type = typeof(T);
        //    var accessor = TypeAccessor.Create(type);
        //    var members = accessor.GetMembers();
        //    T t;
        //    var list = new List<T>();
        //    while (rd.Read())
        //    {
        //        t = new T();
        //        for (int i = 0; i < rd.FieldCount; i++)
        //        {
        //            if (!rd.IsDBNull(i))
        //            {
        //                string fieldName = rd.GetName(i);

        //                if (members.Any(m => string.Equals(m.Name, fieldName, StringComparison.OrdinalIgnoreCase)))
        //                {
        //                    accessor[t, fieldName] = rd.GetValue(i);
        //                }
        //            }
        //        }
        //        list.Add(t);
        //    }

        //    return list;
        //}

        //public static T ConvertToObject<T>(SqlDataReader rd) where T : class, new()
        //{
        //    Type type = typeof(T);
        //    var accessor = TypeAccessor.Create(type);
        //    var members = accessor.GetMembers();
        //    var t = new T();

        //    for (int i = 0; i < rd.FieldCount; i++)
        //    {
        //        if (!rd.IsDBNull(i))
        //        {
        //            string fieldName = rd.GetName(i);

        //            if (members.Any(m => string.Equals(m.Name, fieldName, StringComparison.OrdinalIgnoreCase)))
        //            {
        //                accessor[t, fieldName] = rd.GetValue(i).ToString().TrimEnd();
        //            }
        //        }
        //    }

        //    return t;
        //}
    }
}