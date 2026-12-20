
#nullable enable

namespace OpenRouter
{
    public sealed partial class OpenRouterClient
    {

        /// <inheritdoc/>
        public void AuthorizeUsingAuthorization(
 )
        {

            for (var i = Authorizations.Count - 1; i >= 0; i--)
            {
                var __authorization = Authorizations[i];
                if (__authorization.Type == "")
                {
                    Authorizations.RemoveAt(i);
                }
            }

            Authorizations.Add(new global::OpenRouter.EndPointAuthorization
            {
                Type = "",
                SchemeId = "BearerAuth",
                Location = "",
                Name = "",
                Value = "",
            });
        }
    }
}