using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TasteOfMekong.DAL;
using TasteOfMekong.Models;

namespace TasteOfMekong.Admin
{
    public partial class ThemMonAn : Page
    {
        private const int MaxImageSize = 5 * 1024 * 1024;

        private List<IngredientInput> Ingredients
        {
            get
            {
                var items = ViewState["Ingredients"] as List<IngredientInput>;
                if (items == null)
                {
                    items = new List<IngredientInput>();
                    ViewState["Ingredients"] = items;
                }

                return items;
            }
            set
            {
                ViewState["Ingredients"] = value;
            }
        }

        private List<StepInput> Steps
        {
            get
            {
                var items = ViewState["Steps"] as List<StepInput>;
                if (items == null)
                {
                    items = new List<StepInput>();
                    ViewState["Steps"] = items;
                }

                return items;
            }
            set
            {
                ViewState["Steps"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsAdmin())
            {
                RedirectToLogin();
                return;
            }

            if (!IsPostBack)
            {
                LoadDropdowns();

                int maMonAn;
                if (int.TryParse(Request.QueryString["id"], out maMonAn) &&
                    maMonAn > 0)
                {
                    LoadMonAn(maMonAn);
                }
                else
                {
                    txtBuocSo.Text = "1";
                }
            }
        }

        private void LoadDropdowns()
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
                ddlDanhMuc.Items.Insert(0, new ListItem("-- Chọn danh mục --", ""));

                ddlDiaPhuong.DataSource = db.DiaPhuongs
                    .AsNoTracking()
                    .OrderBy(x => x.TenDiaPhuong)
                    .ToList();

                ddlDiaPhuong.DataTextField = "TenDiaPhuong";
                ddlDiaPhuong.DataValueField = "MaDiaPhuong";
                ddlDiaPhuong.DataBind();
                ddlDiaPhuong.Items.Insert(0, new ListItem("-- Chọn địa phương --", ""));

                ddlNguyenLieu.DataSource = db.NguyenLieus
                    .AsNoTracking()
                    .OrderBy(x => x.TenNguyenLieu)
                    .ToList();

                ddlNguyenLieu.DataTextField = "TenNguyenLieu";
                ddlNguyenLieu.DataValueField = "MaNguyenLieu";
                ddlNguyenLieu.DataBind();
                ddlNguyenLieu.Items.Insert(0, new ListItem("-- Chọn nguyên liệu --", ""));
            }
        }

        private void LoadMonAn(int maMonAn)
        {
            using (var db = new TasteOfMekongDbContext())
            {
                var monAn = db.MonAns
                    .AsNoTracking()
                    .SingleOrDefault(x => x.MaMonAn == maMonAn);

                if (monAn == null)
                {
                    ShowMessage("Không tìm thấy món ăn cần chỉnh sửa.", "warning");
                    return;
                }

                hfMaMonAn.Value = monAn.MaMonAn.ToString();
                txtTenMonAn.Text = monAn.TenMonAn;
                txtMoTa.Text = monAn.MoTa;
                txtThoiGianNau.Text = monAn.ThoiGianNau.HasValue
                    ? monAn.ThoiGianNau.Value.ToString()
                    : string.Empty;
                ddlDoKho.SelectedValue = monAn.DoKho ?? "Dễ";
                ddlDanhMuc.SelectedValue = monAn.MaDanhMuc.ToString();
                ddlDiaPhuong.SelectedValue = monAn.MaDiaPhuong.ToString();
                chkTrangThai.Checked = monAn.TrangThai;
                hfCurrentImage.Value = monAn.HinhAnh;

                litHeading.Text = "Chỉnh sửa món ăn";
                litPageTitle.Text = "Chỉnh sửa món ăn";

                Ingredients = db.ChiTietNguyenLieus
                    .Where(x => x.MaMonAn == maMonAn)
                    .OrderBy(x => x.MaChiTiet)
                    .Select(x => new IngredientInput
                    {
                        MaNguyenLieu = x.MaNguyenLieu,
                        TenNguyenLieu = x.NguyenLieu.TenNguyenLieu,
                        SoLuong = x.SoLuong,
                        DonVi = x.NguyenLieu.DonViTinh
                    })
                    .ToList();

                Steps = db.CongThucs
                    .Where(x => x.MaMonAn == maMonAn)
                    .OrderBy(x => x.BuocSo)
                    .Select(x => new StepInput
                    {
                        BuocSo = x.BuocSo,
                        TieuDe = x.TieuDeBuoc,
                        NoiDung = x.MoTaBuoc
                    })
                    .ToList();

                BindChildTables();
            }
        }

