using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace appMvcEf.Controllers
{
    public class Product2Controller : Controller
    {
        // GET: Product2Controller
        public ActionResult Index()
        {
            return View();
        }

        // GET: Product2Controller/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Product2Controller/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Product2Controller/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: Product2Controller/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Product2Controller/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: Product2Controller/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Product2Controller/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
