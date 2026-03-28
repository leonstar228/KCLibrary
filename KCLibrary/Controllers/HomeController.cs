using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace KCDemo.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
    
    [Authorize]
    public IActionResult Catalog() => View();
    
    [Authorize]
    public IActionResult Profile() => View();
    
    [Authorize(Roles = "superadmin")]
    public IActionResult SuperAdmin() => View();
    
    [Authorize(Roles = "client")]
    public IActionResult Client() => View();
    
    public IActionResult AccessDenied() => View();
    
    public IActionResult Logout() => SignOut("Cookies", "OpenIdConnect");
}