using System.Linq;
using System.Web.Mvc;
using Shahrvand.Models;
using System.Data.Entity;

[Authorize(Roles = "Admin")]
public class CommentController : Controller
{
    ShahrvandDBEntities db = new ShahrvandDBEntities();

    [Authorize(Roles = "Admin")]

    public ActionResult Accept(int id)
    {
        Comment commentToChange = db.Comments.Find(id);
        commentToChange.IsAccepted = true;

        db.Entry(commentToChange).State = EntityState.Modified;

        db.SaveChanges();

        return RedirectToAction("Details", "Products", new { id = commentToChange.ProdoctID });
    }

    [Authorize(Roles = "Admin")]

    public ActionResult Reject(int id)
    {
        Comment commentToChange = db.Comments.Find(id);
        commentToChange.IsAccepted = false;

        db.Entry(commentToChange).State = EntityState.Modified;

        db.SaveChanges();

        return RedirectToAction("Details", "Products", new { id = commentToChange.ProdoctID });

    }

    [Authorize(Roles = "Admin")]

    public ActionResult Accept1(int id)
    {
        Comment commentToChange = db.Comments.Find(id);
        commentToChange.IsAccepted = true;

        db.Entry(commentToChange).State = EntityState.Modified;

        db.SaveChanges();

        return RedirectToAction("CommentManagement");
    }

    [Authorize(Roles = "Admin")]

    public ActionResult Reject1(int id)
    {
        Comment commentToChange = db.Comments.Find(id);
        commentToChange.IsAccepted = false;

        db.Entry(commentToChange).State = EntityState.Modified;

        db.SaveChanges();

        return RedirectToAction("CommentManagement");

    }


    [Authorize(Roles = "Admin")]
    public ActionResult CommentManagement()
    {
        var commentList = db.Comments.OrderByDescending(p => p.ID);
        return View(commentList);
    }



    [Authorize(Roles = "Admin")]
    public ActionResult Delete(int id)
    {
        Comment cmt = db.Comments.Find(id);
        if (cmt == null)
        {
            return HttpNotFound();
        }
        return View(cmt);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public ActionResult Delete(int id, FormCollection collection)
    {
        Comment cmt = db.Comments.Find(id);
        db.Comments.Remove(cmt);
        db.SaveChanges();
        return RedirectToAction("CommentManagement");
    }


    [HttpGet]
    public ActionResult CommentEdit(int id)
    {
        var comment = db.Comments.Find(id);
        if (comment == null)
            return HttpNotFound();

        return View(comment);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult CommentEdit(Comment editedComment)
    {
        if (!ModelState.IsValid)
            return View(editedComment);

        var comment = db.Comments.Find(editedComment.ID);
        if (comment == null)
            return HttpNotFound();

        comment.Name = editedComment.Name;
        comment.Email = editedComment.Email;
        comment.Text = editedComment.Text;
        comment.IsAccepted = editedComment.IsAccepted;

        db.SaveChanges();

        return RedirectToAction("CommentManagement"); // یا صفحه مدیریت کامنت‌ها
    }

}
