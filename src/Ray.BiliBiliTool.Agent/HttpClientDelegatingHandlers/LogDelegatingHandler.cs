using Microsoft.Extensions.Logging;
using Ray.BiliBiliTool.Agent.Extensions;

namespace Ray.BiliBiliTool.Agent.HttpClientDelegatingHandlers;

public class LogDelegatingHandler(ILogger<LogDelegatingHandler> logger) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        if (!logger.IsEnabled(LogLevel.Debug))
        {
            return await base.SendAsync(request, cancellationToken);
        }

        logger.LogDebug(
            "发起请求：[{method}] {uri}",
            request.Method,
            ServiceCollectionExtension.Mask(request.RequestUri?.ToString() ?? "")
        );

        if (request.Content != null)
        {
            var requestContent = await request.Content.ReadAsStringAsync(cancellationToken);
            logger.LogDebug(
                "请求Content： {content}",
                ServiceCollectionExtension.Mask(requestContent)
            );
        }

        HttpResponseMessage response = await base.SendAsync(request, cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        logger.LogDebug("返回Content：{content}", ServiceCollectionExtension.Mask(content));

        return response;
    }
}
