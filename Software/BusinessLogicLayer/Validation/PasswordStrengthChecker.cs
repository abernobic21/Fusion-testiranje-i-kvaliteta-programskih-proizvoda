using Org.BouncyCastle.Utilities.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Validation
{
	public class PasswordStrengthChecker
	{
		public enum PasswordStrength
		{
			VeryWeak = 0,
			Weak,
			Moderate,
			Strong,
		}

		public PasswordStrength CheckStrength(string password)
		{
			int score = 0;

			if (password.Length<8)
			{
				return PasswordStrength.VeryWeak;
			}
			else if (password.Length < 10)
			{
				score += 1;
			}
			else if(password.Length == 10)
			{
				score += 3;
			}
			else if (password.Length == 11)
			{
				score += 5;
			}
			else
			{
				score += 8;
			}

			if (score < 2)//0-1
			{
				return PasswordStrength.VeryWeak;
			}
			else if (score < 5)//3-4
			{
				return PasswordStrength.Weak;
			}
			else if (score < 7)//5-6
			{
				return PasswordStrength.Moderate;
			}
			else
			{
				return PasswordStrength.Strong;
			}
		}
	}
}
