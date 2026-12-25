using System;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TasteOfMekong.DAL;

namespace TasteOfMekong.Admin
{
    public partial class Dashboard : Page
    {
        protected Literal litRecipeCount;
        protected Literal litAccountCount;
        protected Literal litPendingCommentCount;
        protected Literal litAverageRating;
        protected Literal litCategoryCount;
        protected Literal litLocationCount;
        protected Literal litIngredientCount;
        protected Literal litStepCount;
        protected Literal litFavoriteCount;
        protected Repeater rptLatestRecipes;
        protected Repeater rptPendingComments;
        protected Panel pnlNoRecipes;
        protected Panel pnlNoPendingComments;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsAdmin())
            {
                RedirectToLogin();
                return;
            }

            if (!IsPostBack)
                LoadDashboard();
        }

        private void LoadDashboard()
        {
            using (var db = new TasteOfMekongDbContext())
            {
                litRecipeCount.Text = db.MonAns.Count(x => x.TrangThai).ToString("N0");
                litAccountCount.Text = db.TaiKhoans.Count(x => x.TrangThai).ToString("N0");
                litPendingCommentCount.Text = db.BinhLuans.Count(x => !x.TrangThai).ToString("N0");

                double averageRating = db.DanhGias.Select(x => (double?)x.SoSao).Average() ?? 0;
                litAverageRating.Text = averageRating > 0 ? averageRating.ToString("0.0") + "/5" : "Chưa có";

                litCategoryCount.Text = db.DanhMucs.Count().ToString("N0");
                litLocationCount.Text = db.DiaPhuongs.Count().ToString("N0");
                litIngredientCount.Text = db.NguyenLieus.Count().ToString("N0");
                litStepCount.Text = db.CongThucs.Count().ToString("N0");
                litFavoriteCount.Text = db.YeuThichs.Count().ToString("N0");

                var latestRecipes = db.MonAns.AsNoTracking()
                    .Where(x => x.TrangThai)
                    .OrderByDescending(x => x.NgayDang)
                    .Take(6)
                    .Select(x => new LatestRecipe
                    {
                        TenMonAn = x.TenMonAn,
                        TenDanhMuc = x.DanhMuc == null ? string.Empty : x.DanhMuc.TenDanhMuc,
                        TenDiaPhuong = x.DiaPhuong == null ? string.Empty : x.DiaPhuong.TenDiaPhuong,
                        NgayDang = x.NgayDang
                    })
                    .ToList();
                rptLatestRecipes.DataSource = latestRecipes;
                rptLatestRecipes.DataBind();
                pnlNoRecipes.Visible = latestRecipes.Count == 0;

                var pendingComments = db.BinhLuans.AsNoTracking()
                    .Where(x => !x.TrangThai)
                    .OrderByDescending(x => x.NgayBinhLuan)
                    .Take(5)
                    .Select(x => new PendingComment
                    {
                        HoTen = x.TaiKhoan == null ? "Tài khoản không xác định" : x.TaiKhoan.HoTen,
                        TenMonAn = x.MonAn == null ? "Món ăn không xác định" : x.MonAn.TenMonAn,
                        NoiDung = x.NoiDung,
                        NgayBinhLuan = x.NgayBinhLuan
                    })
                    .ToList();
                rptPendingComments.DataSource = pendingComments;
                rptPendingComments.DataBind();
                pnlNoPendingComments.Visible = pendingComments.Count == 0;
            }
        }

        protected string Encode(object value)
        {
            return Server.HtmlEncode(Convert.ToString(value));
        }

        private bool IsAdmin()
        {
            return string.Equals(Convert.ToString(Session["VaiTro"]), "Admin", StringComparison.Ordinal);
        }

        private void RedirectToLogin()
        {
            string returnUrl = Request.RawUrl ?? ResolveUrl("~/Admin/Dashboard.aspx");
            Response.Redirect(ResolveUrl("~/User/DangNhap.aspx?returnUrl=" + HttpUtility.UrlEncode(returnUrl)), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private sealed class LatestRecipe
        {
            public string TenMonAn { get; set; }
            public string TenDanhMuc { get; set; }
            public string TenDiaPhuong { get; set; }
            public DateTime NgayDang { get; set; }
        }

        private sealed class PendingComment
        {
            public string HoTen { get; set; }
            public string TenMonAn { get; set; }
            public string NoiDung { get; set; }
            public DateTime NgayBinhLuan { get; set; }
        }
    }
}