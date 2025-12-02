namespace DesignPattern.Factory
{
    public static class DatabaseFactory
    {
        public static IDatabase CreateDatabase(DatabaseType databaseType)
        {
            IDatabase database;
            if (databaseType == DatabaseType.Oracle)
            {
                database = new OracleDatabase();
            }
            else
            {
                database = new SqlServerDatabase();
            }
            return database;
        }
    }
}
