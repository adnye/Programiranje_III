using Studentska.Data.IspitIB230014;
using Studentska.Servis.Servisi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Studentska.Servis.IspitIB230014
{
    public class KompanijeIB230014Servis : BaseServis<KompanijeIB230014>
    {
        public List<KompanijeIB230014> getAktivne()
        {
            return _dbContext.KompanijeIB230014.Where(x => x.Aktivna == true).ToList();
        }
    }
}
