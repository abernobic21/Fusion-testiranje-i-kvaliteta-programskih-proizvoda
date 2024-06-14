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
			return PasswordStrength.VeryWeak;
		}
	}
}
