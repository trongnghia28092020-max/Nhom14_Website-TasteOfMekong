using System;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TasteOfMekong.DAL;

namespace TasteOfMekong.Admin
{
    public partial class QuanLyTaiKhoan : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsAdmin())
            {
                RedirectToLogin();
                return;
            }

            if (!IsPostBack)
            {
                LoadData();
            }
        }

        private void LoadData()
        {
            string keyword = (txtSearch.Text ?? string.Empty).Trim();
            string role = ddlVaiTro.SelectedValue;
            string status = ddlTrangThai.SelectedValue;

            using (var db = new TasteOfMekongDbContext())
            {
                var query = db.TaiKhoans
                    .AsNoTracking()
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    query = query.Where(x =>
                        x.HoTen.Contains(keyword) ||
                        x.Email.Contains(keyword));
                }

                if (!string.IsNullOrWhiteSpace(role))
                {
                    query = query.Where(x => x.VaiTro == role);
                }

                if (status == "1")
                {
                    query = query.Where(x => x.TrangThai);
                }
                else if (status == "0")
                {
                    query = query.Where(x => !x.TrangThai);
                }

                var accounts = query
                    .OrderBy(x => x.HoTen)
                    .ThenBy(x => x.MaTaiKhoan)
                    .Select(x => new
                    {
                        x.MaTaiKhoan,
                        x.HoTen,
                        x.Email,
                        x.VaiTro,
                        x.NgayTao,
                        x.TrangThai
                    })
                    .ToList();

                rptAccounts.DataSource = accounts;
                rptAccounts.DataBind();
                pnlEmpty.Visible = accounts.Count == 0;
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        protected void rptAccounts_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            int maTaiKhoan;

            if (!int.TryParse(
                    Convert.ToString(e.CommandArgument),
                    out maTaiKhoan) ||
                maTaiKhoan <= 0)
            {
                ShowMessage("Mã tài khoản không hợp lệ.", "danger");
                return;
            }

            if (IsCurrentAccount(maTaiKhoan))
            {
                ShowMessage(
                    "Bạn không thể tự hạ quyền hoặc tự khóa tài khoản đang đăng nhập.",
                    "warning");

                return;
            }

            if (e.CommandName == "ToggleRole")
            {
                ToggleRole(maTaiKhoan);
            }
            else if (e.CommandName == "ToggleStatus")
            {
                ToggleStatus(maTaiKhoan);
            }
        }

        private void ToggleRole(int maTaiKhoan)
        {
            using (var db = new TasteOfMekongDbContext())
            {
                var account = db.TaiKhoans
                    .SingleOrDefault(x => x.MaTaiKhoan == maTaiKhoan);

                if (account == null)
                {
                    ShowMessage(
                        "Không tìm thấy tài khoản cần cập nhật.",
                        "warning");

                    return;
                }

                if (IsCurrentAccount(account.MaTaiKhoan))
                {
                    ShowMessage(
                        "Bạn không thể tự hạ quyền tài khoản đang đăng nhập.",
                        "warning");

                    return;
                }

                account.VaiTro = string.Equals(
                    account.VaiTro,
                    "Admin",
                    StringComparison.OrdinalIgnoreCase)
                    ? "User"
                    : "Admin";

                try
                {
                    db.SaveChanges();

                    ShowMessage(
                        account.VaiTro == "Admin"
                            ? "Đã cấp quyền Admin cho tài khoản."
                            : "Đã hạ tài khoản xuống vai trò User.",
                        "success");
                }
                catch (DbUpdateException)
                {
                    ShowMessage(
                        "Không thể cập nhật vai trò tài khoản.",
                        "danger");

                    return;
                }
            }

            LoadData();
        }

        private void ToggleStatus(int maTaiKhoan)
        {
            using (var db = new TasteOfMekongDbContext())
            {
                var account = db.TaiKhoans
                    .SingleOrDefault(x => x.MaTaiKhoan == maTaiKhoan);

                if (account == null)
                {
                    ShowMessage(
                        "Không tìm thấy tài khoản cần cập nhật.",
                        "warning");

                    return;
                }

                if (IsCurrentAccount(account.MaTaiKhoan))
                {
                    ShowMessage(
                        "Bạn không thể tự khóa tài khoản đang đăng nhập.",
                        "warning");

                    return;
                }

                account.TrangThai = !account.TrangThai;

                try
                {
                    db.SaveChanges();

                    ShowMessage(
                        account.TrangThai
                            ? "Đã mở khóa tài khoản."
                            : "Đã khóa tài khoản.",
                        "success");
                }
                catch (DbUpdateException)
                {
                    ShowMessage(
                        "Không thể cập nhật trạng thái tài khoản.",
                        "danger");

                    return;
                }
            }

            LoadData();
        }

        protected bool IsCurrentAccount(object value)
        {
            int accountId;

            if (!int.TryParse(
                    Convert.ToString(Session["MaTaiKhoan"]),
                    out accountId))
            {
                return false;
            }

            int targetId;

            return int.TryParse(Convert.ToString(value), out targetId)
                && accountId == targetId;
        }

        private bool IsCurrentAccount(int maTaiKhoan)
        {
            return IsCurrentAccount((object)maTaiKhoan);
        }

        protected string Encode(object value)
        {
            return Server.HtmlEncode(Convert.ToString(value));
        }

        private void ShowMessage(string message, string type)
        {
            litMessage.Text =
                "<div class=\"alert alert-"
                + Server.HtmlEncode(type)
                + " alert-dismissible fade show\">"
                + Server.HtmlEncode(message)
                + "<button type=\"button\" class=\"btn-close\" "
                + "data-bs-dismiss=\"alert\"></button></div>";
        }

        private bool IsAdmin()
        {
            return string.Equals(
                Convert.ToString(Session["VaiTro"]),
                "Admin",
                StringComparison.OrdinalIgnoreCase);
        }

        private void RedirectToLogin()
        {
            string returnUrl =
                Request.RawUrl ?? ResolveUrl("~/Admin/QuanLyTaiKhoan.aspx");

            Response.Redirect(
                ResolveUrl(
                    "~/User/DangNhap.aspx?returnUrl="
                    + HttpUtility.UrlEncode(returnUrl)),
                false);

            Context.ApplicationInstance.CompleteRequest();
        }
    }
}