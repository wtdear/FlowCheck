using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowCheck.Models
{
    public class Schedule
    {
        public int ScheduleId { get; set; }
        public Flower FlowerId { get; set; }
        public bool IsWatered { get; set; }
        public DateTime LastWateredDate { get; set; }
    }
}
