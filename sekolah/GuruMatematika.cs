using System;
using System.Collections.Generic;
using System.Text;

namespace sekolah
{
    public class GuruMatematika : Guru
    {
        public void MengajarHitung() => Console.WriteLine($"{Nama} sedang mengajarkan perkalian.");
    }

}
