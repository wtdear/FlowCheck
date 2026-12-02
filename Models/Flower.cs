using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowCheck.Models
{
    public class Flower
    {
        public int FlowerId { get; set; }
        public string Name { get; set; }
        public int Periodicity { get; set; }
        public DateTime LastWateredDate { get; set; }
        public int? RoomId { get; set; }
        public string ImagePath { get; set; } = null;
    }
}
