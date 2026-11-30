using Microsoft.AspNetCore.Http;
using CMS_Admin.MultiTenancy.Models;

namespace CMS_Admin.MultiTenancy.Context
{
    public interface ITenantContextAccessor
    {
        TenantContext CurrentTenant { get; }
        void SetCurrentTenant(TenantContext tenant);
    }

    public class TenantContextAccessor : ITenantContextAccessor
    {
        private const string TenantContextKey = "CMS_MultiTenancy_TenantContext";
        private readonly IHttpContextAccessor _httpContextAccessor;
        private TenantContext? _fallbackTenant;

        public TenantContextAccessor(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public TenantContext CurrentTenant
        {
            get
            {
                var httpContext = _httpContextAccessor.HttpContext;
                if (httpContext != null && httpContext.Items.TryGetValue(TenantContextKey, out var item) && item is TenantContext ctx)
                {
                    return ctx;
                }

                return _fallbackTenant ?? new TenantContext();
            }
        }

        public void SetCurrentTenant(TenantContext tenant)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null)
            {
                httpContext.Items[TenantContextKey] = tenant;
            }
            else
            {
                _fallbackTenant = tenant;
            }
        }
    }
}
