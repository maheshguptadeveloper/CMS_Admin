using CMS_Admin.DAL.Repositories;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardDal _dashboardDal;

        public DashboardService(IDashboardDal dashboardDal)
        {
            _dashboardDal = dashboardDal;
        }

        public DashboardSummaryDto GetSummary()
        {
            return _dashboardDal.GetSummary();
        }
    }
}
