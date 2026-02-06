using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Net;
using System.Web;
using System.Web.Mvc;
using BookAccounting;

namespace BookAccounting.Controllers
{
    public class StoreController : Controller
    {
        private bookaccountingdbEntities db = new bookaccountingdbEntities();

        // GET: Store
        public async Task<ActionResult> Index()
        {
            return View(await db.Stores.ToListAsync());
        }


        // GET: Store/Create
        public ActionResult Create()
        {
            return PartialView("Create");
        }

        // POST: Store/Create
        // Чтобы защититься от атак чрезмерной передачи данных, включите определенные свойства, для которых следует установить привязку. Дополнительные 
        // сведения см. в разделе https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "Id,Name,Address")] Store store)
        {
            if (db.Stores.Any(x => x.Name == store.Name && x.Address == store.Address))
            {
                ModelState.AddModelError("Name", "Магазин с таким названием и адресом уже есть");
                ModelState.AddModelError("Address", "Магазин с таким названием и адресом уже есть");
                return PartialView(store);
            }
            if (ModelState.IsValid)
            {
                db.Stores.Add(store);
                await db.SaveChangesAsync();
                ModelState.Clear();
                return PartialView("Success");
            }

            return PartialView(store);
        }

        // GET: Store/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Store store = await db.Stores.FindAsync(id);
            if (store == null)
            {
                return HttpNotFound();
            }
            return PartialView("Edit", store);
        }

        // POST: Store/Edit/5
        // Чтобы защититься от атак чрезмерной передачи данных, включите определенные свойства, для которых следует установить привязку. Дополнительные 
        // сведения см. в разделе https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "Id,Name,Address")] Store store)
        {
            if (db.Stores.Any(x => x.Name == store.Name && x.Address == store.Address && x.Id != store.Id))
            {
                ModelState.AddModelError("Name", "Магазин с таким названием и адресом уже есть");
                ModelState.AddModelError("Address", "Магазин с таким названием и адресом уже есть");
                return PartialView(store);
            }
            if (ModelState.IsValid)
            {
                db.Entry(store).State = EntityState.Modified;
                await db.SaveChangesAsync();
                ModelState.Clear();
                return PartialView("Success");
            }
            return PartialView(store);
        }

        // GET: Store/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Store store = await db.Stores.FindAsync(id);
            if (store == null)
            {
                return HttpNotFound();
            }
            return PartialView(store);
        }

        // POST: Store/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            Store store = await db.Stores.FindAsync(id);
            db.Stores.Remove(store);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
