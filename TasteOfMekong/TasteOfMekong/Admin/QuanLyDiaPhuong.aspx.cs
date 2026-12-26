using System;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TasteOfMekong.DAL;
using TasteOfMekong.Models;

namespace TasteOfMekong.Admin
{
    public partial class QuanLyDiaPhuong : Page
    {
        private static readonly string[] AllowedImageExtensions =
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".gif",
            ".webp"
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsAdmin())
            {
                RedirectToLogin();
                return;
            }

            Page.Form.Enctype = "multipart/form-data";

            if (!IsPostBack)
            {
                LoadData();
            }
        }

        private void LoadData()
        {
            using (var db = new TasteOfMekongDbContext())
            {
                var locations = db.DiaPhuongs
                    .AsNoTracking()
                    .OrderBy(x => x.TenDiaPhuong)
                    .Select(x => new
                    {
                        x.MaDiaPhuong,
                        x.TenDiaPhuong,
                        x.MoTa,
                        x.HinhAnh,
                        SoLuongMonAn = x.MonAns.Count()
                    })
                    .ToList();

                rptLocations.DataSource = locations;
                rptLocations.DataBind();
                pnlEmpty.Visible = locations.Count == 0;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string tenDiaPhuong = txtTenDiaPhuong.Text.Trim();
            string moTa = txtMoTa.Text.Trim();
            int maDiaPhuong;

            if (!int.TryParse(hfMaDiaPhuong.Value, out maDiaPhuong))
            {
                maDiaPhuong = 0;
            }

            using (var db = new TasteOfMekongDbContext())
            {
                DiaPhuong location;

                if (maDiaPhuong == 0)
                {
                    location = new DiaPhuong
                    {
                        TenDiaPhuong = tenDiaPhuong,
                        MoTa = moTa
                    };

                    db.DiaPhuongs.Add(location);
                }
                else
                {
                    location = db.DiaPhuongs
                        .SingleOrDefault(x => x.MaDiaPhuong == maDiaPhuong);

                    if (location == null)
                    {
                        ShowMessage(
                            "Không tìm thấy địa phương cần cập nhật.",
                            "warning");

                        return;
                    }

                    location.TenDiaPhuong = tenDiaPhuong;
                    location.MoTa = moTa;
                }

                if (fuHinhAnh.HasFile)
                {
                    string imagePath = SaveImage(fuHinhAnh);

                    if (imagePath == null)
                    {
                        return;
                    }

                    location.HinhAnh = imagePath;
                }

                try
                {
                    db.SaveChanges();

                    ShowMessage(
                        maDiaPhuong == 0
                            ? "Đã thêm địa phương mới."
                            : "Đã cập nhật địa phương.",
                        "success");
                }
                catch (DbUpdateException)
                {
                    ShowMessage(
                        "Không thể lưu địa phương. Vui lòng kiểm tra lại dữ liệu.",
                        "danger");

                    return;
                }
            }

            ResetForm();
            LoadData();
        }

        protected void rptLocations_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            int maDiaPhuong;

            if (!int.TryParse(
                    Convert.ToString(e.CommandArgument),
                    out maDiaPhuong) ||
                maDiaPhuong <= 0)
            {
                ShowMessage("Mã địa phương không hợp lệ.", "danger");
                return;
            }

            if (e.CommandName == "Edit")
            {
                LoadLocationForEdit(maDiaPhuong);
            }
            else if (e.CommandName == "Delete")
            {
                DeleteLocation(maDiaPhuong);
            }
        }

        private void LoadLocationForEdit(int maDiaPhuong)
        {
            using (var db = new TasteOfMekongDbContext())
            {
                var location = db.DiaPhuongs
                    .AsNoTracking()
                    .SingleOrDefault(x => x.MaDiaPhuong == maDiaPhuong);

                if (location == null)
                {
                    ShowMessage(
                        "Không tìm thấy địa phương cần sửa.",
                        "warning");

                    return;
                }

                hfMaDiaPhuong.Value = location.MaDiaPhuong.ToString();
                txtTenDiaPhuong.Text = location.TenDiaPhuong;
                txtMoTa.Text = location.MoTa;
                litFormTitle.Text = "Cập nhật địa phương";
                btnCancel.Visible = true;

                if (HasImage(location.HinhAnh))
                {
                    imgCurrent.ImageUrl = ResolveImageUrl(location.HinhAnh);
                    imgCurrent.Visible = true;
                }
                else
                {
                    imgCurrent.ImageUrl = string.Empty;
                    imgCurrent.Visible = false;
                }
            }
        }

        private void DeleteLocation(int maDiaPhuong)
        {
            using (var db = new TasteOfMekongDbContext())
            {
                var location = db.DiaPhuongs
                    .SingleOrDefault(x => x.MaDiaPhuong == maDiaPhuong);

                if (location == null)
                {
                    ShowMessage(
                        "Không tìm thấy địa phương cần xóa.",
                        "warning");

                    return;
                }

                int monAnCount = db.MonAns
                    .Count(x => x.MaDiaPhuong == maDiaPhuong);

                if (monAnCount > 0)
                {
                    ShowMessage(
                        "Không thể xóa địa phương này vì đang có "
                        + monAnCount
                        + " món ăn tham chiếu. "
                        + "Hãy chuyển các món ăn sang địa phương khác trước khi xóa.",
                        "warning");

                    return;
                }

                try
                {
                    db.DiaPhuongs.Remove(location);
                    db.SaveChanges();

                    if (hfMaDiaPhuong.Value == maDiaPhuong.ToString())
                    {
                        ResetForm();
                    }

                    ShowMessage("Đã xóa địa phương.", "success");
                    LoadData();
                }
                catch (DbUpdateException)
                {
                    ShowMessage(
                        "Không thể xóa địa phương vì dữ liệu vẫn đang được tham chiếu.",
                        "danger");
                }
            }
        }

        private string SaveImage(FileUpload upload)
        {
            string extension = Path.GetExtension(upload.FileName);

            if (string.IsNullOrWhiteSpace(extension) ||
                !AllowedImageExtensions.Contains(
                    extension,
                    StringComparer.OrdinalIgnoreCase))
            {
                ShowMessage(
                    "Ảnh phải có định dạng JPG, JPEG, PNG, GIF hoặc WEBP.",
                    "danger");

                return null;
            }

            if (upload.PostedFile.ContentLength <= 0)
            {
                ShowMessage("Tệp ảnh không hợp lệ.", "danger");
                return null;
            }

            const int maxFileSize = 5 * 1024 * 1024;

            if (upload.PostedFile.ContentLength > maxFileSize)
            {
                ShowMessage("Dung lượng ảnh không được vượt quá 5 MB.", "danger");
                return null;
            }

            string folderPath = Server.MapPath("~/Images/DiaPhuong/");

            if (folderPath == null)
            {
                ShowMessage(
                    "Không xác định được thư mục lưu hình ảnh.",
                    "danger");

                return null;
            }

            Directory.CreateDirectory(folderPath);

            string fileName =
                Guid.NewGuid().ToString("N")
                + extension.ToLowerInvariant();

            string fullPath = Path.Combine(folderPath, fileName);
            upload.SaveAs(fullPath);

            return "~/Images/DiaPhuong/" + fileName;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            hfMaDiaPhuong.Value = "0";
            txtTenDiaPhuong.Text = string.Empty;
            txtMoTa.Text = string.Empty;
            fuHinhAnh.Attributes.Clear();
            imgCurrent.ImageUrl = string.Empty;
            imgCurrent.Visible = false;
            litFormTitle.Text = "Thêm địa phương mới";
            btnCancel.Visible = false;
        }

        protected string Encode(object value)
        {
            return Server.HtmlEncode(Convert.ToString(value));
        }

        protected bool HasImage(object value)
        {
            return !string.IsNullOrWhiteSpace(Convert.ToString(value));
        }

        protected string ResolveImageUrl(object value)
        {
            string imagePath = Convert.ToString(value);

            if (!HasImage(imagePath))
            {
                return string.Empty;
            }

            return ResolveUrl(imagePath);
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
                Request.RawUrl ?? ResolveUrl("~/Admin/QuanLyDiaPhuong.aspx");

            Response.Redirect(
                ResolveUrl(
                    "~/User/DangNhap.aspx?returnUrl="
                    + HttpUtility.UrlEncode(returnUrl)),
                false);

            Context.ApplicationInstance.CompleteRequest();
        }
    }
}