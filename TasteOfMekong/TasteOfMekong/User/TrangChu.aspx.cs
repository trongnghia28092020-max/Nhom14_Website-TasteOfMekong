using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TasteOfMekong.DAL;

namespace TasteOfMekong
{
    public partial class TrangChu : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindMonMoi();
                BindMonYeuThich();
            }
        }

        private void BindMonMoi()
        {
            using (var db = new TasteOfMekongDbContext())
            {
                var data = db.MonAns
                    .Where(m => m.TrangThai)
                    .OrderByDescending(m => m.NgayDang)
                    .ThenByDescending(m => m.MaMonAn)
                    .Take(8)
                    .Select(m => new
                    {
                        m.MaMonAn,
                        m.TenMonAn,
                        m.MoTa,
                        m.HinhAnh,
                        ThoiGianNau = m.ThoiGianNau ?? 0,
                        TenDiaPhuong = m.DiaPhuong != null ? m.DiaPhuong.TenDiaPhuong : "Miền Tây",
                        TenDanhMuc = m.DanhMuc != null ? m.DanhMuc.TenDanhMuc : "Đặc sản"
                    })
                    .ToList();

                rptMonMoi.DataSource = data;
                rptMonMoi.DataBind();
            }
        }

        private void BindMonYeuThich()
        {
            using (var db = new TasteOfMekongDbContext())
            {
                var data = db.MonAns
                    .Where(m => m.TrangThai)
                    .Select(m => new
                    {
                        m.MaMonAn,
                        m.TenMonAn,
                        m.MoTa,
                        m.HinhAnh,
                        ThoiGianNau = m.ThoiGianNau ?? 0,
                        TenDiaPhuong = m.DiaPhuong != null ? m.DiaPhuong.TenDiaPhuong : "Miền Tây",
                        LuotThich = m.YeuThichs.Count(),
                        DiemDanhGia = m.DanhGias.Any() ? m.DanhGias.Average(d => (double)d.SoSao) : 0.0
                    })
                    .OrderByDescending(x => x.LuotThich)
                    .ThenByDescending(x => x.DiemDanhGia)
                    .ThenByDescending(x => x.MaMonAn)
                    .Take(8)
                    .ToList()
                    .Select(x => new
                    {
                        x.MaMonAn,
                        x.TenMonAn,
                        x.MoTa,
                        x.HinhAnh,
                        x.ThoiGianNau,
                        x.TenDiaPhuong,
                        x.LuotThich,
                        DiemDanhGia = x.DiemDanhGia > 0 ? x.DiemDanhGia.ToString("0.0") : "Mới"
                    })
                    .ToList();

                rptMonYeuThich.DataSource = data;
                rptMonYeuThich.DataBind();
            }
        }
        protected void btnTimKiemNhanh_Click(object sender, EventArgs e)
        {
            string keyword = (txtTimKiemNhanh.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                Response.Redirect("~/User/MonAn.aspx", false);
                return;
            }

            Response.Redirect("~/User/MonAn.aspx?q=" + HttpUtility.UrlEncode(keyword), false);
        }

        protected string ResolveImageUrl(object hinhAnhObj)
        {
            string hinhAnh = hinhAnhObj as string;
            if (string.IsNullOrWhiteSpace(hinhAnh))
            {
                return ResolveUrl("~/Images/MonAn/cakhotu.jpg");
            }

            if (hinhAnh.StartsWith("~/", StringComparison.Ordinal) || hinhAnh.StartsWith("/", StringComparison.Ordinal))
            {
                return ResolveUrl(hinhAnh);
            }

            return ResolveUrl("~/" + hinhAnh.TrimStart('/'));
        }
    }
}