using System;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TasteOfMekong.DAL;
using TasteOfMekong.Models;

namespace TasteOfMekong.Admin
{
    public partial class QuanLyDanhMuc : Page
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
            using (var db = new TasteOfMekongDbContext())
            {
                var categories = db.DanhMucs
                    .AsNoTracking()
                    .OrderBy(x => x.TenDanhMuc)
                    .Select(x => new
                    {
                        x.MaDanhMuc,
                        x.TenDanhMuc,
                        x.MoTa,
                        SoLuongMonAn = x.MonAns.Count()
                    })
                    .ToList();

                rptCategories.DataSource = categories;
                rptCategories.DataBind();
                pnlEmpty.Visible = categories.Count == 0;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string tenDanhMuc = txtTenDanhMuc.Text.Trim();
            string moTa = txtMoTa.Text.Trim();
            int maDanhMuc;

            if (!int.TryParse(hfMaDanhMuc.Value, out maDanhMuc))
            {
                maDanhMuc = 0;
            }

            using (var db = new TasteOfMekongDbContext())
            {
                if (maDanhMuc == 0)
                {
                    db.DanhMucs.Add(new DanhMuc
                    {
                        TenDanhMuc = tenDanhMuc,
                        MoTa = moTa
                    });

                    db.SaveChanges();
                    ShowMessage("Đã thêm danh mục mới.", "success");
                }
                else
                {
                    var category = db.DanhMucs
                        .SingleOrDefault(x => x.MaDanhMuc == maDanhMuc);

                    if (category == null)
                    {
                        ShowMessage("Không tìm thấy danh mục cần cập nhật.", "warning");
                        return;
                    }

                    category.TenDanhMuc = tenDanhMuc;
                    category.MoTa = moTa;

                    db.SaveChanges();
                    ShowMessage("Đã cập nhật danh mục.", "success");
                }
            }

            ResetForm();
            LoadData();
        }

        protected void rptCategories_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            int maDanhMuc;

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out maDanhMuc) ||
                maDanhMuc <= 0)
            {
                ShowMessage("Mã danh mục không hợp lệ.", "danger");
                return;
            }

            if (e.CommandName == "Edit")
            {
                LoadCategoryForEdit(maDanhMuc);
            }
            else if (e.CommandName == "Delete")
            {
                DeleteCategory(maDanhMuc);
            }
        }

        private void LoadCategoryForEdit(int maDanhMuc)
        {
            using (var db = new TasteOfMekongDbContext())
            {
                var category = db.DanhMucs
                    .AsNoTracking()
                    .SingleOrDefault(x => x.MaDanhMuc == maDanhMuc);

                if (category == null)
                {
                    ShowMessage("Không tìm thấy danh mục cần sửa.", "warning");
                    return;
                }

                hfMaDanhMuc.Value = category.MaDanhMuc.ToString();
                txtTenDanhMuc.Text = category.TenDanhMuc;
                txtMoTa.Text = category.MoTa;
                litFormTitle.Text = "Cập nhật danh mục";
                btnCancel.Visible = true;
            }
        }

        private void DeleteCategory(int maDanhMuc)
        {
            using (var db = new TasteOfMekongDbContext())
            {
                var category = db.DanhMucs
                    .SingleOrDefault(x => x.MaDanhMuc == maDanhMuc);

                if (category == null)
                {
                    ShowMessage("Không tìm thấy danh mục cần xóa.", "warning");
                    return;
                }

                bool hasMonAn = db.MonAns
                    .Any(x => x.MaDanhMuc == maDanhMuc);

                if (hasMonAn)
                {
                    int count = db.MonAns.Count(x => x.MaDanhMuc == maDanhMuc);

                    ShowMessage(
                        "Không thể xóa danh mục này vì đang có "
                        + count
                        + " món ăn tham chiếu. "
                        + "Hãy chuyển các món ăn sang danh mục khác trước khi xóa.",
                        "warning");

                    return;
                }

                try
                {
                    db.DanhMucs.Remove(category);
                    db.SaveChanges();

                    if (hfMaDanhMuc.Value == maDanhMuc.ToString())
                    {
                        ResetForm();
                    }

                    ShowMessage("Đã xóa danh mục.", "success");
                    LoadData();
                }
                catch (DbUpdateException)
                {
                    ShowMessage(
                        "Không thể xóa danh mục vì dữ liệu vẫn đang được tham chiếu.",
                        "danger");
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            hfMaDanhMuc.Value = "0";
            txtTenDanhMuc.Text = string.Empty;
            txtMoTa.Text = string.Empty;
            litFormTitle.Text = "Thêm danh mục mới";
            btnCancel.Visible = false;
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
                StringComparison.Ordinal);
        }

        private void RedirectToLogin()
        {
            string returnUrl =
                Request.RawUrl ?? ResolveUrl("~/Admin/QuanLyDanhMuc.aspx");

            Response.Redirect(
                ResolveUrl(
                    "~/User/DangNhap.aspx?returnUrl="
                    + HttpUtility.UrlEncode(returnUrl)),
                false);

            Context.ApplicationInstance.CompleteRequest();
        }
    }
}