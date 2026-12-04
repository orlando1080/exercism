using System;

public class Orm
{
    private Database database;

    public Orm(Database database)
    {
        this.database = database;
    }

    public void Write(string data)
    {
        using (this.database)
        {
            
            try
            {
                this.database.BeginTransaction();
                this.database.Write(data);
                this.database.EndTransaction();
            } 
            catch (Exception ex)
            {
                throw ex;
            }
        }
            
    }

    public bool WriteSafely(string data)
    {
        using (this.database)
        {
            try
            {
                this.database.BeginTransaction();
                this.database.Write(data);
                this.database.EndTransaction();
                return true;
            } 
            catch
            {
                return false;
            }
        }
    }
    
}
