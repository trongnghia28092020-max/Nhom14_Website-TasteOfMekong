using System;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using TasteOfMekong.DAL;
using TasteOfMekong.Models;

namespace TasteOfMekong.User
{
    public partial class ChiTietMonAn : Page
    {
        protected Panel pnlNotFound;
        protected Panel pnlDetail;
        protected Panel pnlRecipeImage;
        protected Image imgRecipe;
        protected HtmlGenericControl iconPlaceholder;
        protected HtmlGenericControl textPlaceholder;
        protected Label lblLocation;
        protected Label lblCategory;
        protected Literal litRecipeName;
        protected Literal litDescription;
        protected Literal litCookingTime;
        protected Literal litDifficulty;
        protected Literal litRating;
        protected LinkButton btnFavorite;
        protected HtmlGenericControl iconFavorite;
        protected Literal litFavoriteText;
        protected Label lblMessage;
        protected Repeater rptIngredients;
        protected Panel pnlNoIngredients;
        protected Repeater rptSteps;
        protected Panel pnlNoSteps;
        protected DropDownList ddlStars;
        protected TextBox txtReview;
        protected Button btnSubmitReview;
        protected TextBox txtComment;
        protected Button btnSubmitComment;
        protected Repeater rptComments;
        protected Panel pnlNoComments;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadRecipe();
        }

        private void LoadRecipe()
        {
            int recipeId;
            if (!TryGetRecipeId(out recipeId))
            {
                ShowNotFound();
                return;
            }

            using (var db = new TasteOfMekongDbContext())
            {
                var recipe = db.MonAns.AsNoTracking()
                    .Include(x => x.DanhMuc)
                    .Include(x => x.DiaPhuong)
                    .FirstOrDefault(x => x.MaMonAn == recipeId && x.TrangThai);

                if (recipe == null)
                {
                    ShowNotFound();
                    return;
                }

                pnlNotFound.Visible = false;
                pnlDetail.Visible = true;
                litRecipeName.Text = Server.HtmlEncode(recipe.TenMonAn ?? string.Empty);
                litDescription.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(recipe.MoTa) ? "Khám phá công thức đậm đà hương vị miền Tây." : recipe.MoTa);
                lblLocation.Text = "<i class=\"bi bi-geo-alt me-1\"></i>" + Server.HtmlEncode(recipe.DiaPhuong == null ? "Chưa cập nhật" : recipe.DiaPhuong.TenDiaPhuong);
                lblCategory.Text = "<i class=\"bi bi-tag me-1\"></i>" + Server.HtmlEncode(recipe.DanhMuc == null ? "Chưa phân loại" : recipe.DanhMuc.TenDanhMuc);
                litCookingTime.Text = GetCookingTime(recipe.ThoiGianNau);
                litDifficulty.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(recipe.DoKho) ? "Chưa cập nhật" : recipe.DoKho);

                double rating = db.DanhGias.AsNoTracking()
                    .Where(x => x.MaMonAn == recipeId)
                    .Select(x => (double?)x.SoSao)
                    .Average() ?? 0;
                litRating.Text = rating > 0 ? rating.ToString("0.0") + "/5" : "Chưa có đánh giá";
                BindImage(recipe.HinhAnh, recipe.TenMonAn);

                var ingredients = db.ChiTietNguyenLieus.AsNoTracking()
                    .Where(x => x.MaMonAn == recipeId)
                    .OrderBy(x => x.MaChiTiet)
                    .Select(x => new IngredientRow { TenNguyenLieu = x.NguyenLieu.TenNguyenLieu, SoLuong = x.SoLuong, DonViTinh = x.NguyenLieu.DonViTinh })
                    .ToList();
                rptIngredients.DataSource = ingredients;
                rptIngredients.DataBind();
                pnlNoIngredients.Visible = ingredients.Count == 0;

