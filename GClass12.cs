using System.Data;
using System.Data.SQLite;

public class GClass12
{
	internal static GClass12 gclass12_0;

	internal string string_0 = "Data Source=database/db_post.db;Version=3;";

	public static GClass12 GClass12_0
	{
		get
		{
			if (gclass12_0 == null)
			{
				gclass12_0 = new GClass12();
			}
			return gclass12_0;
		}
		private set
		{
			gclass12_0 = value;
		}
	}

	private GClass12()
	{
	}

	public DataTable method_0(string string_1)
	{
		DataTable dataTable = new DataTable();
		using (SQLiteConnection sQLiteConnection = new SQLiteConnection(string_0))
		{
			sQLiteConnection.Open();
			SQLiteCommand cmd = new SQLiteCommand(string_1, sQLiteConnection);
			SQLiteDataAdapter sQLiteDataAdapter = new SQLiteDataAdapter(cmd);
			sQLiteDataAdapter.Fill(dataTable);
			sQLiteConnection.Close();
		}
		return dataTable;
	}

	public int method_1(string B61A4529)
	{
		int result = 0;
		try
		{
			using SQLiteConnection sQLiteConnection = new SQLiteConnection(string_0);
			sQLiteConnection.Open();
			SQLiteCommand sQLiteCommand = new SQLiteCommand(B61A4529, sQLiteConnection);
			result = sQLiteCommand.ExecuteNonQuery();
			sQLiteConnection.Close();
		}
		catch
		{
		}
		return result;
	}

	public object method_2(string string_1)
	{
		object result = 0;
		using (SQLiteConnection sQLiteConnection = new SQLiteConnection(string_0))
		{
			sQLiteConnection.Open();
			SQLiteCommand sQLiteCommand = new SQLiteCommand(string_1, sQLiteConnection);
			long num = (long)sQLiteCommand.ExecuteScalar();
			result = (int)num;
			sQLiteConnection.Close();
		}
		return result;
	}
}
