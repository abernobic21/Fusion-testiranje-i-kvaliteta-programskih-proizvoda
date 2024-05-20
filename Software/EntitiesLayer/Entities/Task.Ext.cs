using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace EntitiesLayer
{
    public partial class Task
    {
        public TimeSpan? GetTaskDuration()
        {
            if(FinishTime.HasValue && StartTime.HasValue) 
            { 
                return FinishTime - StartTime; 
            }
            else {
                return null;
            }

        }

        public TimeSpan? GetTaskDelay()
        {


            if (FinishTime.HasValue)
            {
                return FinishTime - Deadline;
            }
            else
            {
                return null;
            }

        }
    }
}
