using BusinessLogicLayer.Email_classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace BusinessLogic.UnitTests.Email_classes {
    public class AccountLockedEmailContentGenerator_Tests {

        [Fact]
        public void AccountLockedEmailContentGenerator_GivenClassExists() {
            //Act
            AccountLockedEmailContentGenerator accountLockedEmailGenerator = new AccountLockedEmailContentGenerator();
        }
    }
}
