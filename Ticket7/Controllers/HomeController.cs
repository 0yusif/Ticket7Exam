using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ticket7.DAL.Contexts;
using Ticket7.Models;
using Ticket7.ViewModels;

namespace Ticket7.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        List<Collection> collections = await _context.Collections.Where(c => !c.IsDeleted).ToListAsync();   
        HomeVM homeVM = new()
        { 
            Collections = collections
        
        };
        return View(homeVM);
    }




}
