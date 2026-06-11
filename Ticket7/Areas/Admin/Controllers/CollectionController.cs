using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Ticket7.Areas.Admin.ViewModels;
using Ticket7.DAL.Contexts;
using Ticket7.Models;
using Ticket7.Utilities.Extentions;

namespace Ticket7.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CollectionController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public CollectionController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;

        }
        public async Task<IActionResult> Index()
        {
            List<GetCollectionVM> collectionVMs = await _context.Collections.Where(c => !c.IsDeleted).Select(c => new GetCollectionVM
            {
                Id = c.Id,
                Name = c.Name,
                Category = c.Category,

                Itemcollection = c.Itemcollection,
                Image = c.Image,




            }).ToListAsync();
            return View(collectionVMs);
        }


        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateCollectionVM createCollectionVM)
        {
            if (!ModelState.IsValid) return View(createCollectionVM);
            if (!createCollectionVM.Photo.CheckFileType("image/"))
            {
                ModelState.AddModelError(nameof(createCollectionVM.Photo), "file tip duzgun deyil!");
                return View(createCollectionVM);
            }
            if (!createCollectionVM.Photo.CheckFileSize(Utilities.Enums.FileSize.MB, 2))
            {
                ModelState.AddModelError(nameof(createCollectionVM.Photo), "2 MB dan boyukdur !");
                return View(createCollectionVM);
            }

            Collection collection = new()
            {
                Name = createCollectionVM.Name,
                Category = createCollectionVM.Category,
                Itemcollection = createCollectionVM.Itemcollection,
            
                Image = await createCollectionVM.Photo.CreateFileAsync(_env.WebRootPath, "assets", "images")
            };

            await _context.Collections.AddAsync(collection);
             await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int? id)
        {
            if (id is null)
            {
                return BadRequest();
            }

            Collection? collections = await _context.Collections.FirstOrDefaultAsync(c => c.Id == id);

            if (collections == null) { return BadRequest(); }
            UpdateCollectionVM updateCollectionVM = new()
            {
                Name = collections.Name,
                Category = collections.Category,
                Itemcollection = collections.Itemcollection,
                Image = collections.Image,

            };
            return View(updateCollectionVM);    
        }
        [HttpPost]

        public async Task<IActionResult> Update(int? id,UpdateCollectionVM updateCollectionVM)
        {
            if (id is null)
            {
                return BadRequest();
            }

            Collection? collections = await _context.Collections.FirstOrDefaultAsync(c => c.Id == id);

            if (collections == null) { return BadRequest(); }

            if(!ModelState.IsValid) return View(updateCollectionVM);
            if(updateCollectionVM.Photo is not null)
            {
                if (!updateCollectionVM.Photo.CheckFileType("image/"))
                {
                    ModelState.AddModelError(nameof(updateCollectionVM.Photo), "file tip duzgun deyil!");
                    return View(updateCollectionVM);
                }
                if (!updateCollectionVM.Photo.CheckFileSize(Utilities.Enums.FileSize.MB, 2))
                {
                    ModelState.AddModelError(nameof(updateCollectionVM.Photo), "2 MB dan boyukdur !");
                    return View(updateCollectionVM);
                }

                collections.Image =await updateCollectionVM.Photo.CreateFileAsync(_env.WebRootPath, "assets", "images");
               

            }
            collections.Name = updateCollectionVM.Name;
            collections.Itemcollection = updateCollectionVM.Itemcollection;
            collections.Category = updateCollectionVM.Category;

            await _context.SaveChangesAsync();  
            

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Detail(int? id)
        {
            if (id is null)
            {
                return BadRequest();
            }

            Collection? collection = await _context.Collections.FirstOrDefaultAsync(c => c.Id == id);

            if (collection == null) { return BadRequest(); }
            var collectionVM = new DetailCollectionVM { 
                Category = collection.Category,
            Image = collection.Image,
            Itemcollection = collection.Itemcollection,
            Name = collection.Name,
            };   

            return View(collectionVM);



        }


        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null)
            {
                return BadRequest();
            }

            Collection? collections = await _context.Collections.FirstOrDefaultAsync(c => c.Id == id);

            if (collections == null) { return BadRequest(); }


            collections.Image.DeleteFile(_env.WebRootPath,"assets","images");
            _context.Collections.Remove(collections);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }



    }
}
