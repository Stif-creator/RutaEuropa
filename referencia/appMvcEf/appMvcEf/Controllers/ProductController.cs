using appMvcEf.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using appMvcEf.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using appMvcEf.Models.ViewModels;
using Microsoft.IdentityModel.Abstractions;
using Microsoft.AspNetCore.Authorization;

namespace appMvcEf.Controllers
{
    public class ProductController : Controller
    {
        private readonly StoreDbContext _dbContext;
        public ProductController(StoreDbContext dbContext)
        {
            _dbContext = dbContext;

        }
        [Authorize(Roles = "Admin,Supervisor")]
        public async Task<IActionResult> Index()
        {
            var data = _dbContext.Products.Include(p => p.category);
            return View(await data.ToListAsync());
        }
        
        public async Task<IActionResult> Create()
        {
            /*
            ViewBag.Categories = new SelectList(_dbContext.Categories,"CategoryId","Name");
            return View();
            */
            var model = new ProductWarranty
            {
                Categories = new SelectList(_dbContext.Categories, "CategoryId", "Name")
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductWarranty model)
        {
            if(model.Product.Price < 0)
            {
                ModelState.AddModelError(string.Empty, "The price must be greater than zero");
            }
            if (model.Product.ExpDate < DateTime.Now)
            {
                ModelState.AddModelError(string.Empty, "The expiration date must be later than today");
            }
            if(ModelState.IsValid)
            {
                _dbContext.Products.AddAsync(model.Product);
                await _dbContext.SaveChangesAsync();

                model.Warranty.ProductId = model.Product.Id;
                _dbContext.Warranties.Add(model.Warranty);
                await _dbContext.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var prod = await _dbContext.Products.FindAsync(id);
            return View(prod);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var prod = await _dbContext.Products.FindAsync(id);
            return View(prod);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Product product)
        {
            if (product.Price < 0)
            {
                ModelState.AddModelError(string.Empty, "The price must be greater than zero");
            }
            if (product.ExpDate < DateTime.Now)
            {
                ModelState.AddModelError(string.Empty, "The expiration date must be later than today");
            }
            if(ModelState.IsValid)
            {
                _dbContext.Products.Update(product);
                await _dbContext.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(product);
        }

        public async Task<IActionResult> Report()
        {
            IQueryable<ProductDateGroup> data =
                from product in _dbContext.Products
                group product by product.ExpDate into dateGroup
                select new ProductDateGroup()
                {
                    ProductDate = dateGroup.Key,
                    ProductCount = dateGroup.Count()
                };
            return View(await data.AsNoTracking().ToListAsync());
        }
    }
}
