using System;
using System.Collections.Generic;
using System.Text;

namespace sekolah
{
    public class Guru : Orang
    {
        public string MataPelajaran { get; set; }

        public void Mengajar()
        {
            Console.WriteLine($"Guru {Nama} sedang mengajar {MataPelajaran}.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} adalah seorang Guru yang sedang menyiapkan materi.");
        }
    }
}
