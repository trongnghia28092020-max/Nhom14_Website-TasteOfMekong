<%@ Page Title="Món ăn đã lưu - TasteOfMekong" Language="C#" MasterPageFile="~/User/Site.Master" AutoEventWireup="true" CodeBehind="MonAnYeuThich.aspx.cs" Inherits="TasteOfMekong.User.MonAnYeuThich" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <style>
        .favorite-header { background: linear-gradient(180deg, var(--color-cream) 0%, #fff 100%); padding: 48px 0 38px; }
        .favorite-title { color: var(--color-brown); font-size: 2.3rem; font-weight: 800; }
        .favorite-card { background: #fff; border: 1px solid #f0e8de; border-radius: 20px; height: 100%; overflow: hidden; transition: border-color .3s ease, box-shadow .35s ease, transform .35s ease; }
        .favorite-card:hover { border-color: rgba(184, 107, 61, .4); box-shadow: 0 18px 34px rgba(56, 46, 38, .1); transform: translateY(-5px); }
        .favorite-image { height: 205px; border: 0; border-radius: 0; }
        .favorite-body { padding: 19px; }
        .favorite-name { color: var(--color-brown); font-size: 1.08rem; font-weight: 800; line-height: 1.45; }
        .favorite-name:hover { color: var(--color-terracotta); }
        .favorite-meta { color: var(--color-text-muted); font-size: .8rem; }
        .favorite-meta i { color: var(--color-terracotta); }
        .favorite-empty { background: var(--color-cream-light); border: 1px dashed rgba(184, 107, 61, .35); border-radius: 22px; padding: 70px 20px; }
    </style>
</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="favorite-header">
        <div class="container">
            <div class="row align-items-end g-3">
                <div class="col-lg-8">
                    <span class="section-subtitle">Bộ sưu tập của bạn</span>
                    <h1 class="favorite-title mb-2">Món ăn đã lưu</h1>
                    <p class="text-muted mb-0">Lưu lại những công thức yêu thích để dễ dàng tìm thấy cho lần nấu tiếp theo.</p>
                </div>
                <div class="col-lg-4 text-lg-end">
                    <span class="badge rounded-pill text-bg-light px-3 py-2"><asp:Literal ID="litFavoriteCount" runat="server" /> món đã lưu</span>
                </div>
            </div>
        </div>
    </section>

    <main class="container py-5">
        <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false" />
        <asp:Panel ID="pnlEmpty" runat="server" CssClass="favorite-empty text-center" Visible="false">
            <i class="bi bi-heart fs-1 d-block mb-3 text-danger"></i>
            <h2 class="h5 fw-bold">Bạn chưa lưu món ăn nào</h2>
            <p class="text-muted mb-4">Hãy khám phá thêm những công thức hấp dẫn của miền Tây.</p>
            <a class="btn btn-terracotta" href="~/User/MonAn.aspx" runat="server">Khám phá món ăn <i class="bi bi-arrow-right ms-1"></i></a>
        </asp:Panel>

        <asp:Repeater ID="rptFavorites" runat="server" OnItemCommand="rptFavorites_ItemCommand">
            <HeaderTemplate><div class="row g-4"></HeaderTemplate>
            <ItemTemplate>
                <div class="col-md-6 col-xl-4">
                    <article class="favorite-card">
                        <a class="text-decoration-none" href='<%# GetDetailUrl(Eval("MaMonAn")) %>'>
                            <asp:Panel runat="server" CssClass="img-placeholder-box favorite-image" Visible='<%# HasImage(Eval("HinhAnh")) %>'>
                                <asp:Image runat="server" ImageUrl='<%# GetImageUrl(Eval("HinhAnh")) %>' AlternateText='<%# Encode(Eval("TenMonAn")) %>' />
                            </asp:Panel>
                            <asp:Panel runat="server" CssClass="img-placeholder-box favorite-image" Visible='<%# !HasImage(Eval("HinhAnh")) %>'>
                                <i class="bi bi-egg-fried"></i><span>Hương vị miền Tây</span>
                            </asp:Panel>
                        </a>
                        <div class="favorite-body d-flex flex-column">
                            <div class="d-flex justify-content-between align-items-center mb-2">
                                <span class="badge rounded-pill bg-light text-success"><i class="bi bi-geo-alt me-1"></i><%# Encode(Eval("TenDiaPhuong")) %></span>
                                <span class="small text-muted"><i class="bi bi-calendar3 me-1"></i><%# Eval("NgayLuu", "{0:dd/MM/yyyy}") %></span>
                            </div>
                            <a class="favorite-name text-decoration-none mb-3" href='<%# GetDetailUrl(Eval("MaMonAn")) %>'><%# Encode(Eval("TenMonAn")) %></a>
                            <div class="favorite-meta d-flex flex-wrap gap-3 mb-3">
                                <span><i class="bi bi-clock me-1"></i><%# GetCookingTime(Eval("ThoiGianNau")) %></span>
                                <span><i class="bi bi-bar-chart me-1"></i><%# Encode(Eval("DoKho")) %></span>
                            </div>
                            <div class="d-flex gap-2 mt-auto">
                                <a class="btn btn-outline-terracotta btn-sm" href='<%# GetDetailUrl(Eval("MaMonAn")) %>'>Xem món <i class="bi bi-arrow-right ms-1"></i></a>
                                <asp:LinkButton ID="btnRemove" runat="server" CssClass="btn btn-sm btn-outline-danger" CommandName="RemoveFavorite" CommandArgument='<%# Eval("MaYeuThich") %>' CausesValidation="false"><i class="bi bi-trash me-1"></i>Bỏ lưu</asp:LinkButton>
                            </div>
                        </div>
                    </article>
                </div>
            </ItemTemplate>
            <FooterTemplate></div></FooterTemplate>
        </asp:Repeater>
    </main>
</asp:Content>