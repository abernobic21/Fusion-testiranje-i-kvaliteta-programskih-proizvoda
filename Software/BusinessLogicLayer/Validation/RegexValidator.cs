using System.Text.RegularExpressions;

namespace BusinessLogicLayer.Validation
{
	public  static class RegexValidator
	{
		public static bool ContainsSpecialCharacters(string text)
		{
			Regex regex = new Regex(@"[^a-zA-Z0-9\s]");
			return regex.IsMatch(text);
		}
	}
}
