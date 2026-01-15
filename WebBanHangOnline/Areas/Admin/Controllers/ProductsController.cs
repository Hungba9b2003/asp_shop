using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanHangOnline.Models;
using WebBanHangOnline.Models.EF;

namespace WebBanHangOnline.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin,Employee")]
    public class ProductsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Admin/Products
        public ActionResult Index(int? page)
        {
            IEnumerable<Product> items = db.Products.OrderByDescending(x => x.Id);
            var pageSize = 10;
            if (page == null)
            {
                page = 1;
            }
            var pageIndex = page.HasValue ? Convert.ToInt32(page) : 1;
            items = items.ToPagedList(pageIndex, pageSize);
            ViewBag.PageSize = pageSize;
            ViewBag.Page = page;
            return View(items);
        }

        public ActionResult Add()
        {
            ViewBag.ProductCategory = new SelectList(db.ProductCategories.ToList(), "Id", "Title");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(Product model, List<string> Images, List<int> rDefault)
        {
            if (ModelState.IsValid)
            {
                if (Images != null && Images.Count > 0)
                {
                    for (int i = 0; i < Images.Count; i++)
                    {
                        if (i + 1 == rDefault[0])
                        {
                            model.Image = Images[i];
                            model.ProductImage.Add(new ProductImage
                            {
                                ProductId = model.Id,
                                Image = Images[i],
                                IsDefault = true
                            });
                        }
                        else
                        {
                            model.ProductImage.Add(new ProductImage
                            {
                                ProductId = model.Id,
                                Image = Images[i],
                                IsDefault = false
                            });
                        }
                    }
                }
                model.CreatedDate = DateTime.Now;
                model.ModifiedDate = DateTime.Now;
                if (string.IsNullOrEmpty(model.SeoTitle))
                {
                    model.SeoTitle = model.Title;
                }
                if (string.IsNullOrEmpty(model.Alias))
                    model.Alias = WebBanHangOnline.Models.Common.Filter.FilterChar(model.Title);
                db.Products.Add(model);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.ProductCategory = new SelectList(db.ProductCategories.ToList(), "Id", "Title");
            return View(model);
        }

        public ActionResult Edit(int id)
        {
            ViewBag.ProductCategory = new SelectList(db.ProductCategories.ToList(), "Id", "Title");
            var item = db.Products.Find(id);
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Product model, List<string> Images, List<int> rDefault)
        {
            if (ModelState.IsValid)
            {
                // BƯỚC 1: Lấy sản phẩm gốc từ Database
                var item = db.Products.Find(model.Id);
                if (item == null)
                {
                    return HttpNotFound();
                }

                // BƯỚC 2: Cập nhật các thông tin cơ bản
                item.Title = model.Title;
                item.Alias = WebBanHangOnline.Models.Common.Filter.FilterChar(model.Title);
                item.ProductCode = model.ProductCode;
                item.ProductCategoryId = model.ProductCategoryId;
                item.Description = model.Description;
                item.Detail = model.Detail;
                item.Quantity = model.Quantity;
                item.Price = model.Price;
                item.PriceSale = model.PriceSale;
                item.OriginalPrice = model.OriginalPrice;

                // Cập nhật trạng thái
                item.IsActive = model.IsActive;
                item.IsHot = model.IsHot;
                item.IsFeature = model.IsFeature;
                item.IsSale = model.IsSale;

                // Cập nhật SEO
                item.SeoTitle = model.SeoTitle;
                item.SeoKeywords = model.SeoKeywords;
                item.SeoDescription = model.SeoDescription;
                item.ModifiedDate = DateTime.Now;

                // BƯỚC 3: Xử lý danh sách ảnh (QUAN TRỌNG NHẤT)

                // 3.1. Xóa toàn bộ ảnh cũ của sản phẩm này
                var oldImages = db.ProductImages.Where(x => x.ProductId == model.Id).ToList();
                if (oldImages.Any())
                {
                    db.ProductImages.RemoveRange(oldImages);
                }

                // 3.2. Thêm lại danh sách ảnh mới từ View gửi lên
                if (Images != null && Images.Count > 0)
                {
                    for (int i = 0; i < Images.Count; i++)
                    {
                        var newImage = new ProductImage
                        {
                            ProductId = item.Id, // Gắn ID sản phẩm
                            Image = Images[i],
                            IsDefault = false
                        };

                        // Kiểm tra nếu ảnh này được chọn làm đại diện
                        // (rDefault gửi lên giá trị bắt đầu từ 1, vòng lặp i từ 0, nên so sánh i+1)
                        if (rDefault != null && rDefault.Count > 0 && (i + 1) == rDefault[0])
                        {
                            newImage.IsDefault = true;
                            item.Image = Images[i]; // Cập nhật cả ảnh đại diện ở bảng cha Product
                        }

                        db.ProductImages.Add(newImage);
                    }
                }
                else
                {
                    // Nếu người dùng xóa hết ảnh thì set ảnh đại diện bảng cha về null
                    item.Image = null;
                }

                // BƯỚC 4: Lưu thay đổi
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            // Nếu dữ liệu không hợp lệ thì load lại danh mục để hiển thị lại View
            ViewBag.ProductCategory = new SelectList(db.ProductCategories.ToList(), "Id", "Title");
            return View(model);
        }

        [HttpPost]
        public ActionResult Delete(int id)
        {
            var item = db.Products.Find(id);
            if (item != null)
            {
                // Xóa ảnh con trước khi xóa sản phẩm cha để tránh lỗi khóa ngoại
                var checkImg = item.ProductImage.Where(x => x.ProductId == item.Id).ToList();
                if (checkImg != null)
                {
                    db.ProductImages.RemoveRange(checkImg);
                }

                db.Products.Remove(item);
                db.SaveChanges();
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }

        [HttpPost]
        public ActionResult IsActive(int id)
        {
            var item = db.Products.Find(id);
            if (item != null)
            {
                item.IsActive = !item.IsActive;
                db.Entry(item).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return Json(new { success = true, isAcive = item.IsActive });
            }

            return Json(new { success = false });
        }

        [HttpPost]
        public ActionResult IsHome(int id)
        {
            var item = db.Products.Find(id);
            if (item != null)
            {
                item.IsHome = !item.IsHome;
                db.Entry(item).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return Json(new { success = true, IsHome = item.IsHome });
            }

            return Json(new { success = false });
        }

        [HttpPost]
        public ActionResult IsSale(int id)
        {
            var item = db.Products.Find(id);
            if (item != null)
            {
                item.IsSale = !item.IsSale;
                db.Entry(item).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return Json(new { success = true, IsSale = item.IsSale });
            }

            return Json(new { success = false });
        }
    }
}