                var steps = db.CongThucs.AsNoTracking().Where(x => x.MaMonAn == recipeId).OrderBy(x => x.BuocSo).ToList();
                rptSteps.DataSource = steps;
                rptSteps.DataBind();
                pnlNoSteps.Visible = steps.Count == 0;
                LoadFavoriteState(db, recipeId);
                LoadComments(db, recipeId);
            }
        }

        private void LoadFavoriteState(TasteOfMekongDbContext db, int recipeId)
        {
            int accountId;
            if (!TryGetAccountId(out accountId))
            {
                SetFavoriteButton(false);
                return;
            }

            bool saved = db.YeuThichs.AsNoTracking().Any(x => x.MaTaiKhoan == accountId && x.MaMonAn == recipeId);
            SetFavoriteButton(saved);
        }

        private void LoadComments(TasteOfMekongDbContext db, int recipeId)
        {
            var comments = db.BinhLuans.AsNoTracking()
                .Where(x => x.MaMonAn == recipeId && x.TrangThai)
                .OrderByDescending(x => x.NgayBinhLuan)
                .Select(x => new CommentRow { HoTen = x.TaiKhoan.HoTen, NoiDung = x.NoiDung, NgayBinhLuan = x.NgayBinhLuan })
                .ToList();
            rptComments.DataSource = comments;
            rptComments.DataBind();
            pnlNoComments.Visible = comments.Count == 0;
        }

        protected void btnFavorite_Click(object sender, EventArgs e)
        {
            int recipeId;
            int accountId;
            if (!TryGetRecipeId(out recipeId)) { ShowNotFound(); return; }
            if (!TryGetAccountId(out accountId)) { ShowMessage("Vui lòng đăng nhập để lưu món ăn yêu thích.", false); return; }

            using (var db = new TasteOfMekongDbContext())
            {
                var favorite = db.YeuThichs.FirstOrDefault(x => x.MaTaiKhoan == accountId && x.MaMonAn == recipeId);
                if (favorite == null)
                {
                    db.YeuThichs.Add(new YeuThich { MaTaiKhoan = accountId, MaMonAn = recipeId });
                    ShowMessage("Đã lưu món ăn vào danh sách yêu thích.", true);
                }
                else
                {
                    db.YeuThichs.Remove(favorite);
                    ShowMessage("Đã bỏ món ăn khỏi danh sách yêu thích.", true);
                }
                db.SaveChanges();
                LoadFavoriteState(db, recipeId);
            }
        }

        protected void btnSubmitReview_Click(object sender, EventArgs e)
        {
            int recipeId;
            int accountId;
            int stars;
            if (!TryGetRecipeId(out recipeId)) { ShowNotFound(); return; }
            if (!TryGetAccountId(out accountId)) { ShowMessage("Vui lòng đăng nhập để gửi đánh giá.", false); return; }
            if (!int.TryParse(ddlStars.SelectedValue, out stars) || stars < 1 || stars > 5) { ShowMessage("Số sao đánh giá không hợp lệ.", false); return; }

            using (var db = new TasteOfMekongDbContext())
            {
                var review = db.DanhGias.FirstOrDefault(x => x.MaTaiKhoan == accountId && x.MaMonAn == recipeId);
                if (review == null)
                    db.DanhGias.Add(new DanhGia { MaTaiKhoan = accountId, MaMonAn = recipeId, SoSao = stars, NhanXet = txtReview.Text.Trim() });
                else
                {
                    review.SoSao = stars;
                    review.NhanXet = txtReview.Text.Trim();
                    review.NgayDanhGia = DateTime.Now;
                }
                db.SaveChanges();
            }
            txtReview.Text = string.Empty;
            ShowMessage("Đánh giá của bạn đã được ghi nhận.", true);
            LoadRecipe();
        }

        protected void btnSubmitComment_Click(object sender, EventArgs e)
        {
            int recipeId;
            int accountId;
            if (!TryGetRecipeId(out recipeId)) { ShowNotFound(); return; }
            if (!TryGetAccountId(out accountId)) { ShowMessage("Vui lòng đăng nhập để gửi bình luận.", false); return; }
            string content = txtComment.Text.Trim();
            if (string.IsNullOrWhiteSpace(content)) { ShowMessage("Vui lòng nhập nội dung bình luận.", false); return; }

            using (var db = new TasteOfMekongDbContext())
            {
                db.BinhLuans.Add(new BinhLuan { MaTaiKhoan = accountId, MaMonAn = recipeId, NoiDung = content, TrangThai = false });
                db.SaveChanges();
            }
            txtComment.Text = string.Empty;
            ShowMessage("Bình luận đã được gửi và đang chờ duyệt.", true);
            LoadRecipe();
        }

        private bool TryGetRecipeId(out int recipeId)
        {
            return int.TryParse(Request.QueryString["id"], out recipeId) && recipeId > 0
                || int.TryParse(Request.QueryString["mamon"], out recipeId) && recipeId > 0;
        }

        private bool TryGetAccountId(out int accountId)
        {
            accountId = 0;
            object sessionValue = Session["MaTaiKhoan"] ?? Session["TaiKhoanId"] ?? Session["UserId"] ?? Session["TaiKhoan"] ?? Session["User"];
            if (sessionValue is TaiKhoan account) { accountId = account.MaTaiKhoan; return accountId > 0; }
            return sessionValue != null && int.TryParse(Convert.ToString(sessionValue), out accountId) && accountId > 0;
        }

        private void ShowNotFound()
        {
            pnlNotFound.Visible = true;
            pnlDetail.Visible = false;
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = Server.HtmlEncode(message);
            lblMessage.CssClass = "alert alert-message d-block mt-3 mb-0 alert-" + (success ? "success" : "warning");
            lblMessage.Visible = true;
        }

        private void BindImage(string imagePath, string recipeName)
        {
            bool hasImage = !string.IsNullOrWhiteSpace(imagePath);
            imgRecipe.Visible = hasImage;
            iconPlaceholder.Visible = !hasImage;
            textPlaceholder.Visible = !hasImage;
            imgRecipe.AlternateText = recipeName ?? "Ảnh món ăn";
            imgRecipe.Style["object-fit"] = "cover";
            imgRecipe.ImageUrl = hasImage ? NormalizeImageUrl(imagePath) : string.Empty;
        }

        private string NormalizeImageUrl(string imagePath)
        {
            string path = (imagePath ?? string.Empty).Trim().Replace("\\", "/");
            if (string.IsNullOrWhiteSpace(path))
                return string.Empty;

            Uri absoluteUri;
            if (Uri.TryCreate(path, UriKind.Absolute, out absoluteUri)
                && (absoluteUri.Scheme == Uri.UriSchemeHttp || absoluteUri.Scheme == Uri.UriSchemeHttps))
                return path;

            if (path.StartsWith("~/", StringComparison.Ordinal))
                return ResolveUrl(path);

            return ResolveUrl("~/" + path.TrimStart('/'));
        }

        private void SetFavoriteButton(bool saved)
        {
            iconFavorite.Attributes["class"] = saved ? "bi bi-heart-fill me-1" : "bi bi-heart me-1";
            litFavoriteText.Text = saved ? "Bỏ yêu thích" : "Lưu yêu thích";
        }

        protected string GetInitial(object value)
        {
            string name = Convert.ToString(value).Trim();
            return string.IsNullOrEmpty(name) ? "?" : name.Substring(0, 1).ToUpperInvariant();
        }

        private static string GetCookingTime(int? minutes)
        {
            return minutes.HasValue && minutes.Value > 0 ? minutes.Value + " phút" : "Chưa cập nhật";
        }

        private sealed class IngredientRow
        {
            public string TenNguyenLieu { get; set; }
            public decimal SoLuong { get; set; }
            public string DonViTinh { get; set; }
        }

        private sealed class CommentRow
        {
            public string HoTen { get; set; }
            public string NoiDung { get; set; }
            public DateTime NgayBinhLuan { get; set; }
        }
    }
}