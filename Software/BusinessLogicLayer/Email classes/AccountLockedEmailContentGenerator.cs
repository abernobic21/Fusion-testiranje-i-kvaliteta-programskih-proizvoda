using EmailTest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Email_classes {
    
    public class AccountLockedEmailContentGenerator : EmailContentGenerator {

        protected override string GenerateHeader() {

            string header;
            header = "<header>";
            header += " <h1> Vaš korisnički račun je blokiran </h1>";
            header += "</header>";

            return header;

        }

        protected override string GenerateBody() {
            throw new NotImplementedException();
        }

        protected override string GenerateFooter() {
            throw new NotImplementedException();
        }

        public override MailMessage GenerateEmailContent() {
            throw new NotImplementedException();
        }
    }

}
