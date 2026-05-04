using System;
using System.Collections.Generic;
using System.Text;

namespace sekolah
{
    public class Orang
    {
        public string Nama { get; set; }
        public int Umur { get; set; }

        public virtual void Aktivitas()
        {
            Console.WriteLine($"{Nama} sedang beraktivitas secara umum.");
        }

        public void InfoOrang()
        {
            Console.WriteLine($"Nama: {Nama}, Umur: {Umur}");
        }
    }
}
