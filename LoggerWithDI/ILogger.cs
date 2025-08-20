using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoggerWithDI
{
    public interface ILogger
    {
        void Log(string message);
    }
}
