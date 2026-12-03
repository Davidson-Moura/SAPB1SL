namespace SapB1SL.Domain.SLs.SQLQueries
{
    public interface ISQLQuerySLRepository
    {
        Task<SQLQueryResponseSL<T>> ListOrCreateSQLQuery<T>(SQLQuerySL sqlQuery, params string[] parameters);
    }
}
