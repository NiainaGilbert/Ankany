using System.Net.Http.Headers;
using Microsoft.JSInterop;

namespace Ankany.Client.Handlers;

public class JwtAuthorizationMessageHandler : DelegatingHandler
{
    private readonly IJSRuntime _jsRuntime;
    private const string AuthTokenKey = "authToken";

    public JwtAuthorizationMessageHandler(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // In WebAssembly, JS interop during an HTTP request setup can be tricky if not done carefully.
        // It's safer to use IJSInProcessRuntime if available, or just standard await.
        if (_jsRuntime is IJSInProcessRuntime jsInProcessRuntime)
        {
            var savedToken = jsInProcessRuntime.Invoke<string>("localStorage.getItem", AuthTokenKey);
            if (!string.IsNullOrWhiteSpace(savedToken))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", savedToken);
            }
        }
        else
        {
            var savedToken = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", AuthTokenKey);
            if (!string.IsNullOrWhiteSpace(savedToken))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", savedToken);
            }
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
