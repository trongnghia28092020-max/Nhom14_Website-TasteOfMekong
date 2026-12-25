using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TasteOfMekong.Admin
{
    public partial class AdminMaster : MasterPage
    {
        protected LinkButton btnLogout;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsAdmin())
            {
                RedirectToLogin();
                return;
            }
        }

        protected string GetAdminName()
        {
            string name = Convert.ToString(Session["HoTen"]);
            return string.IsNullOrWhiteSpace(name) ? "Quản trị viên" : name.Trim();
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect(ResolveUrl("~/User/DangNhap.aspx"), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private bool IsAdmin()
        {
            return string.Equals(Convert.ToString(Session["VaiTro"]), "Admin", StringComparison.Ordinal);
        }

        private void RedirectToLogin()
        {
            string returnUrl = Request.RawUrl ?? ResolveUrl("~/Admin/Dashboard.aspx");
            Response.Redirect(ResolveUrl("~/User/DangNhap.aspx?returnUrl=" + HttpUtility.UrlEncode(returnUrl)), false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}