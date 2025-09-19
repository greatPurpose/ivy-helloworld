using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace helloworld.Apps
{
    [App(icon: Icons.Box)]
    public class CounterApp : ViewBase
    {
        public override object? Build()
        {
            return "HelloWorld";
        }
    }
}
