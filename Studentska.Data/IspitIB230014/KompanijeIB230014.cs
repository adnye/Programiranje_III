using Studentska.Data.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Studentska.Data.IspitIB230014
{
    public class KompanijeIB230014
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
        public int GradId { get; set; }
        public Grad Grad { get; set; }
        public string Adresa { get; set; }
        public string Url { get; set; }
        public byte[] Slika { get; set; }
        public int MaksimalanBrojStudenata { get; set; }
        public bool Aktivna { get; set; }
    }
}
