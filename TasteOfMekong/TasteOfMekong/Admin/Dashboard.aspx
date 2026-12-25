<%@ Page Title="Tổng quan" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="TasteOfMekong.Admin.Dashboard" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">Tổng quan - TasteOfMekong Admin</asp:Content>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <style>
        .dashboard-heading { color: var(--admin-text); font-size: 1.55rem; font-weight: 800; }
        .dashboard-subtitle { color: var(--admin-muted); font-size: .88rem; }
        .kpi-card { background: var(--admin-card); border: 1px solid var(--admin-border); border-radius: 12px; height: 100%; padding: 20px; }
        .kpi-icon { align-items: center; border-radius: 10px; display: flex; font-size: 1.25rem; height: 44px; justify-content: center; width: 44px; }
        .kpi-icon.teal { background: #CCFBF1; color: var(--admin-primary); }
        .kpi-icon.blue { background: #DBEAFE; color: #2563EB; }
        .kpi-icon.amber { background: #FEF3C7; color: var(--admin-amber); }
        .kpi-icon.green { background: #DCFCE7; color: var(--admin-emerald); }
        .kpi-label { color: var(--admin-muted); font-size: .8rem; font-weight: 600; }
        .kpi-value { color: var(--admin-text); font-size: 1.65rem; font-weight: 800; }
        .dashboard-card { background: var(--admin-card); border: 1px solid var(--admin-border); border-radius: 12px; }
        .dashboard-card-header { align-items: center; border-bottom: 1px solid var(--admin-border); display: flex; justify-content: space-between; padding: 17px 20px; }
        .dashboard-card-title { color: var(--admin-text); font-size: 1rem; font-weight: 700; margin: 0; }
        .dashboard-table th { color: var(--admin-muted); font-size: .73rem; font-weight: 700; letter-spacing: .3px; text-transform: uppercase; }
        .dashboard-table td { color: var(--admin-text); font-size: .84rem; vertical-align: middle; }
        .dashboard-table tbody tr:last-child td { border-bottom: 0; }
        .dashboard-table .secondary { color: var(--admin-muted); font-size: .76rem; }
        .pending-badge { background: #FEF3C7; color: var(--admin-amber); font-size: .72rem; font-weight: 700; }
        .system-summary { color: var(--admin-muted); font-size: .8rem; }
        .system-summary strong { color: var(--admin-text); }
        .quick-action { background: #F0FDFA; border: 1px solid #99F6E4; border-radius: 10px; color: var(--admin-primary); font-size: .86rem; font-weight: 700; padding: 13px 16px; text-decoration: none; transition: background-color .2s ease, border-color .2s ease; }
        .quick-action:hover { background: #CCFBF1; border-color: #5EEAD4; color: var(--admin-primary-hover); }
        .empty-dashboard { color: var(--admin-muted); font-size: .85rem; padding: 28px 20px; }
    </style>
</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="d-flex flex-wrap justify-content-between align-items-end gap-3 mb-4">
        <div>
            <h1 class="dashboard-heading mb-1">Tổng quan hệ thống</h1>
            <p class="dashboard-subtitle mb-0">Theo dõi hoạt động mới nhất của TasteOfMekong.</p>
        </div>
        <a class="quick-action" href="<%= ResolveUrl("~/Admin/ThemMonAn.aspx") %>"><i class="bi bi-plus-circle me-2"></i>Thêm món ăn mới</a>
    </div>

    <div class="row g-3 mb-4">
        <div class="col-sm-6 col-xl-3">
            <div class="kpi-card"><div class="d-flex justify-content-between align-items-start"><div><div class="kpi-label mb-2">Tổng món ăn</div><div class="kpi-value"><asp:Literal ID="litRecipeCount" runat="server" /></div></div><span class="kpi-icon teal"><i class="bi bi-egg-fried"></i></span></div><div class="small text-success mt-2"><i class="bi bi-check-circle me-1"></i>Đang hiển thị</div></div>
        </div>
        <div class="col-sm-6 col-xl-3">
            <div class="kpi-card"><div class="d-flex justify-content-between align-items-start"><div><div class="kpi-label mb-2">Tài khoản hoạt động</div><div class="kpi-value"><asp:Literal ID="litAccountCount" runat="server" /></div></div><span class="kpi-icon blue"><i class="bi bi-people-fill"></i></span></div><div class="small text-primary mt-2"><i class="bi bi-person-check me-1"></i>Đang hoạt động</div></div>
        </div>
        <div class="col-sm-6 col-xl-3">
            <div class="kpi-card"><div class="d-flex justify-content-between align-items-start"><div><div class="kpi-label mb-2">Bình luận chờ duyệt</div><div class="kpi-value"><asp:Literal ID="litPendingCommentCount" runat="server" /></div></div><span class="kpi-icon amber"><i class="bi bi-chat-square-dots-fill"></i></span></div><div class="small mt-2 admin-status-pending"><i class="bi bi-hourglass-split me-1"></i>Cần xử lý</div></div>
        </div>
        <div class="col-sm-6 col-xl-3">
            <div class="kpi-card"><div class="d-flex justify-content-between align-items-start"><div><div class="kpi-label mb-2">Điểm đánh giá trung bình</div><div class="kpi-value"><asp:Literal ID="litAverageRating" runat="server" /></div></div><span class="kpi-icon green"><i class="bi bi-star-fill"></i></span></div><div class="small mt-2 admin-status-visible"><i class="bi bi-graph-up-arrow me-1"></i>Trên toàn hệ thống</div></div>
        </div>
    </div>

    <div class="dashboard-card p-3 mb-4">
        <div class="d-flex flex-wrap gap-3 system-summary">
            <span><i class="bi bi-tags me-1"></i>Danh mục: <strong><asp:Literal ID="litCategoryCount" runat="server" /></strong></span>
            <span><i class="bi bi-geo-alt me-1"></i>Địa phương: <strong><asp:Literal ID="litLocationCount" runat="server" /></strong></span>
            <span><i class="bi bi-basket me-1"></i>Nguyên liệu: <strong><asp:Literal ID="litIngredientCount" runat="server" /></strong></span>
            <span><i class="bi bi-journal-text me-1"></i>Công thức: <strong><asp:Literal ID="litStepCount" runat="server" /></strong></span>
            <span><i class="bi bi-heart me-1"></i>Lượt lưu: <strong><asp:Literal ID="litFavoriteCount" runat="server" /></strong></span>
        </div>
    </div>

    <div class="row g-4">
        <div class="col-xl-7">
            <section class="dashboard-card h-100">
                <div class="dashboard-card-header"><h2 class="dashboard-card-title"><i class="bi bi-clock-history me-2 text-primary"></i>Món ăn mới nhất</h2><a class="small text-decoration-none" href="<%= ResolveUrl("~/Admin/QuanLyMonAn.aspx") %>">Xem tất cả</a></div>
                <div class="table-responsive">
                    <asp:Repeater ID="rptLatestRecipes" runat="server">
                        <HeaderTemplate><table class="table dashboard-table mb-0"><thead><tr><th class="ps-3">Tên món ăn</th><th>Địa phương</th><th>Ngày đăng</th><th>Trạng thái</th></tr></thead><tbody></HeaderTemplate>
                        <ItemTemplate><tr><td class="ps-3 fw-semibold"><%# Encode(Eval("TenMonAn")) %><div class="secondary"><%# Encode(Eval("TenDanhMuc")) %></div></td><td><%# Encode(Eval("TenDiaPhuong")) %></td><td><span class="secondary"><%# Eval("NgayDang", "{0:dd/MM/yyyy}") %></span></td><td><span class="admin-status-visible"><i class="bi bi-circle-fill me-1 small"></i>Hiển thị</span></td></tr></ItemTemplate>
                        <FooterTemplate></tbody></table></FooterTemplate>
                    </asp:Repeater>
                    <asp:Panel ID="pnlNoRecipes" runat="server" CssClass="empty-dashboard text-center" Visible="false">Chưa có món ăn nào đang hiển thị.</asp:Panel>
                </div>
            </section>
        </div>
        <div class="col-xl-5">
            <section class="dashboard-card h-100">
                <div class="dashboard-card-header"><h2 class="dashboard-card-title"><i class="bi bi-chat-left-dots me-2 text-warning"></i>Bình luận chờ duyệt</h2><a class="small text-decoration-none" href="<%= ResolveUrl("~/Admin/QuanLyBinhLuan.aspx") %>">Quản lý</a></div>
                <div class="p-3">
                    <asp:Repeater ID="rptPendingComments" runat="server">
                        <ItemTemplate><div class="border-bottom py-3 first-child-pt-0"><div class="d-flex justify-content-between gap-2"><strong class="small"><%# Encode(Eval("HoTen")) %></strong><span class="badge pending-badge rounded-pill">Chờ duyệt</span></div><div class="secondary mt-1"><%# Encode(Eval("TenMonAn")) %> · <%# Eval("NgayBinhLuan", "{0:dd/MM/yyyy HH:mm}") %></div><p class="small text-muted mb-0 mt-2 text-truncate"><%# Encode(Eval("NoiDung")) %></p></div></ItemTemplate>
                    </asp:Repeater>
                    <asp:Panel ID="pnlNoPendingComments" runat="server" CssClass="empty-dashboard text-center" Visible="false"><i class="bi bi-check2-circle fs-4 text-success d-block mb-2"></i>Không có bình luận chờ duyệt.</asp:Panel>
                </div>
            </section>
        </div>
    </div>
</asp:Content>