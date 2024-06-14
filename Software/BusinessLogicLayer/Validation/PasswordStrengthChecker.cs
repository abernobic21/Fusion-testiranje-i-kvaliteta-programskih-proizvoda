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
			int score = CalculateScore(password);

			return DeterminePasswordStrength(score);
		}

		private int CalculateScore(string password)
		{
			int score;

			if (password.Length < 8)
			{
				return 0;
			}
			else if (password.Length < 10)
			{
				score = 1;
			}
			else if (password.Length == 10)
			{
				score = 3;
			}
			else if (password.Length == 11)
			{
				score = 5;
			}
			else
			{
				score = 8;
			}
			
			if (password.Any(char.IsUpper))
			{
				score += 2;
			}
			
			return score;


		}


		private PasswordStrength DeterminePasswordStrength(int score)
		{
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
