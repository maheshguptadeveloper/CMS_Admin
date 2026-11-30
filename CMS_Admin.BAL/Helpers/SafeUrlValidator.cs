using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace CMS_Admin.BAL.Helpers
{
    public static class SafeUrlValidator
    {
        public static async Task<(bool IsSafe, string? Reason, Uri? ValidatedUri)> ValidateUrlForFetchAsync(string rawUrl)
        {
            if (string.IsNullOrWhiteSpace(rawUrl))
            {
                return (false, "URL is empty or null.", null);
            }

            if (!Uri.TryCreate(rawUrl.Trim(), UriKind.Absolute, out var uri))
            {
                return (false, "URL is not a valid absolute URI.", null);
            }

            if (!uri.Scheme.Equals("http", StringComparison.OrdinalIgnoreCase) && 
                !uri.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase))
            {
                return (false, "Only HTTP and HTTPS protocols are allowed.", null);
            }

            var host = uri.DnsSafeHost;

            if (string.IsNullOrWhiteSpace(host) ||
                host.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
                host.EndsWith(".local", StringComparison.OrdinalIgnoreCase) ||
                host.EndsWith(".internal", StringComparison.OrdinalIgnoreCase) ||
                host.EndsWith(".lan", StringComparison.OrdinalIgnoreCase))
            {
                return (false, $"Host '{host}' is an internal or local domain.", null);
            }

            // Resolve DNS and verify all addresses
            try
            {
                var ips = await Dns.GetHostAddressesAsync(host);
                if (ips == null || ips.Length == 0)
                {
                    return (false, $"Host '{host}' could not be resolved by DNS.", null);
                }

                foreach (var ip in ips)
                {
                    if (IsPrivateOrRestrictedIp(ip))
                    {
                        return (false, $"Host '{host}' resolved to restricted or private IP address ({ip}).", null);
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"DNS resolution error for host '{host}': {ex.Message}", null);
            }

            return (true, null, uri);
        }

        public static bool IsPrivateOrRestrictedIp(IPAddress ip)
        {
            if (IPAddress.IsLoopback(ip)) return true;

            // Handle IPv6 mapped to IPv4
            if (ip.IsIPv4MappedToIPv6)
            {
                ip = ip.MapToIPv4();
            }

            if (ip.AddressFamily == AddressFamily.InterNetwork)
            {
                byte[] bytes = ip.GetAddressBytes();

                // 10.0.0.0/8
                if (bytes[0] == 10) return true;

                // 172.16.0.0/12
                if (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) return true;

                // 192.168.0.0/16
                if (bytes[0] == 192 && bytes[1] == 168) return true;

                // 127.0.0.0/8 (Loopback)
                if (bytes[0] == 127) return true;

                // 169.254.0.0/16 (Link-local & AWS/GCP/Azure Cloud Metadata 169.254.169.254)
                if (bytes[0] == 169 && bytes[1] == 254) return true;

                // 0.0.0.0/8
                if (bytes[0] == 0) return true;

                // 224.0.0.0/4 (Multicast)
                if (bytes[0] >= 224 && bytes[0] <= 239) return true;

                // 240.0.0.0/4 (Reserved)
                if (bytes[0] >= 240) return true;
            }
            else if (ip.AddressFamily == AddressFamily.InterNetworkV6)
            {
                if (ip.IsIPv6LinkLocal || ip.IsIPv6SiteLocal || ip.IsIPv6Multicast) return true;

                // Unique local addresses (fc00::/7)
                byte[] bytes = ip.GetAddressBytes();
                if ((bytes[0] & 0xFE) == 0xFC) return true;
            }

            return false;
        }

        public static string CanonicalizeUrl(string rawUrl)
        {
            if (string.IsNullOrWhiteSpace(rawUrl)) return string.Empty;

            try
            {
                if (!Uri.TryCreate(rawUrl.Trim(), UriKind.Absolute, out var uri))
                {
                    return rawUrl.Trim().ToLowerInvariant();
                }

                var builder = new UriBuilder(uri)
                {
                    Fragment = string.Empty // strip #fragments
                };

                // Strip standard tracking query params (utm_*, ref, fbclid, etc.)
                if (!string.IsNullOrWhiteSpace(builder.Query))
                {
                    var query = builder.Query.TrimStart('?');
                    var pairs = query.Split('&', StringSplitOptions.RemoveEmptyEntries);
                    var cleanPairs = pairs
                        .Where(p =>
                        {
                            var key = p.Split('=')[0].ToLowerInvariant();
                            return !key.StartsWith("utm_") &&
                                   key != "ref" &&
                                   key != "fbclid" &&
                                   key != "gclid" &&
                                   key != "mc_eid" &&
                                   key != "mc_cid";
                        })
                        .OrderBy(p => p, StringComparer.OrdinalIgnoreCase);

                    builder.Query = string.Join("&", cleanPairs);
                }

                var canonical = builder.Uri.ToString().TrimEnd('/');
                return canonical.Length > 900 ? canonical.Substring(0, 900) : canonical;
            }
            catch
            {
                var trimmed = rawUrl.Trim();
                return trimmed.Length > 900 ? trimmed.Substring(0, 900) : trimmed;
            }
        }
    }
}
