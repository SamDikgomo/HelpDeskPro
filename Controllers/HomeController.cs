using System.Diagnostics;
using HelpDeskPro.Data;
using HelpDeskPro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskPro.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalTickets = await _context.Tickets.CountAsync();

        ViewBag.OpenTickets = await _context.Tickets
            .CountAsync(t => t.Status == "Open");

        ViewBag.InProgressTickets = await _context.Tickets
            .CountAsync(t => t.Status == "In Progress");

        ViewBag.ResolvedTickets = await _context.Tickets
            .CountAsync(t => t.Status == "Resolved");

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}