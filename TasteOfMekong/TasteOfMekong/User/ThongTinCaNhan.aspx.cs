using System;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TasteOfMekong.DAL;
using TasteOfMekong.Models;

namespace TasteOfMekong.User
{
    public partial class ThongTinCaNhan : Page
    {


        protected void Page_Load(object sender, EventArgs e)
        {
            int accountId;
            if (!TryGetAccountId(out accountId))
            {
                string returnUrl = HttpUtility.UrlEncode(Request.RawUrl ?? "~/User/ThongTinCaNhan.aspx");
                Response.Redirect(ResolveUrl("~/User/DangNhap.aspx?returnUrl=" + returnUrl), false);
                return;
            }

            if (!IsPostBack)
            {
                LoadProfile(accountId);
            }
        }

        private void LoadProfile(int accountId)
        {
            using (var db = new TasteOfMekongDbContext())
            {
                var user = db.TaiKhoans.AsNoTracking().FirstOrDefault(x => x.MaTaiKhoan == accountId);
                if (user == null)
                {
                    Response.Redirect(ResolveUrl("~/User/DangNhap.aspx"), false);
                    return;
                }

                string displayName = !string.IsNullOrWhiteSpace(user.HoTen) ? user.HoTen : user.Email;
                litAvatarInitial.Text = GetInitial(displayName);
                litHeaderName.Text = Server.HtmlEncode(displayName ?? "Thành viên");
                litUsername.Text = Server.HtmlEncode(user.Email ?? string.Empty);

                txtHoTen.Text = user.HoTen ?? string.Empty;
                txtEmail.Text = user.Email ?? string.Empty;

                litFavCount.Text = db.YeuThichs.Count(x => x.MaTaiKhoan == accountId).ToString("N0");
                litReviewCount.Text = db.DanhGias.Count(x => x.MaTaiKhoan == accountId).ToString("N0");
                litCommentCount.Text = db.BinhLuans.Count(x => x.MaTaiKhoan == accountId).ToString("N0");
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int accountId;
            if (!TryGetAccountId(out accountId))
            {
                Response.Redirect(ResolveUrl("~/User/DangNhap.aspx"), false);
                return;
            }

            string hoTen = (txtHoTen.Text ?? string.Empty).Trim();
            string email = (txtEmail.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                ShowStatus("Vui lòng nhập họ và tên.", false);
                return;
            }

            using (var db = new TasteOfMekongDbContext())
            {
                var user = db.TaiKhoans.FirstOrDefault(x => x.MaTaiKhoan == accountId);
                if (user == null)
                {
                    ShowStatus("Không tìm thấy tài khoản.", false);
                    return;
                }

                user.HoTen = hoTen;
                user.Email = email;
                db.SaveChanges();

                // Đồng bộ lại Session để navbar cập nhật tên ngay
                Session["HoTen"] = hoTen;
                if (Session["TaiKhoan"] is TaiKhoan tk)
                {
                    tk.HoTen = hoTen;
                    tk.Email = email;
                }
            }

            ShowStatus("Đã cập nhật thông tin cá nhân.", true);
            LoadProfile(accountId);
        }

        private bool TryGetAccountId(out int accountId)
        {
            accountId = 0;
            object sessionValue = Session["MaTaiKhoan"] ?? Session["TaiKhoanId"] ?? Session["UserId"] ?? Session["TaiKhoan"] ?? Session["User"];
            if (sessionValue is TaiKhoan account)
            {
                accountId = account.MaTaiKhoan;
                return accountId > 0;
            }
            return sessionValue != null && int.TryParse(Convert.ToString(sessionValue), out accountId) && accountId > 0;
        }

        private static string GetInitial(string name)
        {
            string trimmed = (name ?? string.Empty).Trim();
            return string.IsNullOrEmpty(trimmed) ? "?" : trimmed.Substring(0, 1).ToUpperInvariant();
        }

        private void ShowStatus(string message, bool success)
        {
            lblStatus.Text = Server.HtmlEncode(message);
            lblStatus.CssClass = "alert d-block mt-3 mb-0 alert-" + (success ? "success" : "warning");
            lblStatus.Visible = true;
        }
    }
}