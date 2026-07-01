using Studentska.Data.IspitIB230014;
using Studentska.Servis.Servisi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Studentska.Servis.IspitIB230014
{
    public class StatusIB230014Servis : BaseServis<StatusIB230014>
    {
        public List<StatusIB230014> getAllStatuse()
        {
            return _dbContext.StatusIB230014.ToList(); 
        }
    }
}