        protected void btnAddNguyenLieu_Click(object sender, EventArgs e)
        {
            int maNguyenLieu;
            decimal soLuong;

            if (!int.TryParse(ddlNguyenLieu.SelectedValue, out maNguyenLieu))
            {
                ShowMessage("Vui lòng chọn nguyên liệu.", "warning");
                return;
            }

            if (!decimal.TryParse(txtSoLuong.Text.Trim(), out soLuong) ||
                soLuong <= 0)
            {
                ShowMessage("Số lượng nguyên liệu không hợp lệ.", "warning");
                return;
            }

            var items = Ingredients;

            if (items.Any(x => x.MaNguyenLieu == maNguyenLieu))
            {
                ShowMessage("Nguyên liệu này đã được thêm.", "warning");
                return;
            }

            items.Add(new IngredientInput
            {
                MaNguyenLieu = maNguyenLieu,
                TenNguyenLieu = ddlNguyenLieu.SelectedItem.Text,
                SoLuong = soLuong,
                DonVi = string.IsNullOrWhiteSpace(txtDonVi.Text)
                    ? string.Empty
                    : txtDonVi.Text.Trim()
            });

            Ingredients = items;
            txtSoLuong.Text = string.Empty;
            txtDonVi.Text = string.Empty;
            BindChildTables();
        }

        protected void gvNguyenLieu_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (e.CommandName != "RemoveIngredient")
            {
                return;
            }

