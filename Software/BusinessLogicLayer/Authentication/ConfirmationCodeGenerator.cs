using System;

namespace BusinessLogicLayer.Authentication {
    public static class ConfirmationCodeGenerator {

        private const string Characters = "ABCDEFGHIJKLMNOPRQSTUVZYX0123456789";
        private static Random Random = new Random();

        /// <summary>
        /// <Author>Gabriel Vesel</Author>
        /// </summary>
        public static string GeneratedCode() {
            string code = "";

            for (int i = 0; i < 6; i++) {
                code += Characters[Random.Next(Characters.Length)];
            }

            return code;
        }
    }
}
