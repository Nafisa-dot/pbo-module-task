using System;
using System.Collections.Generic;
using System.Text;

namespace sekolah
{
    public class Siswa : Orang
    {
        public string Kelas { get; set; }

        public void Belajar()
        {
            Console.WriteLine($"{Nama} sedang belajar di kelas {Kelas}.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} adalah seorang Siswa yang sedang belajar.");
        }
    }
}
