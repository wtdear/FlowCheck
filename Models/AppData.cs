using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowCheck.Models
{
    public class AppData
    {
        public List<Room> Rooms { get; set; } = new List<Room>();
        public List<Flower> Flowers { get; set; } = new List<Flower>();
        public List<Schedule> Schedules { get; set; } = new List<Schedule>();
    }
}
