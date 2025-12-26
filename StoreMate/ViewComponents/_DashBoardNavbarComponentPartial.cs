using Microsoft.AspNetCore.Mvc;

namespace StoreMate.ViewComponents
{
    public class _DashBoardNavbarComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
