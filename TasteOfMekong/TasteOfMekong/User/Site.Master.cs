using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TasteOfMekong.Models;
namespace TasteOfMekong.User
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected Panel pnlGuest;
        protected Panel pnlLoggedIn;
        protected Literal litUserName;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindAuthBar();
            }
        }

        private void BindAuthBar()
        {
            string displayName;
            bool isLoggedIn = TryGetCurrentUser(out displayName);

            if (pnlGuest != null) pnlGuest.Visible = !isLoggedIn;
            if (pnlLoggedIn != null) pnlLoggedIn.Visible = isLoggedIn;
            if (litUserName != null) litUserName.Text = Server.HtmlEncode(displayName);
        }

        private bool TryGetCurrentUser(out string displayName)
        {
            displayName = "Tài khoản";

            object accountObj = Session["TaiKhoan"] ?? Session["User"];
            if (accountObj is TaiKhoan tk && tk.MaTaiKhoan > 0)
            {
                displayName = !string.IsNullOrWhiteSpace(tk.HoTen)
                    ? tk.HoTen
                    : (!string.IsNullOrWhiteSpace(tk.Email) ? tk.Email : "Tài khoản");
                return true;
            }

            object idObj = Session["MaTaiKhoan"] ?? Session["TaiKhoanId"] ?? Session["UserId"];
            int userId;
            if (idObj != null && int.TryParse(Convert.ToString(idObj), out userId) && userId > 0)
            {
                object nameObj = Session["HoTen"] ?? Session["TenDangNhap"] ?? Session["UserName"];
                if (nameObj != null && !string.IsNullOrWhiteSpace(Convert.ToString(nameObj)))
                {
                    displayName = Convert.ToString(nameObj).Trim();
                }
                return true;
            }

            return false;
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Remove("TaiKhoan");
            Session.Remove("User");
            Session.Remove("MaTaiKhoan");
            Session.Remove("TaiKhoanId");
            Session.Remove("UserId");
            Session.Remove("HoTen");
            Session.Remove("TenDangNhap");
            Session.Remove("UserName");

            Response.Redirect(ResolveUrl("~/User/TrangChu.aspx"), false);
        }
    }
}