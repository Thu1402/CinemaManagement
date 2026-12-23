using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaManagement.CinemaManagement.GUI
{
    public static class Session
    {
        public static int MaNV { get; set; }
        public static string TenNV { get; set; }
        public static string ChucVu { get; set; }
        public static string VaiTro { get; set; }

        public static void Clear()
        {
            MaNV = 0;
            TenNV = null;
            ChucVu = null;
            VaiTro = null;
        }
    }

}
