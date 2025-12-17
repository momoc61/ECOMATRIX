using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOMATRIX
{
    public static class Session
    {
        public static int KullaniciID { get; set; }
        public static string KullaniciAdi { get; set; }
        public static string Email { get; set; }
        public static string Rol { get; set; }
        public static int Durum { get; set; }
        public static string SifreHash { get; set; }
    }
}
