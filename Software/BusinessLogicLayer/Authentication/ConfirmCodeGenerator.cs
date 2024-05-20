using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmailTest
{
    public class ConfirmCodeGenerator
    {
        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public string GeneratedCode()
        {
            string code = "";
            string character = "ABCDEFGHIJKLMNOPRQSTUVZYX0123456789";
            Random random = new Random();

            for(int i = 0; i<6; i++)
            {
                code += character[random.Next(character.Length)];
            }

            return code;
        }
    }
}
