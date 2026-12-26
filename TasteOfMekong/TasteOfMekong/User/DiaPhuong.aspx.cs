using System;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TasteOfMekong.DAL;

namespace TasteOfMekong.User
{
    public partial class DiaPhuong : Page
    {
        protected TextBox txtSearch;
        protected Button btnSearch;
        protected Literal litResultCount;
        protected Panel pnlEmpty;
        protected Repeater rptLocations;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtSearch.Text = GetSearchText();
                LoadLocations();
            }
        }

        private void LoadLocations()
        {
            string search = GetSearchText();

            using (var db = new TasteOfMekongDbContext())
            {
                var query = db.DiaPhuongs.AsNoTracking().AsQueryable();
                if (!string.IsNullOrWhiteSpace(search))
                {
                    search = search.Trim();
                    query = query.Where(x => x.TenDiaPhuong.Contains(search)
                        || (x.MoTa != null && x.MoTa.Contains(search)));
                }

                var locations = query.OrderBy(x => x.TenDiaPhuong)
                    .Select(x => new LocationCard
                    {
                        MaDiaPhuong = x.MaDiaPhuong,
                        TenDiaPhuong = x.TenDiaPhuong,
                        MoTa = x.MoTa,
                        HinhAnh = x.HinhAnh,
                        SoLuongMonAn = x.MonAns.Count(m => m.TrangThai)
                    })
                    .ToList();

                rptLocations.DataSource = locations;
                rptLocations.DataBind();
                litResultCount.Text = locations.Count.ToString("N0");
                pnlEmpty.Visible = locations.Count == 0;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();
            Response.Redirect("DiaPhuong.aspx" + (string.IsNullOrWhiteSpace(search) ? string.Empty : "?q=" + HttpUtility.UrlEncode(search)));
        }

        private string GetSearchText()
        {
            string search = Request.QueryString["q"];
            return search == null ? string.Empty : search.Trim();
        }

        protected string GetLocationUrl(object id)
        {
            return ResolveUrl("~/User/MonAn.aspx?madp=" + HttpUtility.UrlEncode(Convert.ToString(id)));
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

        protected string GetDescription(object value)
        {
            string description = Convert.ToString(value);
            return Server.HtmlEncode(string.IsNullOrWhiteSpace(description) ? "Khám phá những món ăn đặc trưng của địa phương." : description);
        }

        private sealed class LocationCard
        {
            public int MaDiaPhuong { get; set; }
            public string TenDiaPhuong { get; set; }
            public string MoTa { get; set; }
            public string HinhAnh { get; set; }
            public int SoLuongMonAn { get; set; }
        }
    }
}