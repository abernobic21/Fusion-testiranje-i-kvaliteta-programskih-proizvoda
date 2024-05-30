using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmailTest
{
    public static class ConfirmationCodeGenerator
    {

        private const string Characters = "ABCDEFGHIJKLMNOPRQSTUVZYX0123456789";
        private static Random Random = new Random();

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public static string GeneratedCode()
        {
            string code = "";

            for(int i = 0; i<6; i++)
            {
                code += Characters[Random.Next(Characters.Length)];
            }

            return code;
        }
    }
}
