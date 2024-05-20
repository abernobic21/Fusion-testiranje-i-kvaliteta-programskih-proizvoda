using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiesLayer
{
    public partial class Project
    {
        public override string ToString() {
            return Name;
        }

        public TimeSpan? GetProjectDuration()
        {
            if (FinishDate.HasValue)
                return FinishDate - StartDate;
            else return null;
        }

        public TimeSpan? GetProjectDelay()
        {
            if (FinishDate.HasValue)
                return FinishDate - Deadline;
            else return null;

        }

    }
}
