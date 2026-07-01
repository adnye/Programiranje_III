using Studentska.Data.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Studentska.Data.IspitIB230014
{
    public class StudentiPraksaIB230014
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; }
        public int KompanijaId { get; set; }
        public KompanijeIB230014 Kompanija { get; set; }
        public DateTime DatumPrijave { get; set; }
        public int StatusId { get; set; }
        public StatusIB230014 Status { get; set; }
        public DateTime? DatumPromjeneStatusa { get; set; }
    }
}
