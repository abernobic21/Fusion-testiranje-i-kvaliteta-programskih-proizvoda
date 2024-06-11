using System.Configuration;
using System.Data.SqlClient;
namespace BusinessLogic.IntegrationTests
{
	internal class DatabaseHelper
	{
		private static SqlConnection _connection;

		public static void ResetDatabase()
		{
			Connect();

			Disconnect();
		}

		private static void Disconnect()
		{
			if (_connection != null && _connection.State != System.Data.ConnectionState.Closed)
			{
				_connection.Close();
				_connection.Dispose();
				_connection = null;
			}
		}

		private static void Connect()
		{
			string connectionString = ConfigurationManager.ConnectionStrings["TestDatabase"].ConnectionString;
			_connection = new SqlConnection(connectionString);
			_connection.Open();
		}

		private static void ExecuteSqlCommand(string sqlCommand)
		{
			using (SqlCommand command = new SqlCommand(sqlCommand, _connection))
			{
				command.ExecuteNonQuery();
			}
		}

	}
}
