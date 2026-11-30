using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using CMS_Admin.MultiTenancy.Context;
using CMS_Admin.MultiTenancy.Services;

namespace CMS_Admin.MultiTenancy.Middleware
{
    public class TenantResolutionMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantResolutionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(
            HttpContext context,
            ITenantResolutionService tenantResolution,
            ITenantContextAccessor tenantAccessor)
        {
            string? siteIdentifier = null;

            // 1. Check HTTP Request Header: X-Site-Code or X-Tenant-Id
            if (context.Request.Headers.TryGetValue("X-Site-Code", out var headerVal) && !string.IsNullOrWhiteSpace(headerVal))
            {
                siteIdentifier = headerVal.ToString();
            }
            else if (context.Request.Headers.TryGetValue("X-Tenant-Id", out var tenantVal) && !string.IsNullOrWhiteSpace(tenantVal))
            {
                siteIdentifier = tenantVal.ToString();
            }

            // 2. Check Query String: ?site= or ?siteCode= (supports direct browser URLs like localhost:4201/?site=psm)
            if (string.IsNullOrWhiteSpace(siteIdentifier))
            {
                if (context.Request.Query.TryGetValue("site", out var qSite) && !string.IsNullOrWhiteSpace(qSite))
                {
                    siteIdentifier = qSite.ToString();
                }
                else if (context.Request.Query.TryGetValue("siteCode", out var qSiteCode) && !string.IsNullOrWhiteSpace(qSiteCode))
                {
                    siteIdentifier = qSiteCode.ToString();
                }
            }

            // 3. Check Referer Header (when frontend SPA on localhost:4201/?site=psm calls /api/...)
            if (string.IsNullOrWhiteSpace(siteIdentifier) && context.Request.Headers.TryGetValue("Referer", out var refererVal) && !string.IsNullOrWhiteSpace(refererVal))
            {
                try
                {
                    var refererUri = new System.Uri(refererVal.ToString());
                    var parsedQuery = Microsoft.AspNetCore.WebUtilities.QueryHelpers.ParseQuery(refererUri.Query);
                    if (parsedQuery.TryGetValue("site", out var refSite) && !string.IsNullOrWhiteSpace(refSite))
                    {
                        siteIdentifier = refSite.ToString();
                    }
                    else if (parsedQuery.TryGetValue("siteCode", out var refSiteCode) && !string.IsNullOrWhiteSpace(refSiteCode))
                    {
                        siteIdentifier = refSiteCode.ToString();
                    }
                    else if (!string.IsNullOrWhiteSpace(refererUri.Authority) && 
                             !refererUri.Authority.Contains("4200") && 
                             !refererUri.Authority.Contains("4201") && 
                             !refererUri.Authority.Contains("4300") && 
                             !refererUri.Authority.Contains("5197"))
                    {
                        // Custom portal / domain authority e.g. "localhost:4400" or "psm.domain.com"
                        siteIdentifier = refererUri.Authority;
                    }
                }
                catch { }
            }

            // 4. Check Cookie: tenant_site_code or X-Site-Code
            if (string.IsNullOrWhiteSpace(siteIdentifier))
            {
                if (context.Request.Cookies.TryGetValue("tenant_site_code", out var cookieSite) && !string.IsNullOrWhiteSpace(cookieSite))
                {
                    siteIdentifier = cookieSite;
                }
                else if (context.Request.Cookies.TryGetValue("X-Site-Code", out var cookieSiteCode) && !string.IsNullOrWhiteSpace(cookieSiteCode))
                {
                    siteIdentifier = cookieSiteCode;
                }
            }

            // 5. Check Host Domain
            if (string.IsNullOrWhiteSpace(siteIdentifier))
            {
                var host = context.Request.Host.Host;
                var hostValue = context.Request.Host.Value;
                // If subdomain exists (e.g. hospital.mydomain.com), extract subdomain
                var parts = host.Split('.');
                if (parts.Length > 2 && parts[0] != "www" && parts[0] != "api")
                {
                    siteIdentifier = parts[0];
                }
                else if (!string.IsNullOrWhiteSpace(hostValue) && 
                         !hostValue.Contains("5197") && 
                         !hostValue.Contains("4300") && 
                         !hostValue.Contains("4200") && 
                         !hostValue.Contains("4201"))
                {
                    siteIdentifier = hostValue;
                }
                else
                {
                    siteIdentifier = host;
                }
            }

            // 3. Resolve Tenant Context
            var tenantContext = tenantResolution.ResolveTenant(siteIdentifier);
            tenantAccessor.SetCurrentTenant(tenantContext);

            // 4. Attach Debug / Response Headers
            context.Response.Headers.Append("X-Tenant-Site", tenantContext.SiteCode);
            context.Response.Headers.Append("X-Tenant-DB", tenantContext.DatabaseName);

            await _next(context);
        }
    }
}
