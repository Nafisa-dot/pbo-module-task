using System;
using System.Collections.Generic;
using System.Text;

namespace sekolah
{
    public class Sekolah
    {
        private List<Orang> daftarOrang = new List<Orang>();

        public void TambahOrang(Orang orang)
        {
            daftarOrang.Add(orang);
        }

        public void DaftarOrang()
        {
            Console.WriteLine("DAFTAR ANGGOTA SEKOLAH");
            foreach (var orang in daftarOrang)
            {
                orang.InfoOrang();
                orang.Aktivitas();
            }
        }
    }
}