            int index;
            if (int.TryParse(Convert.ToString(e.CommandArgument), out index))
            {
                var items = Ingredients;

                if (index >= 0 && index < items.Count)
                {
                    items.RemoveAt(index);
                    Ingredients = items;
                    BindChildTables();
                }
            }
        }

        protected void btnAddCongThuc_Click(object sender, EventArgs e)
        {
            int buocSo;

            if (!int.TryParse(txtBuocSo.Text.Trim(), out buocSo) ||
                buocSo <= 0)
            {
                ShowMessage("Số bước không hợp lệ.", "warning");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMoTaBuoc.Text))
            {
                ShowMessage("Vui lòng nhập nội dung bước thực hiện.", "warning");
                return;
            }

            var items = Steps;

            if (items.Any(x => x.BuocSo == buocSo))
            {
                ShowMessage("Số bước này đã tồn tại.", "warning");
                return;
            }

            items.Add(new StepInput
            {
                BuocSo = buocSo,
                TieuDe = txtTieuDeBuoc.Text.Trim(),
                NoiDung = txtMoTaBuoc.Text.Trim()
            });

            Steps = items
                .OrderBy(x => x.BuocSo)
                .ToList();

            txtBuocSo.Text = (buocSo + 1).ToString();
            txtTieuDeBuoc.Text = string.Empty;
            txtMoTaBuoc.Text = string.Empty;
            BindChildTables();
        }

        protected void gvCongThuc_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (e.CommandName != "RemoveStep")
            {
                return;
            }

            int index;
            if (int.TryParse(Convert.ToString(e.CommandArgument), out index))
            {
                var items = Steps;

                if (index >= 0 && index < items.Count)
                {
                    items.RemoveAt(index);
                    Steps = items;
                    BindChildTables();
                }
            }
        }

        private void BindChildTables()
        {
            gvNguyenLieu.DataSource = Ingredients;
            gvNguyenLieu.DataBind();

            gvCongThuc.DataSource = Steps;
            gvCongThuc.DataBind();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string tenMonAn = txtTenMonAn.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenMonAn))
            {
                ShowMessage("Vui lòng nhập tên món ăn.", "danger");
                return;
            }

            int maDanhMuc;
            if (!int.TryParse(ddlDanhMuc.SelectedValue, out maDanhMuc))
            {
                ShowMessage("Vui lòng chọn danh mục.", "danger");
                return;
            }

            int maDiaPhuong;
            if (!int.TryParse(ddlDiaPhuong.SelectedValue, out maDiaPhuong))
            {
                ShowMessage("Vui lòng chọn địa phương.", "danger");
                return;
            }

            int? thoiGianNau = null;
            int parsedThoiGian;

            if (!string.IsNullOrWhiteSpace(txtThoiGianNau.Text))
            {
                if (!int.TryParse(txtThoiGianNau.Text, out parsedThoiGian) ||
                    parsedThoiGian < 0)
                {
                    ShowMessage("Thời gian nấu không hợp lệ.", "danger");
                    return;
                }

                thoiGianNau = parsedThoiGian;
            }

            string imagePath;
            if (!TryGetImagePath(out imagePath))
            {
                return;
            }

            int currentId;
            int.TryParse(hfMaMonAn.Value, out currentId);

            try
            {
                using (var db = new TasteOfMekongDbContext())
                using (var transaction = db.Database.BeginTransaction())
                {
                    MonAn monAn;

                    if (currentId > 0)
                    {
                        monAn = db.MonAns
                            .SingleOrDefault(x => x.MaMonAn == currentId);

                        if (monAn == null)
                        {
                            ShowMessage("Không tìm thấy món ăn cần cập nhật.", "danger");
                            return;
                        }
                    }
                    else
                    {
                        monAn = new MonAn
                        {
                            NgayDang = DateTime.Now
                        };

                        db.MonAns.Add(monAn);
                    }

                    monAn.TenMonAn = tenMonAn;
                    monAn.MoTa = txtMoTa.Text.Trim();
                    monAn.MaDanhMuc = maDanhMuc;
                    monAn.MaDiaPhuong = maDiaPhuong;
                    monAn.ThoiGianNau = thoiGianNau;
                    monAn.DoKho = ddlDoKho.SelectedValue;
                    monAn.TrangThai = chkTrangThai.Checked;

                    if (!string.IsNullOrWhiteSpace(imagePath))
                    {
                        monAn.HinhAnh = imagePath;
                    }

                    db.SaveChanges();

                    if (currentId > 0)
                    {
                        var oldIngredients = db.ChiTietNguyenLieus
                            .Where(x => x.MaMonAn == monAn.MaMonAn)
                            .ToList();

                        db.ChiTietNguyenLieus.RemoveRange(oldIngredients);

                        var oldSteps = db.CongThucs
                            .Where(x => x.MaMonAn == monAn.MaMonAn)
                            .ToList();

                        db.CongThucs.RemoveRange(oldSteps);
                        db.SaveChanges();
                    }

                    foreach (var ingredient in Ingredients)
                    {
                        db.ChiTietNguyenLieus.Add(new ChiTietNguyenLieu
                        {
                            MaMonAn = monAn.MaMonAn,
                            MaNguyenLieu = ingredient.MaNguyenLieu,
                            SoLuong = ingredient.SoLuong
                        });
                    }

                    foreach (var step in Steps)
                    {
                        db.CongThucs.Add(new CongThuc
                        {
                            MaMonAn = monAn.MaMonAn,
                            BuocSo = step.BuocSo,
                            TieuDeBuoc = step.TieuDe,
                            MoTaBuoc = step.NoiDung
                        });
                    }

                    db.SaveChanges();
                    transaction.Commit();
                }

                Response.Redirect(
                    ResolveUrl("~/Admin/QuanLyMonAn.aspx"),
                    false);

                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception)
            {
                ShowMessage(
                    "Không thể lưu món ăn. Vui lòng kiểm tra dữ liệu "
                    + "và cấu hình cơ sở dữ liệu.",
                    "danger");
            }
        }

        private bool TryGetImagePath(out string imagePath)
        {
            imagePath = string.Empty;

            if (!fuHinhAnh.HasFile)
            {
                return true;
            }

            if (fuHinhAnh.PostedFile.ContentLength > MaxImageSize)
            {
                ShowMessage("Dung lượng ảnh không được vượt quá 5 MB.", "danger");
                return false;
            }

            string extension = Path.GetExtension(fuHinhAnh.FileName);

            if (string.IsNullOrWhiteSpace(extension))
            {
                ShowMessage("Tệp ảnh không hợp lệ.", "danger");
                return false;
            }

            extension = extension.ToLowerInvariant();

            string[] allowedExtensions =
            {
                ".jpg",
                ".jpeg",
                ".png",
                ".webp"
            };

            if (!allowedExtensions.Contains(extension))
            {
                ShowMessage(
                    "Chỉ chấp nhận tệp JPG, PNG hoặc WEBP.",
                    "danger");
                return false;
            }

            string folder = Server.MapPath("~/Images/MonAn/");

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string fileName = Guid.NewGuid().ToString("N") + extension;
            string physicalPath = Path.Combine(folder, fileName);

            fuHinhAnh.SaveAs(physicalPath);
            imagePath = "~/Images/MonAn/" + fileName;

            return true;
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
                ?? ResolveUrl("~/Admin/ThemMonAn.aspx");

            Response.Redirect(
                ResolveUrl(
                    "~/User/DangNhap.aspx?returnUrl="
                    + HttpUtility.UrlEncode(returnUrl)),
                false);

            Context.ApplicationInstance.CompleteRequest();
        }

        [Serializable]
        private sealed class IngredientInput
        {
            public int MaNguyenLieu { get; set; }

            public string TenNguyenLieu { get; set; }

            public decimal SoLuong { get; set; }

            public string DonVi { get; set; }
        }

        [Serializable]
        private sealed class StepInput
        {
            public int BuocSo { get; set; }

            public string TieuDe { get; set; }

            public string NoiDung { get; set; }
        }
    }
}