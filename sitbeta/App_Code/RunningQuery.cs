using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for RunningQuery
/// </summary>
public class RunningQuery
{
    protected static object _lock = new object();
    protected static List<RunningQuery> _RunningQuery = new List<RunningQuery>();
    public string IdUser { get; set; }
    public string UID { get; set; }
    public DateTime Date { get; set; }
    public RunningQuery() {
        Date = DateTime.Now;
    }

    public static bool Add(string idUser, string uid) {

        lock (_lock) {
            if (_RunningQuery.Exists(x => x.IdUser == idUser))
                return false;
            RunningQuery info = new RunningQuery();
            info.UID = uid;
            info.IdUser = idUser;
            _RunningQuery.Add(info);
            return true;
        }
    }

    public static void Remove(string uid) {

        lock (_lock) {
            _RunningQuery.RemoveAll(x=>x.UID==uid);
        }
    }
}