using iText.Layout.Element;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace BusinessLogicLayer.Validation
{
	public static class PasswordStrengthChecker
	{
		public enum PasswordStrength
		{
			[Description("Vrlo slaba")]
			VeryWeak = 0,
			[Description("Slaba")]
			Weak,
			[Description("Srednje jaka")]
			Moderate,
			[Description("Jaka")]
			Strong,
		}

		public static PasswordStrength CheckStrength(string password)
		{
			int score = CalculateScore(password);

			return DeterminePasswordStrength(score);
		}

		private static int CalculateScore(string password)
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
			score += CalculateCommonPatternsPenalty(password);

			return score;


		}
		private static int CalculateLengthScore(int length)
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
				return 20;
			}
		}	

		private static int CalculateUpperCaseScore(string password)
		{
			return password.Any(char.IsUpper) ? 2 : 0;

		}

		private static int CalculateDigitScore(string password)
		{
			return password.Any(char.IsNumber) ? 2 : 0;

		}

		private static int CalculateSpecialCharacterScore(string password)
		{
			return RegexValidator.ContainsSpecialCharacters(password) ? 2 : 0;

		}

		private static int CalculateRepeatedCharacterPenalty(string password)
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

		private static int CalculateSequentialCharacterPenalty(string password)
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

		private static int CalculateCommonPatternsPenalty(string password)
		{
			List<string> patterns = new List<string> {  "admin", "qwerty", "password", "p@ssword" };

			foreach(var pattern in patterns)
			{
				if (password.Contains(pattern))
				{
					return -3;
				}
			}
			return 0;
		}


		private  static PasswordStrength DeterminePasswordStrength(int score)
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
