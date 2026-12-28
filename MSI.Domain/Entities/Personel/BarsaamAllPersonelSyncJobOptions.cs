using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSI.Domain.Entities.Personel
{
    public class BarsaamAllPersonelSyncJobOptions
    {
        public bool Enabled { get; set; }

        public bool UseDailySchedule { get; set; }

        public int DailyRunHour { get; set; }

        public int IntervalHours { get; set; }

        public int IntervalMinutes { get; set; }

        public bool getEmployeeSpecGroup { get; set; }

        public bool getEmployeeSpec { get; set; }
    }
}
