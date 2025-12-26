using Microsoft.AspNetCore.Mvc;

namespace StoreMate.ViewComponents
{
    public class _DashboardSidebarComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
