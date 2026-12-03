using SapB1SL.Domain.SLs.Connections;
using SapB1SL.Domain.SLs.Queries;
using SapB1SL.Domain.SLs.SQLQueries;
using SapB1SL.Domain.Exceptions;
using SapB1SL.Domain.SLs;

namespace SapB1SL.Infra.SLs.SQLQueries
{
    public class SQLQuerySLRepository : ISQLQuerySLRepository
    {
        private readonly ISLConnection _sLConnection;
        public SQLQuerySLRepository(ISLConnection sLConnection)
        {
            _sLConnection = sLConnection;
        }
        public async Task<SQLQuerySL> GetSQLQueryByName(string sqlCode)
        {
            return await _sLConnection.GetAsync<SQLQuerySL>(SLODataQuery.For(SLResource.SQLQueries, sqlCode));
        }
        public async Task Create(SQLQuerySL sqlQuery)
        {
            sqlQuery.SqlText = SQLQuerySLExtension.SanitializeQuery(sqlQuery.SqlText);
            sqlQuery.SqlCode = sqlQuery.SqlCode.SQLQuerySLPrefix();
            await _sLConnection.PostAsync<SQLQuerySL>(SLODataQuery.For(SLResource.SQLQueries), sqlQuery);
        }
        public async Task<SQLQueryResponseSL<T>> List<T>(string sqlCode, params string[] parameters)
        {
            //sqlCode = sqlCode.SQLQuerySLPrefix();
            var query = SLODataQuery.For(SLResource.SQLQueries, sqlCode).Action("List");
            foreach (var parameter in parameters) query.Raw(parameter);
            return await _sLConnection.GetAsync<SQLQueryResponseSL<T>>(query);
        }
        public async Task<SQLQueryResponseSL<T>> ListOrCreateSQLQuery<T>(SQLQuerySL sqlQuery, params string[] parameters)
        {
            try
            {
                return await List<T>(sqlQuery.SqlCode, parameters);
            }
            catch(SAP_B1_SLException ex)
            {
                if (ex.SLCode == "-2028")
                {
                    await Create(sqlQuery);
                    return await List<T>(sqlQuery.SqlCode, parameters);
                }
                throw;
            }
        }
    }
}
