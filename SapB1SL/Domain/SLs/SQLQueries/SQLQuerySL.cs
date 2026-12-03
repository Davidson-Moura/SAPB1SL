using System.Security.AccessControl;
using System.Text.RegularExpressions;

namespace SapB1SL.Domain.SLs.SQLQueries
{
    public class SQLQuerySL
    {
        public string SqlCode { get; set; }
        public string SqlName { get; set; }
        public string SqlText { get; set; }
    }

    public static class SQLQuerySLExtension
    {
        public static string SQLQuerySLPrefix(this string str)
        {
            if (str.StartsWith("SDI_")) return str;
            return $"SDI_{str}";
        }
        public static string SanitializeQuery(string rawSql)
        {
            if (string.IsNullOrWhiteSpace(rawSql)) return string.Empty;

            string sqlSemComentarios = Regex.Replace(rawSql, @"--.*$", string.Empty, RegexOptions.Multiline);

            string sqlComAspas = Regex.Replace(sqlSemComentarios, @"\[([^\]]+)\]", "\"$1\"");

            string sqlLimpo = Regex.Replace(sqlComAspas, @"\s+", " ").Trim();

            if (sqlLimpo.EndsWith(";")) sqlLimpo = sqlLimpo.Substring(0, sqlLimpo.Length - 1).Trim();

            return sqlLimpo;
        }
    }
}
