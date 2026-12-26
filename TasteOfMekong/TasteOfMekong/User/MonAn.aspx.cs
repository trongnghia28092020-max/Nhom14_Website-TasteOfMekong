using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TasteOfMekong.DAL;
using TasteOfMekong.Models;

namespace TasteOfMekong.User
{
    public partial class MonAn : System.Web.UI.Page
    {
        private const int PageSize = 9;

        protected TextBox txtSearch;
        protected DropDownList ddlCategory;
        protected DropDownList ddlLocation;
        protected DropDownList ddlSort;
        protected Button btnApplyFilter;
        protected Repeater rptRecipes;
        protected Panel pnlEmpty;
        protected Literal litResultCount;
        protected Literal litPagination;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadFilters();
                BindRecipes();
            }
        }

        private void LoadFilters()
        {
            using (var db = new TasteOfMekongDbContext())
            {
                ddlCategory.DataSource = db.DanhMucs.AsNoTracking().OrderBy(x => x.TenDanhMuc).ToList();
                ddlCategory.DataTextField = "TenDanhMuc";
                ddlCategory.DataValueField = "MaDanhMuc";
                ddlCategory.DataBind();
                ddlCategory.Items.Insert(0, new ListItem("Tất cả danh mục", ""));

                ddlLocation.DataSource = db.DiaPhuongs.AsNoTracking().OrderBy(x => x.TenDiaPhuong).ToList();
                ddlLocation.DataTextField = "TenDiaPhuong";
                ddlLocation.DataValueField = "MaDiaPhuong";
                ddlLocation.DataBind();
                ddlLocation.Items.Insert(0, new ListItem("Tất cả địa phương", ""));
            }

            SetSelectedValue(ddlCategory, Request.QueryString["madm"]);
            SetSelectedValue(ddlLocation, Request.QueryString["madp"]);
            txtSearch.Text = GetQueryValue("q");
            SetSelectedValue(ddlSort, GetQueryValue("sort"), "newest");
        }

        private void BindRecipes()
        {
            int categoryId;
            int locationId;
            int page = GetPageNumber();
            string search = GetQueryValue("q");
            string sort = GetQueryValue("sort");

            using (var db = new TasteOfMekongDbContext())
            {
                var query = db.MonAns.AsNoTracking()
                    .Where(x => x.TrangThai)
                    .AsQueryable();

                if (int.TryParse(GetQueryValue("madm"), out categoryId))
                    query = query.Where(x => x.MaDanhMuc == categoryId);

                if (int.TryParse(GetQueryValue("madp"), out locationId))
                    query = query.Where(x => x.MaDiaPhuong == locationId);

                if (!string.IsNullOrWhiteSpace(search))
                {
                    search = search.Trim();
                    query = query.Where(x => x.TenMonAn.Contains(search)
                        || x.ChiTietNguyenLieus.Any(ct => ct.NguyenLieu.TenNguyenLieu.Contains(search)));
                }

                switch (sort)
                {
                    case "likes":
                        query = query.OrderByDescending(x => x.YeuThichs.Count()).ThenByDescending(x => x.NgayDang);
                        break;
                    case "rating":
                        query = query.OrderByDescending(x => x.DanhGias.Select(d => (double?)d.SoSao).Average() ?? 0)
                            .ThenByDescending(x => x.NgayDang);
                        break;
                    default:
                        query = query.OrderByDescending(x => x.NgayDang);
                        break;
                }

                int total = query.Count();
                int totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
                page = Math.Min(page, totalPages);

                var recipes = query.Skip((page - 1) * PageSize).Take(PageSize)
                    .Select(x => new RecipeCard
                    {
                        MaMonAn = x.MaMonAn,
                        TenMonAn = x.TenMonAn,
                        HinhAnh = x.HinhAnh,
                        ThoiGianNau = x.ThoiGianNau,
                        DoKho = x.DoKho,
                        TenDiaPhuong = x.DiaPhuong.TenDiaPhuong,
                        LuotThich = x.YeuThichs.Count(),
                        DiemDanhGia = x.DanhGias.Select(d => (double?)d.SoSao).Average() ?? 0
                    }).ToList();

                rptRecipes.DataSource = recipes;
                rptRecipes.DataBind();
                pnlEmpty.Visible = total == 0;
                litResultCount.Text = total.ToString("N0");
                litPagination.Text = BuildPagination(page, totalPages);
            }
        }

        protected void btnApplyFilter_Click(object sender, EventArgs e)
        {
            var parameters = new List<string>();
            AddParameter(parameters, "madm", ddlCategory.SelectedValue);
            AddParameter(parameters, "madp", ddlLocation.SelectedValue);
            AddParameter(parameters, "q", txtSearch.Text.Trim());
            AddParameter(parameters, "sort", ddlSort.SelectedValue == "newest" ? string.Empty : ddlSort.SelectedValue);
            Response.Redirect("MonAn.aspx" + (parameters.Count == 0 ? string.Empty : "?" + string.Join("&", parameters)));
        }

        private string BuildPagination(int page, int totalPages)
        {
            if (totalPages <= 1) return string.Empty;

            var html = new System.Text.StringBuilder("<nav class=\"mt-5\" aria-label=\"Phân trang món ăn\"><ul class=\"pagination justify-content-center gap-1\">");
            html.AppendFormat("<li class=\"page-item{0}\"><a class=\"page-link rounded-pill\" href=\"{1}\" aria-label=\"Trang trước\">&laquo;</a></li>", page == 1 ? " disabled" : string.Empty, BuildPageUrl(Math.Max(1, page - 1)));
            for (int number = 1; number <= totalPages; number++)
                html.AppendFormat("<li class=\"page-item{0}\"><a class=\"page-link rounded-pill\" href=\"{1}\">{2}</a></li>", number == page ? " active" : string.Empty, BuildPageUrl(number), number);
            html.AppendFormat("<li class=\"page-item{0}\"><a class=\"page-link rounded-pill\" href=\"{1}\" aria-label=\"Trang sau\">&raquo;</a></li>", page == totalPages ? " disabled" : string.Empty, BuildPageUrl(Math.Min(totalPages, page + 1)));
            html.Append("</ul></nav>");
            return html.ToString();
        }

        private string BuildPageUrl(int page)
        {
            var parameters = new List<string>();
            AddParameter(parameters, "madm", GetQueryValue("madm"));
            AddParameter(parameters, "madp", GetQueryValue("madp"));
            AddParameter(parameters, "q", GetQueryValue("q"));
            AddParameter(parameters, "sort", GetQueryValue("sort"));
            AddParameter(parameters, "page", page.ToString());
            return ResolveUrl("~/User/MonAn.aspx?" + string.Join("&", parameters));
        }

        private static void AddParameter(ICollection<string> parameters, string name, string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
                parameters.Add(name + "=" + HttpUtility.UrlEncode(value));
        }

        private string GetQueryValue(string key)
        {
            string value = Request.QueryString[key];
            if (key == "q" && string.IsNullOrWhiteSpace(value)) value = Request.QueryString["search"];
            return value == null ? string.Empty : value.Trim();
        }

        private int GetPageNumber()
        {
            int page;
            return int.TryParse(GetQueryValue("page"), out page) && page > 0 ? page : 1;
        }

        private static void SetSelectedValue(DropDownList list, string value, string fallback = "")
        {
            if (string.IsNullOrWhiteSpace(value) || list.Items.FindByValue(value) == null) value = fallback;
            if (list.Items.FindByValue(value) != null) list.SelectedValue = value;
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
            string image = (Convert.ToString(value) ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(image))
                return ResolveUrl("~/Images/MonAn/cakhotu.jpg");

            if (image.StartsWith("~/", StringComparison.Ordinal) || image.StartsWith("/", StringComparison.Ordinal))
                return ResolveUrl(image);

            return ResolveUrl("~/" + image.TrimStart('/'));
        }

        protected string GetCookingTime(object value)
        {
            int minutes;
            return int.TryParse(Convert.ToString(value), out minutes) && minutes > 0 ? minutes + " phút" : "Chưa cập nhật";
        }

        protected string GetRatingText(object value)
        {
            double rating;
            return double.TryParse(Convert.ToString(value), out rating) && rating > 0 ? rating.ToString("0.0") : "Mới";
        }

        private sealed class RecipeCard
        {
            public int MaMonAn { get; set; }
            public string TenMonAn { get; set; }
            public string HinhAnh { get; set; }
            public int? ThoiGianNau { get; set; }
            public string DoKho { get; set; }
            public string TenDiaPhuong { get; set; }
            public int LuotThich { get; set; }
            public double DiemDanhGia { get; set; }
        }
    }
}