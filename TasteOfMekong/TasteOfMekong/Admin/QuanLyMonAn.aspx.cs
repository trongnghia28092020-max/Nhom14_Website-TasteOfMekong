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
    public partial class QuanLyMonAn : Page
    {
        private const int PageSize = 10;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsAdmin())
            {
                RedirectToLogin();
                return;
            }

            if (!IsPostBack)
            {
                LoadFilters();
                BindMonAn();
            }
        }

        private void LoadFilters()
        {
            using (var db = new TasteOfMekongDbContext())
            {
                ddlDanhMuc.DataSource = db.DanhMucs
                    .AsNoTracking()
                    .OrderBy(x => x.TenDanhMuc)
                    .ToList();

                ddlDanhMuc.DataTextField = "TenDanhMuc";
                ddlDanhMuc.DataValueField = "MaDanhMuc";
                ddlDanhMuc.DataBind();
                ddlDanhMuc.Items.Insert(0, new ListItem("Tất cả danh mục", string.Empty));

                ddlDiaPhuong.DataSource = db.DiaPhuongs
                    .AsNoTracking()
                    .OrderBy(x => x.TenDiaPhuong)
                    .ToList();

                ddlDiaPhuong.DataTextField = "TenDiaPhuong";
                ddlDiaPhuong.DataValueField = "MaDiaPhuong";
                ddlDiaPhuong.DataBind();
                ddlDiaPhuong.Items.Insert(0, new ListItem("Tất cả địa phương", string.Empty));
            }
        }

        private void BindMonAn()
        {
            string keyword = txtKeyword.Text == null
                ? string.Empty
                : txtKeyword.Text.Trim();

            int maDanhMuc;
            int maDiaPhuong;

            using (var db = new TasteOfMekongDbContext())
            {
                var query = db.MonAns
                    .AsNoTracking()
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    query = query.Where(x =>
                        x.TenMonAn.Contains(keyword) ||
                        (x.MoTa != null && x.MoTa.Contains(keyword)));
                }

                if (int.TryParse(ddlDanhMuc.SelectedValue, out maDanhMuc))
                {
                    query = query.Where(x => x.MaDanhMuc == maDanhMuc);
                }

                if (int.TryParse(ddlDiaPhuong.SelectedValue, out maDiaPhuong))
                {
                    query = query.Where(x => x.MaDiaPhuong == maDiaPhuong);
                }

                if (ddlTrangThai.SelectedValue == "1")
                {
                    query = query.Where(x => x.TrangThai);
                }
                else if (ddlTrangThai.SelectedValue == "0")
                {
                    query = query.Where(x => !x.TrangThai);
                }

                var monAnList = query
                    .OrderByDescending(x => x.NgayDang)
                    .ThenByDescending(x => x.MaMonAn)
                    .Select(x => new MonAnRow
                    {
                        MaMonAn = x.MaMonAn,
                        TenMonAn = x.TenMonAn,
                        HinhAnh = x.HinhAnh,
                        TenDanhMuc = x.DanhMuc == null
                            ? "Chưa phân loại"
                            : x.DanhMuc.TenDanhMuc,
                        TenDiaPhuong = x.DiaPhuong == null
                            ? "Chưa cập nhật"
                            : x.DiaPhuong.TenDiaPhuong,
                        DoKho = x.DoKho,
                        LuotThich = x.YeuThichs.Count(),
                        TrangThai = x.TrangThai
                    })
                    .ToList();

                gvMonAn.PageSize = PageSize;
                gvMonAn.DataSource = monAnList;
                gvMonAn.DataBind();
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            gvMonAn.PageIndex = 0;
            BindMonAn();
        }

        protected void gvMonAn_PageIndexChanging(
            object sender,
            GridViewPageEventArgs e)
        {
            if (!IsAdmin())
            {
                RedirectToLogin();
                return;
            }

            gvMonAn.PageIndex = e.NewPageIndex;
            BindMonAn();
        }

        protected void gvMonAn_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (!IsAdmin())
            {
                RedirectToLogin();
                return;
            }

            int maMonAn;

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out maMonAn) ||
                maMonAn <= 0)
            {
                ShowMessage("Mã món ăn không hợp lệ.", "danger");
                return;
            }

            switch (e.CommandName)
            {
                case "ToggleTrangThai":
                    ToggleTrangThai(maMonAn);
                    break;

                case "DeleteMonAn":
                    DeleteMonAn(maMonAn);
                    break;
            }
        }

        private void ToggleTrangThai(int maMonAn)
        {
            using (var db = new TasteOfMekongDbContext())
            {
                var monAn = db.MonAns
                    .SingleOrDefault(x => x.MaMonAn == maMonAn);

                if (monAn == null)
                {
                    ShowMessage("Không tìm thấy món ăn cần cập nhật.", "warning");
                    return;
                }

                monAn.TrangThai = !monAn.TrangThai;
                db.SaveChanges();

                ShowMessage(
                    monAn.TrangThai
                        ? "Đã bật hiển thị món ăn."
                        : "Đã tắt hiển thị món ăn.",
                    "success");
            }

            BindMonAn();
        }

        private void DeleteMonAn(int maMonAn)
        {
            using (var db = new TasteOfMekongDbContext())
            {
                var monAn = db.MonAns
                    .SingleOrDefault(x => x.MaMonAn == maMonAn);

                if (monAn == null)
                {
                    ShowMessage("Không tìm thấy món ăn cần xóa.", "warning");
                    return;
                }

                bool hasReferences =
                    db.CongThucs.Any(x => x.MaMonAn == maMonAn) ||
                    db.ChiTietNguyenLieus.Any(x => x.MaMonAn == maMonAn) ||
                    db.YeuThichs.Any(x => x.MaMonAn == maMonAn) ||
                    db.BinhLuans.Any(x => x.MaMonAn == maMonAn) ||
                    db.DanhGias.Any(x => x.MaMonAn == maMonAn);

                if (hasReferences)
                {
                    ShowMessage(
                        "Không thể xóa món ăn vì vẫn còn công thức, nguyên liệu, "
                        + "lượt thích, bình luận hoặc đánh giá liên quan. "
                        + "Hãy tắt hiển thị món ăn thay vì xóa.",
                        "warning");
                    return;
                }

                db.MonAns.Remove(monAn);

                try
                {
                    db.SaveChanges();
                    ShowMessage("Đã xóa món ăn.", "success");
                }
                catch (DbUpdateException)
                {
                    ShowMessage(
                        "Không thể xóa món ăn vì dữ liệu vẫn còn liên kết "
                        + "với các bảng khác.",
                        "warning");
                }
            }

            BindMonAn();
        }

        protected string ResolveImageUrl(object value)
        {
            string imagePath = Convert.ToString(value);

            if (string.IsNullOrWhiteSpace(imagePath))
            {
                return ResolveUrl("~/Images/MonAn/default.jpg");
            }

            imagePath = imagePath.Trim();

            if (imagePath.StartsWith("~/", StringComparison.Ordinal))
            {
                return ResolveUrl(imagePath);
            }

            if (imagePath.StartsWith("/", StringComparison.Ordinal))
            {
                return ResolveUrl("~" + imagePath);
            }

            return ResolveUrl("~/" + imagePath.TrimStart('/'));
        }

        private void ShowMessage(string message, string type)
        {
            litMessage.Text =
                "<div class='alert alert-"
                + System.Web.HttpUtility.HtmlAttributeEncode(type)
                + " alert-dismissible fade show'>"
                + Server.HtmlEncode(message)
                + "<button type='button' class='btn-close' "
                + "data-bs-dismiss='alert'></button></div>";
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
            string returnUrl = Request.RawUrl
                ?? ResolveUrl("~/Admin/QuanLyMonAn.aspx");

            Response.Redirect(
                ResolveUrl(
                    "~/User/DangNhap.aspx?returnUrl="
                    + HttpUtility.UrlEncode(returnUrl)),
                false);

            Context.ApplicationInstance.CompleteRequest();
        }

        private sealed class MonAnRow
        {
            public int MaMonAn { get; set; }

            public string TenMonAn { get; set; }

            public string HinhAnh { get; set; }

            public string TenDanhMuc { get; set; }

            public string TenDiaPhuong { get; set; }

            public string DoKho { get; set; }

            public int LuotThich { get; set; }

            public bool TrangThai { get; set; }
        }
    }
}