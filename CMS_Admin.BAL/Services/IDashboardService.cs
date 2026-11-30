using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public interface IDashboardService
    {
        DashboardSummaryDto GetSummary();
    }
}
