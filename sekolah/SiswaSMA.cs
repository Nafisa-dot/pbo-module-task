using System;
using System.Collections.Generic;
using System.Text;

namespace sekolah
{
    public class SiswaSMA : Siswa
    {
        public void UjianNasional() => Console.WriteLine($"{Nama} sedang mengerjakan soal UN.");
    }
}
