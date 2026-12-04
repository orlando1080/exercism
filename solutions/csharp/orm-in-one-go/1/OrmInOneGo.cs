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
        try
        {
            this.database.BeginTransaction();
            this.database.Write(data);
            this.database.EndTransaction();
        } 
        catch (Exception ex)
        {
            this.database.Dispose();
            throw ex;
        }
            
    }

    public bool WriteSafely(string data)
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
            this.database.Dispose();
            return false;
        }
    }
    
}
