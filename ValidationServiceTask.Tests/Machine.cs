using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ValidationAttributes;

namespace ValidationServiceTask.Tests
{
    public class Machine
    {
        public Machine()
        {
            this.MachinesCode = string.Empty;
        }

        public Machine(int lifeTime, string machineName)
            : base()
        {
            this.LifeTime = lifeTime;
            this.MachineName = machineName;
        }

        [Range(5, 15), Required]
        public int LifeTime { get; init; }

        [Required]
        public string MachineName { get; set; }

        [StringLength(8, 16), Required]
        public string MachinesCode { get; set; }
    }
}
