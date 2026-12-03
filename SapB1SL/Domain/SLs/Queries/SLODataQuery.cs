using System.Globalization;

namespace SapB1SL.Domain.SLs.Queries
{
    /// <summary>
    /// Motor para montar a URI (resource path + query string) de uma requisição OData da Service
    /// Layer: $filter, $apply, $orderby, $select, $expand, $top, $skip, $inlinecount, $count, e
    /// qualquer outro parâmetro via CustomParam/Raw. O texto gerado não é URL-encoded — reproduz o
    /// mesmo estilo já usado pelo restante do código desta área (SLConnection/*SLRepository), que
    /// envia $filter/$apply como texto legível diretamente na query string.
    /// </summary>
    public class SLODataQuery
    {
        private readonly string _path;
        private string? _action;
        private readonly List<string> _params = new();

        public SLODataQuery(string path)
        {
            _path = path;
        }

        /// <summary>Monta o path de um recurso, com chave opcional — números/Guids sem aspas, texto entre aspas simples (ex.: "Orders(123)", "Items('A0001')").</summary>
        public static SLODataQuery For(string resource, object? key = null) =>
            key is null ? new SLODataQuery(resource) : new SLODataQuery($"{resource}({SLODataValue.Format(key)})");

        /// <summary>Anexa uma bound function/action ao resource(key) atual (ex.: SLODataQuery.For("SQLQueries", code).Action("List") → "SQLQueries('code')/List").</summary>
        public SLODataQuery Action(string name)
        {
            _action = name;
            return this;
        }

        public SLODataQuery Filter(SLFilterExpression expression) => AddParam("$filter", expression.Render());

        public SLODataQuery Filter(Action<SLFilterBuilder> configure)
        {
            var builder = new SLFilterBuilder();
            configure(builder);
            return Filter(builder.Build());
        }

        public SLODataQuery Apply(SLApplyBuilder builder) => AddParam("$apply", builder.Build());

        public SLODataQuery Apply(Action<SLApplyBuilder> configure)
        {
            var builder = new SLApplyBuilder();
            configure(builder);
            return Apply(builder);
        }

        public SLODataQuery OrderBy(Action<SLOrderByBuilder> configure)
        {
            var builder = new SLOrderByBuilder();
            configure(builder);
            return AddParam("$orderby", builder.Build());
        }
        public SLODataQuery InlineCount()
        {
            return AddParam("$inlinecount", "allpages");
        }

        public SLODataQuery Select(params string[] properties) => AddParam("$select", string.Join(",", properties));

        public SLODataQuery Expand(params string[] properties) => AddParam("$expand", string.Join(",", properties));

        public SLODataQuery Top(int count) => AddParam("$top", count.ToString(CultureInfo.InvariantCulture));

        public SLODataQuery Skip(int count) => AddParam("$skip", count.ToString(CultureInfo.InvariantCulture));

        /// <summary>$inlinecount=allpages (ou "none") — paginação no estilo OData v2, devolve a contagem total junto com a página.</summary>
        public SLODataQuery InlineCount(bool allPages = true) => AddParam("$inlinecount", allPages ? "allpages" : "none");

        /// <summary>$count=true — contagem no estilo OData v4 (Service Layer mais recente).</summary>
        public SLODataQuery Count(bool value = true) => AddParam("$count", value ? "true" : "false");

        /// <summary>Adiciona qualquer parâmetro não coberto pelos métodos acima (ex.: "$format", parâmetros customizados da Service Layer).</summary>
        public SLODataQuery CustomParam(string key, string value) => AddParam(key, value);

        /// <summary>Adiciona um fragmento de query string já pronto (ex.: "ParamName='abc'"), sem qualquer formatação — para os casos em que o próprio chamador já monta o "chave=valor" (ex.: parâmetros de uma SQLQuery paramétrica).</summary>
        public SLODataQuery Raw(string rawFragment)
        {
            _params.Add(rawFragment);
            return this;
        }

        private SLODataQuery AddParam(string key, string value)
        {
            _params.Add($"{key}={value}");
            return this;
        }

        public string Build()
        {
            var basePath = _action is null ? _path : $"{_path}/{_action}";
            if (_params.Count == 0) return basePath;
            return $"{basePath}?{string.Join("&", _params)}";
        }

        public override string ToString() => Build();
    }
}
