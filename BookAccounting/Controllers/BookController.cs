using BookAccounting;
using BookAccounting.DTO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace BookAccounting.Controllers
{
    public class BookController : Controller
    {
        private bookaccountingdbEntities db = new bookaccountingdbEntities();

        // GET: Book
        public async Task<ActionResult> Index()
        {
            return View(await db.Books.ToListAsync());
        }


        // GET: Book/Create
        public ActionResult Create()
        {
            return PartialView("Create");
        }

        // POST: Book/Create
        // Чтобы защититься от атак чрезмерной передачи данных, включите определенные свойства, для которых следует установить привязку. Дополнительные 
        // сведения см. в разделе https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "Id,Title,Author,Genre,ISBN")] Book book)
        {
            
            
            if (db.Books.Any(x => x.ISBN.Equals(book.ISBN)))
            {
                ModelState.AddModelError("ISBN", "Книга с таким ISBN уже есть");
                return PartialView(book);
            }
            if (ModelState.IsValid)
            {
                db.Books.Add(book);
                await db.SaveChangesAsync();
                ModelState.Clear();
                return PartialView("Success");
            }

            return PartialView(book);
        }

        // GET: Book/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Book book = await db.Books.FindAsync(id);
            if (book == null)
            {
                return HttpNotFound();
            }
            return PartialView("Edit", book);
        }

        // POST: Book/Edit/5
        // Чтобы защититься от атак чрезмерной передачи данных, включите определенные свойства, для которых следует установить привязку. Дополнительные 
        // сведения см. в разделе https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "Id,Title,Author,Genre,ISBN")] Book book)
        {
           

            if (db.Books.Any(x => x.ISBN.Equals(book.ISBN) && x.Id != book.Id))
            {
                ModelState.AddModelError("ISBN", "Книга с таким ISBN уже есть");
                return PartialView(book);
            }
            if (ModelState.IsValid)
            {
                db.Entry(book).State = EntityState.Modified;
                await db.SaveChangesAsync();
                ModelState.Clear();
                return PartialView("Success");
            }

            return PartialView(book);
        }

        // GET: Book/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Book book = await db.Books.FindAsync(id);
            if (book == null)
            {
                return HttpNotFound();
            }
            return PartialView(book);
        }

        // POST: Book/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            Book book = await db.Books.FindAsync(id);
            db.Books.Remove(book);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public async Task<ActionResult> Search(string searchTerm = "")
        {
            var query = db.Books.Include(b => b.Bookstores)
                .Select(p => new BookDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Author = p.Author,
                    Genre = p.Genre,
                    ISBN = p.ISBN,
                    Quantity = p.Bookstores.Sum(b => b.Quantity),
                });
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(p =>
                    p.Title.Contains(searchTerm) ||
                    p.Author.Contains(searchTerm) ||
                    p.Genre.Contains(searchTerm) ||
                    p.ISBN.ToString().Contains(searchTerm)
                );
            }
            var books = await query.ToListAsync();
            return View(books);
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
