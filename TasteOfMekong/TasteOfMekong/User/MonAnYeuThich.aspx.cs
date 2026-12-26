using System;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TasteOfMekong.DAL;
using TasteOfMekong.Models;

namespace TasteOfMekong.User
{
    public partial class MonAnYeuThich : Page
    {
        protected Literal litFavoriteCount;
        protected Label lblMessage;
        protected Panel pnlEmpty;
        protected Repeater rptFavorites;

        protected void Page_Load(object sender, EventArgs e)
        {
            int accountId;
            if (!TryGetAccountId(out accountId))
            {
                RedirectToLogin();
                return;
            }

            if (!IsPostBack)
                LoadFavorites(accountId);
        }

        private void LoadFavorites(int accountId)
        {
            using (var db = new TasteOfMekongDbContext())
            {
                var favorites = db.YeuThichs.AsNoTracking()
                    .Where(x => x.MaTaiKhoan == accountId && x.MonAn.TrangThai)
                    .OrderByDescending(x => x.NgayLuu)
                    .Select(x => new FavoriteCard
                    {
                        MaYeuThich = x.MaYeuThich,
                        MaMonAn = x.MaMonAn,
                        TenMonAn = x.MonAn.TenMonAn,
                        HinhAnh = x.MonAn.HinhAnh,
                        TenDiaPhuong = x.MonAn.DiaPhuong.TenDiaPhuong,
                        ThoiGianNau = x.MonAn.ThoiGianNau,
                        DoKho = x.MonAn.DoKho,
                        NgayLuu = x.NgayLuu
                    })
                    .ToList();

                rptFavorites.DataSource = favorites;
                rptFavorites.DataBind();
                litFavoriteCount.Text = favorites.Count.ToString("N0");
                pnlEmpty.Visible = favorites.Count == 0;
            }
        }

        protected void rptFavorites_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (!string.Equals(e.CommandName, "RemoveFavorite", StringComparison.OrdinalIgnoreCase))
                return;

            int accountId;
            int favoriteId;
            if (!TryGetAccountId(out accountId))
            {
                RedirectToLogin();
                return;
            }

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out favoriteId) || favoriteId <= 0)
            {
                ShowMessage("Không xác định được món ăn cần bỏ lưu.", false);
                return;
            }

            using (var db = new TasteOfMekongDbContext())
            {
                var favorite = db.YeuThichs.FirstOrDefault(x => x.MaYeuThich == favoriteId && x.MaTaiKhoan == accountId);
                if (favorite == null)
                {
                    ShowMessage("Món ăn này không còn trong danh sách đã lưu.", false);
                }
                else
                {
                    db.YeuThichs.Remove(favorite);
                    db.SaveChanges();
                    ShowMessage("Đã bỏ món ăn khỏi danh sách yêu thích.", true);
                }
            }

            LoadFavorites(accountId);
        }

        private bool TryGetAccountId(out int accountId)
        {
            accountId = 0;
            object value = Session["MaTaiKhoan"]
                ?? Session["TaiKhoanId"]
                ?? Session["UserId"]
                ?? Session["TaiKhoan"]
                ?? Session["User"];

            if (value is TaiKhoan account)
            {
                accountId = account.MaTaiKhoan;
                return accountId > 0;
            }

            return value != null && int.TryParse(Convert.ToString(value), out accountId) && accountId > 0;
        }

        private void RedirectToLogin()
        {
            string returnUrl = Request.RawUrl ?? ResolveUrl("~/User/MonAnYeuThich.aspx");
            Response.Redirect(ResolveUrl("~/User/DangNhap.aspx?returnUrl=" + HttpUtility.UrlEncode(returnUrl)), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = Server.HtmlEncode(message);
            lblMessage.CssClass = "alert d-block alert-" + (success ? "success" : "warning");
            lblMessage.Visible = true;
        }

        protected string GetDetailUrl(object id)
        {
            return ResolveUrl("~/User/ChiTietMonAn.aspx?mamon=" + HttpUtility.UrlEncode(Convert.ToString(id)));
        }

        protected bool HasImage(object value)
        {
            return !string.IsNullOrWhiteSpace(Convert.ToString(value));
        }

        protected string GetImageUrl(object value)
        {
            string image = Convert.ToString(value).Trim().Replace("\\", "/");
            if (string.IsNullOrWhiteSpace(image))
                return string.Empty;

            if (image.StartsWith("~/", StringComparison.Ordinal))
                return ResolveUrl(image);

            return ResolveUrl("~/" + image.TrimStart('/'));
        }

        protected string Encode(object value)
        {
            return Server.HtmlEncode(Convert.ToString(value));
        }

        protected string GetCookingTime(object value)
        {
            int minutes;
            return int.TryParse(Convert.ToString(value), out minutes) && minutes > 0 ? minutes + " phút" : "Chưa cập nhật";
        }

        private sealed class FavoriteCard
        {
            public int MaYeuThich { get; set; }
            public int MaMonAn { get; set; }
            public string TenMonAn { get; set; }
            public string HinhAnh { get; set; }
            public string TenDiaPhuong { get; set; }
            public int? ThoiGianNau { get; set; }
            public string DoKho { get; set; }
            public DateTime NgayLuu { get; set; }
        }
    }
}