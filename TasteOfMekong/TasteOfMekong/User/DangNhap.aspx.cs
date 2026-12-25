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
    public partial class DangNhap : Page
    {
        protected TextBox txtEmail;
        protected TextBox txtMatKhau;
        protected Button btnDangNhap;
        protected Label lblError;

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnDangNhap_Click(object sender, EventArgs e)
        {
            string email = (txtEmail.Text ?? string.Empty).Trim();
            string password = txtMatKhau.Text ?? string.Empty;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Vui lòng nhập đầy đủ email và mật khẩu.");
                return;
            }

            TaiKhoan account;
            using (var db = new TasteOfMekongDbContext())
            {
                string normalizedEmail = email.ToLower();
                account = db.TaiKhoans.AsNoTracking()
                    .FirstOrDefault(x => x.Email != null && x.Email.ToLower() == normalizedEmail);
            }

            if (account == null)
            {
                ShowError("Email hoặc mật khẩu không chính xác.");
                return;
            }

            if (!account.TrangThai)
            {
                ShowError("Tài khoản của bạn đã bị khóa. Vui lòng liên hệ quản trị viên.");
                return;
            }

            if (!VerifyPassword(password, account.MatKhau))
            {
                ShowError("Email hoặc mật khẩu không chính xác.");
                return;
            }

            Session["MaTaiKhoan"] = account.MaTaiKhoan;
            Session["HoTen"] = account.HoTen ?? string.Empty;
            Session["Email"] = account.Email ?? email;
            Session["VaiTro"] = account.VaiTro ?? "User";

            string role = account.VaiTro ?? string.Empty;
            string destination = string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase)
                ? "~/Admin/Dashboard.aspx"
                : GetSafeReturnUrl();

            Response.Redirect(ResolveUrl(destination), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private bool VerifyPassword(string enteredPassword, string storedPassword)
        {
            if (string.IsNullOrEmpty(storedPassword))
                return false;

            return string.Equals(enteredPassword, storedPassword, StringComparison.Ordinal);
        }

        private string GetSafeReturnUrl()
        {
            string returnUrl = Request.QueryString["returnUrl"];
            if (string.IsNullOrWhiteSpace(returnUrl))
                return "~/User/TrangChu.aspx";

            returnUrl = returnUrl.Trim();
            if (returnUrl.StartsWith("~/", StringComparison.Ordinal)
                || returnUrl.StartsWith("/User/", StringComparison.OrdinalIgnoreCase)
                || returnUrl.StartsWith("/Admin/", StringComparison.OrdinalIgnoreCase))
            {
                return returnUrl;
            }

            return "~/User/TrangChu.aspx";
        }

        private void ShowError(string message)
        {
            lblError.Text = Server.HtmlEncode(message);
            lblError.Visible = true;
        }
    }
}