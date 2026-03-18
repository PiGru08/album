using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    public class Utwor
    {
        public string tytyl { get; set; }
        public string nazwaWykonwacy { get; set; }
        public int liczbaUtowrow { get; set; }
        public int rokWydania { get; set; }
        public int liczbaPobarn { get; set; }

        public Utwor(string tytyl, string nazwaWykonwacy, int liczbaUtowrow, int rokWydania, int liczbaPobarn)
        {
            this.tytyl = tytyl;
            this.nazwaWykonwacy = nazwaWykonwacy;
            this.liczbaUtowrow = liczbaUtowrow;
            this.rokWydania = rokWydania;
            this.liczbaPobarn = liczbaPobarn;
        }
    }
      
    }
