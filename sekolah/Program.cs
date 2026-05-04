using System;
using System.Collections.Generic;

namespace sekolah
{
    class Program
    {
        static void Main(string[] args)
        {
            Sekolah InternationalSchool = new Sekolah();

            SiswaSD s1 = new SiswaSD { Nama = "Kya", Umur = 10, Kelas = "4 SD" };
            SiswaSMA s2 = new SiswaSMA { Nama = "Jayden", Umur = 17, Kelas = "12 Sains" };
            GuruMatematika g1 = new GuruMatematika { Nama = "Sir Jay", Umur = 40, MataPelajaran = "Math" };
            GuruBahasa g2 = new GuruBahasa { Nama = "Sir Zheng", Umur = 35, MataPelajaran = "Bahasa Mandarin" };

            InternationalSchool.TambahOrang(s1);
            InternationalSchool.TambahOrang(s2);
            InternationalSchool.TambahOrang(g1);
            InternationalSchool.TambahOrang(g2);

            Console.WriteLine("INTERNATIONAL SCHOOL");
            InternationalSchool.DaftarOrang();

            Console.WriteLine("Nomor 1");
            g1.Aktivitas();
            s2.Aktivitas();

            Console.WriteLine("Nomor 2");
            g1.MengajarHitung();

            Console.WriteLine("Nomor 3");
            g1.InfoOrang();
            Console.WriteLine("Mapel: " + g1.MataPelajaran);

            Console.WriteLine("Nomor 4");
            s2.UjianNasional();

            Console.WriteLine("Nomor 5");
            Orang orangs1 = new SiswaSD { Nama = "Kya", Umur = 10, Kelas = "4 SD" };
            orangs1.Aktivitas();
        }
    }
}