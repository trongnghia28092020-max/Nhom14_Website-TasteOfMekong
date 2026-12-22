<%@ Page Title="Đặc sản địa phương - TasteOfMekong" Language="C#" MasterPageFile="~/User/Site.Master" AutoEventWireup="true" CodeBehind="DiaPhuong.aspx.cs" Inherits="TasteOfMekong.User.DiaPhuong" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <style>
        .location-header { background: linear-gradient(180deg, var(--color-cream) 0%, #fff 100%); padding: 48px 0 38px; }
        .location-title { color: var(--color-brown); font-size: 2.3rem; font-weight: 800; }
        .location-search { background: #fff; border: 1px solid rgba(184, 107, 61, .2); border-radius: 50px; box-shadow: 0 10px 30px rgba(56, 46, 38, .07); padding: 7px; }
        .location-search .form-control { border: 0; box-shadow: none !important; padding-left: 18px; }
        .location-card { background: #fff; border: 1px solid #f0e8de; border-radius: 20px; height: 100%; overflow: hidden; transition: border-color .3s ease, box-shadow .35s ease, transform .35s ease; }
        .location-card:hover { border-color: rgba(184, 107, 61, .4); box-shadow: 0 18px 34px rgba(56, 46, 38, .1); transform: translateY(-6px); }
        .location-image { height: 210px; border: 0; border-radius: 0; }
        .location-body { padding: 20px; }
        .location-name { color: var(--color-brown); font-size: 1.25rem; font-weight: 800; }
        .location-name:hover { color: var(--color-terracotta); }
        .location-description { color: var(--color-text-muted); font-size: .88rem; line-height: 1.7; }
        .location-count { color: var(--color-green); font-size: .82rem; font-weight: 700; }
        .empty-location { background: #fff; border: 1px dashed rgba(184, 107, 61, .35); border-radius: 20px; color: var(--color-text-muted); padding: 60px 20px; }
    </style>
</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="location-header">
        <div class="container">
            <div class="row align-items-center g-4">
                <div class="col-lg-6">
                    <span class="section-subtitle">Hương vị quê nhà</span>
                    <h1 class="location-title mb-2">Đặc sản địa phương</h1>
                    <p class="text-muted mb-0">Khám phá những món ngon gắn với từng vùng đất của Đồng bằng sông Cửu Long.</p>
                </div>
                <div class="col-lg-6">
                    <div class="location-search d-flex align-items-center">
                        <i class="bi bi-search text-muted ms-2"></i>
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Tìm tên tỉnh thành..." />
                        <asp:Button ID="btnSearch" runat="server" Text="Tìm kiếm" CssClass="btn btn-terracotta text-nowrap" OnClick="btnSearch_Click" />
                    </div>
                </div>
            </div>
        </div>
    </section>

    <main class="container py-5">
        <div class="d-flex justify-content-between align-items-center mb-4">
            <h2 class="h4 fw-bold mb-0">Các tỉnh thành miền Tây</h2>
            <span class="badge rounded-pill text-bg-light px-3 py-2"><asp:Literal ID="litResultCount" runat="server" /> địa phương</span>
        </div>

        <asp:Panel ID="pnlEmpty" runat="server" CssClass="empty-location text-center" Visible="false">
            <i class="bi bi-geo-alt fs-1 d-block mb-3"></i>
            <h2 class="h5 fw-bold">Không tìm thấy địa phương</h2>
            <p class="mb-0">Hãy thử tìm với tên tỉnh thành khác.</p>
        </asp:Panel>

        <asp:Repeater ID="rptLocations" runat="server">
            <HeaderTemplate><div class="row g-4"></HeaderTemplate>
            <ItemTemplate>
                <div class="col-md-6 col-lg-4">
                    <article class="location-card">
                        <a class="text-decoration-none" href='<%# GetLocationUrl(Eval("MaDiaPhuong")) %>'>
                            <asp:Panel runat="server" CssClass="img-placeholder-box location-image" Visible='<%# HasImage(Eval("HinhAnh")) %>'>
                                <asp:Image runat="server" ImageUrl='<%# GetImageUrl(Eval("HinhAnh")) %>' AlternateText='<%# Encode(Eval("TenDiaPhuong")) %>' />
                            </asp:Panel>
                            <asp:Panel runat="server" CssClass="img-placeholder-box location-image" Visible='<%# !HasImage(Eval("HinhAnh")) %>'>
                                <i class="bi bi-geo-alt"></i><span>Vùng đất thân thương</span>
                            </asp:Panel>
                        </a>
                        <div class="location-body d-flex flex-column">
                            <a class="location-name text-decoration-none mb-2" href='<%# GetLocationUrl(Eval("MaDiaPhuong")) %>'><%# Encode(Eval("TenDiaPhuong")) %></a>
                            <p class="location-description mb-3"><%# GetDescription(Eval("MoTa")) %></p>
                            <div class="d-flex justify-content-between align-items-center mt-auto">
                                <span class="location-count"><i class="bi bi-egg-fried me-1"></i><%# Eval("SoLuongMonAn") %> món ăn</span>
                                <a class="btn btn-outline-terracotta btn-sm" href='<%# GetLocationUrl(Eval("MaDiaPhuong")) %>'>Khám phá <i class="bi bi-arrow-right ms-1"></i></a>
                            </div>
                        </div>
                    </article>
                </div>
            </ItemTemplate>
            <FooterTemplate></div></FooterTemplate>
        </asp:Repeater>
    </main>
</asp:Content>