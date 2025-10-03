using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Jmcareadmin.Helper
{
    public class Konstan
    {
        public static string prefix = "~/Service1.svc";
        public static string koneksiJMCare = System.Configuration.ConfigurationManager.ConnectionStrings["JM_Care"].ConnectionString.ToString();

        public static string tag_sukses = "Sukses";
        public static string tag_gagal = "Gagal";
        public static string tag_200 = "200";
        public static string tag_100 = "100";
    }
}