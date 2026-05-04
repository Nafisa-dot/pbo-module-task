using System;
using System.Collections.Generic;
using System.Text;

namespace sekolah
{
    public class GuruBahasa : Guru
    {
        public void MengajarBahasa() => Console.WriteLine($"{Nama} sedang mengajarkan puisi.");
    }
}
