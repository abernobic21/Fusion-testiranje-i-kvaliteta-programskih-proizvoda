using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiesLayer {
    public partial class Attendee {
        public override string ToString() {
            return TeamMember.User.Username;
        }
    }
}
