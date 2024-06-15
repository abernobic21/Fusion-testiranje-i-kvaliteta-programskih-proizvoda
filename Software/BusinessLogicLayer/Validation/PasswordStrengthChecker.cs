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
			if (password.Length < 8)
			{
				return 0;
			}

			int score = CalculateLengthScore(password.Length);
			score += CalculateUpperCaseScore(password);
			score += CalculateDigitScore(password);
			score += CalculateSpecialCharacterScore(password);

			score += CalculateRepeatedCharacterPenalty(password);
			score += CalculateSequentialCharacterPenalty(password);

			return score;


		}
		private int CalculateLengthScore(int length)
		{
			if (length < 9)
			{
				return 0;
			}
			else if (length == 9)
			{
				return 1;
			}
			else if (length == 10)
			{
				return 3;
			}
			else if (length == 11)
			{
				return 5;
			}
			else
			{
				return 8;
			}
		}	

		private int CalculateUpperCaseScore(string password)
		{
			return password.Any(char.IsUpper) ? 2 : 0;

		}

		private int CalculateDigitScore(string password)
		{
			return password.Any(char.IsNumber) ? 2 : 0;

		}

		private int CalculateSpecialCharacterScore(string password)
		{
			return RegexValidator.ContainsSpecialCharacters(password) ? 2 : 0;

		}

		private int CalculateRepeatedCharacterPenalty(string password)
		{
			for (int i = 0; i < password.Length - 2; i++)
			{
				if (password[i] == password[i + 1] && password[i] == password[i + 2])
				{
					return -2;
				}
			}
			return 0;
		}

		private int CalculateSequentialCharacterPenalty(string password)
		{
			for (int i = 0; i < password.Length - 2; i++)
			{
				if (password[i + 1] == password[i] + 1 && password[i + 2] == password[i] + 2)
				{
					return -2;
				}
			}
			return 0;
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
