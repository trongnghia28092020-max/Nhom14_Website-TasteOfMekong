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
    public partial class QuanLyBinhLuan : Page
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
            string filter = ddlFilter.SelectedValue;

            using (var db = new TasteOfMekongDbContext())
            {
                var query = db.BinhLuans
                    .AsNoTracking()
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    query = query.Where(x =>
                        x.NoiDung.Contains(keyword) ||
                        (x.MonAn != null &&
                         x.MonAn.TenMonAn.Contains(keyword)));
                }

                if (filter == "approved")
                {
                    query = query.Where(x => x.TrangThai);
                }
                else if (filter == "pending" || filter == "hidden")
                {
                    query = query.Where(x => !x.TrangThai);
                }

                var comments = query
                    .OrderByDescending(x => x.NgayBinhLuan)
                    .ThenByDescending(x => x.MaBinhLuan)
                    .Select(x => new
                    {
                        x.MaBinhLuan,
                        HoTen = x.TaiKhoan == null
                            ? "Không xác định"
                            : x.TaiKhoan.HoTen,
                        TenMonAn = x.MonAn == null
                            ? "Không xác định"
                            : x.MonAn.TenMonAn,
                        x.NoiDung,
                        x.NgayBinhLuan,
                        x.TrangThai
                    })
                    .ToList();

                rptComments.DataSource = comments;
                rptComments.DataBind();
                pnlEmpty.Visible = comments.Count == 0;
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        protected void rptComments_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            int maBinhLuan;

            if (!int.TryParse(
                    Convert.ToString(e.CommandArgument),
                    out maBinhLuan) ||
                maBinhLuan <= 0)
            {
                ShowMessage("Mã bình luận không hợp lệ.", "danger");
                return;
            }

            using (var db = new TasteOfMekongDbContext())
            {
                var comment = db.BinhLuans
                    .SingleOrDefault(x => x.MaBinhLuan == maBinhLuan);

                if (comment == null)
                {
                    ShowMessage(
                        "Không tìm thấy bình luận cần xử lý.",
                        "warning");

                    return;
                }

                if (e.CommandName == "Approve")
                {
                    comment.TrangThai = true;
                }
                else if (e.CommandName == "Hide")
                {
                    comment.TrangThai = false;
                }
                else if (e.CommandName == "Delete")
                {
                    db.BinhLuans.Remove(comment);
                }
                else
                {
                    return;
                }

                try
                {
                    db.SaveChanges();

                    if (e.CommandName == "Approve")
                    {
                        ShowMessage("Đã duyệt bình luận.", "success");
                    }
                    else if (e.CommandName == "Hide")
                    {
                        ShowMessage("Đã ẩn bình luận.", "warning");
                    }
                    else
                    {
                        ShowMessage("Đã xóa bình luận.", "success");
                    }
                }
                catch (DbUpdateException)
                {
                    ShowMessage(
                        "Không thể cập nhật bình luận. Vui lòng thử lại.",
                        "danger");

                    return;
                }
            }

            LoadData();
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
                Request.RawUrl ?? ResolveUrl("~/Admin/QuanLyBinhLuan.aspx");

            Response.Redirect(
                ResolveUrl(
                    "~/User/DangNhap.aspx?returnUrl="
                    + HttpUtility.UrlEncode(returnUrl)),
                false);

            Context.ApplicationInstance.CompleteRequest();
        }
    }
}