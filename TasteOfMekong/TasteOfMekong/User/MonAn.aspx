<%@ Page Title="Khám phá món ăn - TasteOfMekong" Language="C#" MasterPageFile="~/User/Site.Master" AutoEventWireup="true" CodeBehind="MonAn.aspx.cs" Inherits="TasteOfMekong.User.MonAn" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <style>
        .recipe-list-header { background: linear-gradient(180deg, var(--color-cream) 0%, #fff 100%); padding: 48px 0 34px; }
        .recipe-list-title { color: var(--color-brown); font-size: 2.25rem; font-weight: 800; }
        .filter-panel { background: #fff; border: 1px solid #efe6da; border-radius: 20px; box-shadow: 0 12px 30px rgba(56, 46, 38, .06); padding: 22px; }
        .filter-panel .form-label { color: var(--color-text-muted); font-size: .82rem; font-weight: 700; margin-bottom: 7px; }
        .filter-panel .form-control, .filter-panel .form-select { border-color: #e8ddd0; color: var(--color-brown); min-height: 44px; }
        .filter-panel .form-control:focus, .filter-panel .form-select:focus { border-color: var(--color-terracotta); box-shadow: 0 0 0 .2rem rgba(184, 107, 61, .12); }
        .recipe-card-list { background: var(--color-cream-light); border: 1px solid #f0e8de; border-radius: 20px; overflow: hidden; height: 100%; transition: transform .3s ease, box-shadow .3s ease; }
        .recipe-card-list:hover { box-shadow: 0 16px 30px rgba(56, 46, 38, .1); transform: translateY(-5px); }
        .recipe-image { height: 210px; border: 0; border-radius: 0; }
        .recipe-image.img-placeholder-box { border-bottom: 1px dashed rgba(184, 107, 61, .35); }
        .recipe-card-body { padding: 19px; }
        .recipe-card-title { color: var(--color-brown); font-size: 1.05rem; font-weight: 700; line-height: 1.4; }
        .recipe-card-title:hover { color: var(--color-terracotta); }
        .recipe-meta { color: var(--color-text-muted); font-size: .78rem; }
        .recipe-meta i { color: var(--color-terracotta); }
        .rating-text { color: var(--color-terracotta); font-size: .85rem; font-weight: 700; }
        .empty-state { background: #fff; border: 1px dashed rgba(184, 107, 61, .35); border-radius: 20px; color: var(--color-text-muted); padding: 55px 20px; }
        .pagination .page-link { border-color: #eadfd2; color: var(--color-terracotta); }
        .pagination .page-item.active .page-link { background-color: var(--color-terracotta); border-color: var(--color-terracotta); color: #fff; }
    </style>
</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="recipe-list-header">
        <div class="container">
            <div class="row align-items-end g-3">
                <div class="col-lg-8">
                    <span class="section-subtitle">Góc bếp miền Tây</span>
                    <h1 class="recipe-list-title mb-2">Khám phá món ăn</h1>
                    <p class="text-muted mb-0">Tìm cảm hứng cho bữa cơm gia đình từ những hương vị thân quen của miền sông nước.</p>
                </div>
                <div class="col-lg-4 text-lg-end">
                    <span class="badge rounded-pill text-bg-light px-3 py-2"><asp:Literal ID="litResultCount" runat="server" /> công thức</span>
                </div>
            </div>
        </div>
    </section>

    <main class="container py-4 pb-5">
        <div class="filter-panel mb-4">
            <div class="row g-3 align-items-end">
                <div class="col-lg-4">
                    <label class="form-label" for="txtSearch">Tìm món ăn hoặc nguyên liệu</label>
                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Ví dụ: cá lóc, nước dừa..." />
                </div>
                <div class="col-md-6 col-lg-2">
                    <label class="form-label" for="ddlCategory">Danh mục</label>
                    <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select" />
                </div>
                <div class="col-md-6 col-lg-2">
                    <label class="form-label" for="ddlLocation">Địa phương</label>
                    <asp:DropDownList ID="ddlLocation" runat="server" CssClass="form-select" />
                </div>
                <div class="col-md-6 col-lg-2">
                    <label class="form-label" for="ddlSort">Sắp xếp</label>
                    <asp:DropDownList ID="ddlSort" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Mới nhất" Value="newest" />
                        <asp:ListItem Text="Nhiều lượt thích" Value="likes" />
                        <asp:ListItem Text="Điểm đánh giá cao" Value="rating" />
                    </asp:DropDownList>
                </div>
                <div class="col-md-6 col-lg-2 d-grid">
                    <asp:Button ID="btnApplyFilter" runat="server" Text="Lọc món ăn" CssClass="btn btn-terracotta" OnClick="btnApplyFilter_Click" />
                </div>
            </div>
        </div>

        <asp:Panel ID="pnlEmpty" runat="server" CssClass="empty-state text-center" Visible="false">
            <i class="bi bi-search fs-1 d-block mb-3"></i>
            <h2 class="h5 fw-bold">Chưa tìm thấy món ăn phù hợp</h2>
            <p class="mb-0">Hãy thử thay đổi từ khóa hoặc bộ lọc để khám phá thêm công thức.</p>
        </asp:Panel>

        <asp:Repeater ID="rptRecipes" runat="server">
            <HeaderTemplate><div class="row g-4"></HeaderTemplate>
            <ItemTemplate>
                <div class="col-md-6 col-xl-4">
                    <article class="recipe-card-list">
                        <a class="text-decoration-none" href='<%# GetDetailUrl(Eval("MaMonAn")) %>'>
                            <asp:Panel runat="server" CssClass="img-placeholder-box recipe-image" Visible='<%# HasImage(Eval("HinhAnh")) %>'>
                                <img src='<%# GetImageUrl(Eval("HinhAnh")) %>'
                                     alt='<%# Eval("TenMonAn") %>'
                                     class="w-100 h-100 object-fit-cover"
                                     onerror="this.onerror=null;this.src='/Images/MonAn/cakhotu.jpg';" />
                            </asp:Panel>
                            <asp:Panel runat="server" CssClass="img-placeholder-box recipe-image" Visible='<%# !HasImage(Eval("HinhAnh")) %>'>
                                <i class="bi bi-egg-fried"></i><span>Hương vị miền Tây</span>
                            </asp:Panel>
                        </a>
                        <div class="recipe-card-body d-flex flex-column">
                            <div class="d-flex justify-content-between align-items-center mb-2">
                                <span class="badge rounded-pill bg-white text-success"><i class="bi bi-geo-alt me-1"></i><%# Eval("TenDiaPhuong") %></span>
                                <span class="rating-text"><i class="bi bi-star-fill me-1"></i><%# GetRatingText(Eval("DiemDanhGia")) %></span>
                            </div>
                            <a class="recipe-card-title text-decoration-none mb-2" href='<%# GetDetailUrl(Eval("MaMonAn")) %>'><%# Eval("TenMonAn") %></a>
                            <div class="recipe-meta d-flex flex-wrap gap-3 mb-3">
                                <span><i class="bi bi-clock me-1"></i><%# GetCookingTime(Eval("ThoiGianNau")) %></span>
                                <span><i class="bi bi-bar-chart me-1"></i><%# Eval("DoKho") %></span>
                                <span><i class="bi bi-heart me-1"></i><%# Eval("LuotThich") %></span>
                            </div>
                            <a class="btn btn-outline-terracotta btn-sm mt-auto align-self-start" href='<%# GetDetailUrl(Eval("MaMonAn")) %>'>Xem chi tiết <i class="bi bi-arrow-right ms-1"></i></a>
                        </div>
                    </article>
                </div>
            </ItemTemplate>
            <FooterTemplate></div></FooterTemplate>
        </asp:Repeater>

        <asp:Literal ID="litPagination" runat="server" />
    </main>
</asp:Content>
