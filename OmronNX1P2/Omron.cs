using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmronNX1P2
{
    public class Omron
    {
        public string Ip { get; set; }
        public int Port { get; set; }
        public byte SA1 { get; set; }
        public byte DA1 { get; set; }
        public byte DA2 { get; set; }
    }
}
