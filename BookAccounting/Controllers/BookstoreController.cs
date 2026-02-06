using BookAccounting;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace BookAccounting.Controllers
{
    public class BookstoreController : Controller
    {
        private bookaccountingdbEntities db = new bookaccountingdbEntities();

        // GET: Bookstore
        public async Task<ActionResult> Index()
        {
            var bookstores = db.Bookstores.Include(b => b.Book).Include(b => b.Store);
            return View(await bookstores.ToListAsync());
        }

        // GET: Bookstore/Create
        public ActionResult Create()
        {
            ViewBag.BookId = new SelectList(db.Books, "Id", "Title");
            ViewBag.StoreId = new SelectList(db.Stores, "Id", "Name");
            return PartialView("Create");
        }

        // POST: Bookstore/Create
        // Чтобы защититься от атак чрезмерной передачи данных, включите определенные свойства, для которых следует установить привязку. Дополнительные 
        // сведения см. в разделе https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "Id,StoreId,BookId,Quantity")] Bookstore bookstore)
        {
            if (db.Bookstores.Any(x => x.StoreId == bookstore.StoreId && x.BookId == bookstore.BookId))
            {
                ModelState.AddModelError("StoreId", "В магазине уже имеется такая книга");
                ModelState.AddModelError("BookId", "В магазине уже имеется такая книга");
                ViewBag.BookId = new SelectList(db.Books, "Id", "Title", bookstore.BookId);
                ViewBag.StoreId = new SelectList(db.Stores, "Id", "Name", bookstore.StoreId);
                return PartialView(bookstore);
            }
            if (ModelState.IsValid)
            {
                db.Bookstores.Add(bookstore);
                await db.SaveChangesAsync();
                return PartialView("Success");
            }

            ViewBag.BookId = new SelectList(db.Books, "Id", "Title", bookstore.BookId);
            ViewBag.StoreId = new SelectList(db.Stores, "Id", "Name", bookstore.StoreId);
            return PartialView(bookstore);
        }

        // GET: Bookstore/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Bookstore bookstore = await db.Bookstores.FindAsync(id);
            if (bookstore == null)
            {
                return HttpNotFound();
            }
            ViewBag.BookId = new SelectList(db.Books, "Id", "Title", bookstore.BookId);
            ViewBag.StoreId = new SelectList(db.Stores, "Id", "Name", bookstore.StoreId);
            return PartialView("Edit", bookstore);
        }

        // POST: Bookstore/Edit/5
        // Чтобы защититься от атак чрезмерной передачи данных, включите определенные свойства, для которых следует установить привязку. Дополнительные 
        // сведения см. в разделе https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "Id,StoreId,BookId,Quantity")] Bookstore bookstore)
        {
            if (db.Bookstores.Any(x => x.StoreId == bookstore.StoreId && x.BookId == bookstore.BookId && x.Id == bookstore.Id))
            {
                ModelState.AddModelError("StoreId", "В магазине уже имеется такая книга");
                ModelState.AddModelError("BookId", "В магазине уже имеется такая книга");
                ViewBag.BookId = new SelectList(db.Books, "Id", "Title", bookstore.BookId);
                ViewBag.StoreId = new SelectList(db.Stores, "Id", "Name", bookstore.StoreId);
                return PartialView(bookstore);
            }
            if (ModelState.IsValid)
            {
                db.Entry(bookstore).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return PartialView("Success");
            }
            ViewBag.BookId = new SelectList(db.Books, "Id", "Title", bookstore.BookId);
            ViewBag.StoreId = new SelectList(db.Stores, "Id", "Name", bookstore.StoreId);
            return PartialView(bookstore);
        }

        // GET: Bookstore/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Bookstore bookstore = await db.Bookstores.FindAsync(id);
            if (bookstore == null)
            {
                return HttpNotFound();
            }
            return PartialView(bookstore);
        }

        // POST: Bookstore/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            Bookstore bookstore = await db.Bookstores.FindAsync(id);
            db.Bookstores.Remove(bookstore);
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
