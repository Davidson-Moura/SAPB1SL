namespace Api.Domain.SLs.SQLQueries
{
    public class SQLQueryResponseSL<T>
    {
        public string SqlText { get; set; }
        public List<T> value { get; set; }
    }
}
