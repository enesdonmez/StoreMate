using Microsoft.AspNetCore.Mvc;

namespace StoreMate.ViewComponents
{
    public class _DashboardHeadComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
