using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowCheck.Models
{
    public class Room
    {
        public int RoomId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; } = null;
        public List<Flower> Flowers { get; set; } = new List<Flower>();
    }
}
