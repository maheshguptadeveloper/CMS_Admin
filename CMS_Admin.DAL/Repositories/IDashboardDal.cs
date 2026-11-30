using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public interface IDashboardDal
    {
        DashboardSummaryDto GetSummary();
    }
}
