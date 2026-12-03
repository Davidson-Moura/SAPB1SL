using System.ComponentModel;

namespace SapB1SL.Domain.Exceptions
{
    public class SAP_B1_SLException : Exception
    {
        private static string FormatMessage(SAP_B1_SLErrorEnum e, params object[] values)
        {
            var msg = Enum.GetName(e);
            if (string.IsNullOrEmpty(msg)) return string.Empty;
            if (values.Length > 0) return string.Format(msg, values);
            return msg;
        }
        public SAP_B1_SLException(SAP_B1_SLErrorEnum e, params object[] values)
            :
            base(FormatMessage(e, values))
        {
            Code = e;
        }
        public SAP_B1_SLErrorEnum Code { get; set; }

        public string SLMessage { get; set; }
        public string SLCode { get; set; }

        public override string ToString() => $"[{Code} {Message}] {SLCode} {SLMessage}";
    }
    public enum SAP_B1_SLErrorEnum
    {
        [Description("Erro no logout ServiceLayer: {0}.")]
        SLLogoutError = -4,
        [Description("Erro no retorno do Login ServiceLayer: {0}.")]
        InvalidSLLoginReponse = -3,
        [Description("Erro no Login ServiceLayer: {0}.")]
        SLLoginError = -2,
        [Description("Erro ServiceLayer: {0}.")]
        SLError = -1,
        [Description("Nenhum")]
        None = 0,
        [Description("Não foi encontrado configuração valida para a service layer.")]
        InvalidSLParameters = 1,
        [Description("Uma ou mais operações do batch falharam: {0}.")]
        BatchRequestOperationOneOrMoreErrors = 2,
        [Description("O filtro precisa ter ao menos uma condição.")]
        TheFilterMustHaveAtLeastOneCondition = 3,
        [Description("$orderby precisa ter ao menos uma cláusula.")]
        OrderbyMustHaveAtLeastOneClause = 4,
        [Description("A resposta do batch não informou o boundary multipart no Content-Type.")]
        TheBatchResponseDidNotSpecifyTheMultipartBoundaryInTheContentType = 5,
        [Description("Um changeset da resposta do batch não informou o boundary.")]
        ABatchResponseChangesetDidNotSpecifyTheBoundary = 6,
        [Description("Resposta do batch em formato inesperado (status HTTP não encontrado).")]
        BatchResponseInUnexpectedFormatHTTPStatusNotFound = 7,
        [Description("Aggregate precisa de ao menos uma cláusula.")]
        AggregateRequiresAtLeastOneClause = 8,
        [Description("$apply precisa ter ao menos uma transformação.")]
        ApplyMustHaveAtLeastOneTransformation = 9,
        [Description("O batch precisa ter ao menos uma operação.")]
        TheBatchMustHaveAtLeastOneOperation = 10,
        [Description("Um changeset do batch foi adicionado sem nenhuma operação.")]
        ABatchChangesetWasAddedWithoutAnyOperations = 11,
        [Description("Tipo de parte de batch não suportado: {0}.")]
        UnsupportedBatchPartType = 12,
        [Description("Uma operação do batch foi adicionada sem path.")]
        ABatchOperationWasAddedWithoutAPath = 13,
        [Description("A URI deve ser absoluta.")]
        TheURIMustBeAbsolute = 14,
        [Description("A URI do Service Layer deve utilizar HTTPS.")]
        TheServiceLayerURIMustUseHTTPS = 15,
        [Description("O path deve seguir o formato '/b1s/vX', por exemplo '/b1s/v1' ou '/b1s/v2'.")]
        ThePathMustFollowTheFormatB1sVXForExampleB1sV1B1sV2 = 15,
        

    }
}
