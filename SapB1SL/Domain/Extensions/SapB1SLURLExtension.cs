using System.Text.RegularExpressions;
using SapB1SL.Domain.Exceptions;

namespace SapB1SL.Domain.Extensions
{
    public static class SapB1SLURLExtension
    {
        private static readonly Regex ServiceLayerPathRegex = new( @"^b1s/v\d+$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        public static Uri NormalizeServiceLayerUri(string uriStr)
        {
            if (!uriStr.Contains("http")) uriStr = $"https://{uriStr}";
            var uri = new Uri(uriStr);
            if (!uri.IsAbsoluteUri)
                throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.TheURIMustBeAbsolute);

            if (!uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) && !uri.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase))
                throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.TheServiceLayerURIMustUseHTTPS);

            var builder = new UriBuilder(uri);

            var path = builder.Path.Trim('/');

            if (string.IsNullOrEmpty(path))
            {
                builder.Path = "b1s/v1/";
                return builder.Uri;
            }

            if (!ServiceLayerPathRegex.IsMatch(path))
            {
                throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.ThePathMustFollowTheFormatB1sVXForExampleB1sV1B1sV2);
            }

            builder.Path = $"{path}/";

            return builder.Uri;
        }
    }
}
