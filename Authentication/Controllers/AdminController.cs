using Authentication.Data;
using Authentication.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ContactService _contactService;
    private readonly ApplicationDbContext _context;

    public AdminController(ContactService contactService, ApplicationDbContext context)
    {
        _contactService = contactService;
        _context = context;
    }

    [Route("admin")]
    public IActionResult Index()
    {
        var contacts = _context.Contacts.ToList();
        return View(contacts);
    }

    [HttpPost]
    [Route("admin")]
    public IActionResult Delete(int id)
    {
        _contactService.RemoveContact(id);
        return RedirectToAction("Index");
    }
}