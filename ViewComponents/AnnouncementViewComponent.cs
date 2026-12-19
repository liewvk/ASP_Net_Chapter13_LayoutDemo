using Microsoft.AspNetCore.Mvc;

namespace LayoutDemo.ViewComponents;

public class AnnouncementViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        string message = "New courses are now available!";
        return View("Default", message);
    }
}
