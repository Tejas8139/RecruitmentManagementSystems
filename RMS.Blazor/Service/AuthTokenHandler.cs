using System.Net.Http.Headers;

namespace RMS.Blazor.Services;

public class AuthTokenHandler : DelegatingHandler
{
    private readonly AuthSession _authSession;

    public AuthTokenHandler(AuthSession authSession)
    {
        _authSession = authSession;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken cancellationToken)
    {
        if (_authSession.IsAuthenticated)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _authSession.AccessToken);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}