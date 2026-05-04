using System;
using System.Collections.Generic;

namespace TugasSekolah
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

    public class SiswaSD : Siswa
    {
        public void Main() => Console.WriteLine($"{Nama} sedang bermain petak umpet.");
    }

    public class SiswaSMA : Siswa
    {
        public void UjianNasional() => Console.WriteLine($"{Nama} sedang mengerjakan soal UN.");
    }

    public class GuruMatematika : Guru
    {
        public void MengajarHitung() => Console.WriteLine($"{Nama} sedang mengajarkan perkalian.");
    }

    public class GuruBahasa : Guru
    {
        public void MengajarBahasa() => Console.WriteLine($"{Nama} sedang mengajarkan puisi.");
    }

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