using BabyShop.Domain.Settings;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BabyShop.CommonApi.Configuration;

public static class StartupWarnings
{
    /// <summary>
    /// The API also runs without online payment and e-mails, but nobody should find out from a customer
    /// </summary>
    public static void LogMissingSettings(this WebApplication app)
    {
        var payrexx = app.Services.GetRequiredService<IOptions<PayrexxSettings>>().Value;
        var resend = app.Services.GetRequiredService<IOptions<ResendSettings>>().Value;

        if (!payrexx.IsConfigured)
            app.Logger.LogWarning("Online payment is off: set Payrexx__Instance and Payrexx__ApiKey");

        if (!resend.IsConfigured)
            app.Logger.LogWarning("The e-mails of paid orders stay queued: set Resend__ApiKey to send them");
    }
}
