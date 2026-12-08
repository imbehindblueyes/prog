using System;

namespace Lab5
{
    public interface Database
    {
        void query(string sql);
    }

    public class RealDatabase : Database
    {
        public void query(string sql)
        {
            Console.WriteLine("Выполняется запрос: " + sql);
        }
    }

    public class DatabaseProxy : Database
    {
        private RealDatabase database;
        private bool hasAccess;

        public DatabaseProxy(bool hasAccess)
        {
            database = new RealDatabase();
            this.hasAccess = hasAccess;
        }

        public void query(string sql)
        {
            if (hasAccess)
            {
                database.query(sql);
            }
            else
            {
                Console.WriteLine("Доступ запрещён");
            }
        }
    }
}