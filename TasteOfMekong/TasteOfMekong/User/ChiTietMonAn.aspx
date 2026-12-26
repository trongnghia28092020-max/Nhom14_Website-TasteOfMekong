<%@ Page Title="Chi tiết món ăn - TasteOfMekong" Language="C#" MasterPageFile="~/User/Site.Master" AutoEventWireup="true" CodeBehind="ChiTietMonAn.aspx.cs" Inherits="TasteOfMekong.User.ChiTietMonAn" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <style>
        .detail-hero { background: linear-gradient(180deg, var(--color-cream) 0%, #fff 100%); padding: 42px 0; }
        .detail-image { min-height: 360px; border-radius: 24px; }
        .detail-image img { height: 100%; object-fit: cover; width: 100%; }
        .detail-title { color: var(--color-brown); font-size: 2.35rem; font-weight: 800; line-height: 1.25; }
        .detail-label { color: var(--color-green); font-size: .8rem; font-weight: 700; letter-spacing: 1px; text-transform: uppercase; }
        .detail-meta { color: var(--color-text-muted); font-size: .88rem; }
        .detail-meta i { color: var(--color-terracotta); }
        .rating-large { color: var(--color-terracotta); font-size: 1.05rem; font-weight: 700; }
        .detail-card { background: #fff; border: 1px solid #efe6da; border-radius: 20px; box-shadow: 0 12px 30px rgba(56, 46, 38, .05); padding: 25px; }
        .detail-heading { color: var(--color-brown); font-size: 1.45rem; font-weight: 800; }
        .ingredient-list .list-group-item { border-color: #f0e8de; color: var(--color-brown); padding: 13px 0; }
        .ingredient-amount { color: var(--color-terracotta); font-weight: 700; }
        .step-number { align-items: center; background: var(--color-cream); border-radius: 50%; color: var(--color-terracotta); display: flex; flex: 0 0 42px; font-size: 1.05rem; font-weight: 800; height: 42px; justify-content: center; }
        .step-item + .step-item { border-top: 1px solid #f0e8de; margin-top: 20px; padding-top: 20px; }
        .comment-item { border-bottom: 1px solid #f0e8de; padding: 18px 0; }
        .comment-item:last-child { border-bottom: 0; }
        .comment-avatar { align-items: center; background: var(--color-cream); border-radius: 50%; color: var(--color-terracotta); display: flex; flex: 0 0 38px; font-weight: 700; height: 38px; justify-content: center; }
        .form-control:focus, .form-select:focus { border-color: var(--color-terracotta); box-shadow: 0 0 0 .2rem rgba(184, 107, 61, .12); }
        .alert-message { border-radius: 12px; }
        .empty-detail { background: var(--color-cream-light); padding: 80px 20px; }
    </style>
</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="pnlNotFound" runat="server" CssClass="empty-detail text-center" Visible="false">
        <i class="bi bi-emoji-frown fs-1 text-danger"></i>
        <h1 class="h4 fw-bold mt-3">Không tìm thấy món ăn</h1>
        <p class="text-muted">Món ăn không tồn tại hoặc đã được ẩn khỏi hệ thống.</p>
        <a class="btn btn-terracotta" href="~/User/MonAn.aspx" runat="server">Quay lại danh sách</a>
    </asp:Panel>

    <asp:Panel ID="pnlDetail" runat="server">
        <section class="detail-hero">
            <div class="container">
                <div class="row g-4 align-items-center">
                    <div class="col-lg-5">
                        <asp:Panel ID="pnlRecipeImage" runat="server" CssClass="img-placeholder-box detail-image">
                            <asp:Image ID="imgRecipe" runat="server" AlternateText="Ảnh món ăn" Style="object-fit: cover;" />
                            <i class="bi bi-egg-fried" id="iconPlaceholder" runat="server"></i>
                            <span id="textPlaceholder" runat="server">Hương vị miền Tây</span>
                        </asp:Panel>
                    </div>
                    <div class="col-lg-7">
                        <div class="d-flex flex-wrap gap-2 mb-3">
                            <asp:Label ID="lblLocation" runat="server" CssClass="badge rounded-pill bg-white text-success px-3 py-2" />
                            <asp:Label ID="lblCategory" runat="server" CssClass="badge rounded-pill bg-white text-secondary px-3 py-2" />
                        </div>
                        <span class="detail-label">Công thức đặc sản</span>
                        <h1 class="detail-title mt-2 mb-3"><asp:Literal ID="litRecipeName" runat="server" /></h1>
                        <p class="text-muted mb-4"><asp:Literal ID="litDescription" runat="server" /></p>
                        <div class="d-flex flex-wrap gap-4 mb-4 detail-meta">
                            <span><i class="bi bi-clock me-1"></i><asp:Literal ID="litCookingTime" runat="server" /></span>
                            <span><i class="bi bi-bar-chart me-1"></i><asp:Literal ID="litDifficulty" runat="server" /></span>
                            <span class="rating-large"><i class="bi bi-star-fill me-1"></i><asp:Literal ID="litRating" runat="server" /></span>
                        </div>
                        <div class="d-flex flex-wrap gap-2">
                            <asp:LinkButton ID="btnFavorite" runat="server" CssClass="btn btn-terracotta" OnClick="btnFavorite_Click" CausesValidation="false"><i id="iconFavorite" runat="server" class="bi bi-heart me-1"></i><asp:Literal ID="litFavoriteText" runat="server">Lưu yêu thích</asp:Literal></asp:LinkButton>
                            <a class="btn btn-outline-terracotta" href="#reviews"><i class="bi bi-chat-left-text me-1"></i>Đánh giá & bình luận</a>
                        </div>
                        <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-message d-block mt-3 mb-0" Visible="false" />
                    </div>
                </div>
            </div>
        </section>

        <main class="container py-5">
            <div class="row g-4">
                <div class="col-lg-5">
                    <section class="detail-card h-100">
                        <h2 class="detail-heading mb-3"><i class="bi bi-basket2 me-2 text-success"></i>Nguyên liệu</h2>
                        <asp:Repeater ID="rptIngredients" runat="server">
                            <HeaderTemplate><ul class="list-group list-group-flush ingredient-list"></HeaderTemplate>
                            <ItemTemplate><li class="list-group-item d-flex justify-content-between gap-3"><span><%# Eval("TenNguyenLieu") %></span><span class="ingredient-amount text-nowrap"><%# Eval("SoLuong") %> <%# Eval("DonViTinh") %></span></li></ItemTemplate>
                            <FooterTemplate></ul></FooterTemplate>
                        </asp:Repeater>
                        <asp:Panel ID="pnlNoIngredients" runat="server" CssClass="text-muted small" Visible="false">Chưa có thông tin nguyên liệu.</asp:Panel>
                    </section>
                </div>
                <div class="col-lg-7">
                    <section class="detail-card h-100">
                        <h2 class="detail-heading mb-4"><i class="bi bi-journal-text me-2 text-success"></i>Các bước thực hiện</h2>
                        <asp:Repeater ID="rptSteps" runat="server">
                            <ItemTemplate>
                                <article class="step-item d-flex gap-3">
                                    <span class="step-number"><%# Eval("BuocSo") %></span>
                                    <div><h3 class="h6 fw-bold mb-2"><%# Eval("TieuDeBuoc") %></h3><p class="text-muted mb-0"><%# Eval("MoTaBuoc") %></p></div>
                                </article>
                            </ItemTemplate>
                        </asp:Repeater>
                        <asp:Panel ID="pnlNoSteps" runat="server" CssClass="text-muted small" Visible="false">Chưa có hướng dẫn thực hiện.</asp:Panel>
                    </section>
                </div>
            </div>

            <section id="reviews" class="row g-4 mt-1">
                <div class="col-lg-5">
                    <div class="detail-card">
                        <h2 class="detail-heading mb-3"><i class="bi bi-star me-2 text-success"></i>Đánh giá món ăn</h2>
                        <p class="small text-muted">Chia sẻ cảm nhận của bạn về công thức này.</p>
                        <label class="form-label fw-semibold" for="ddlStars">Số sao</label>
                        <asp:DropDownList ID="ddlStars" runat="server" CssClass="form-select mb-3">
                            <asp:ListItem Text="5 sao - Tuyệt vời" Value="5" /><asp:ListItem Text="4 sao - Rất ngon" Value="4" /><asp:ListItem Text="3 sao - Ổn" Value="3" /><asp:ListItem Text="2 sao - Cần cải thiện" Value="2" /><asp:ListItem Text="1 sao - Chưa phù hợp" Value="1" />
                        </asp:DropDownList>
                        <label class="form-label fw-semibold" for="txtReview">Nhận xét</label>
                        <asp:TextBox ID="txtReview" runat="server" CssClass="form-control mb-3" TextMode="MultiLine" Rows="4" MaxLength="1000" placeholder="Món ăn có hợp khẩu vị của bạn không?" />
                        <asp:Button ID="btnSubmitReview" runat="server" Text="Gửi đánh giá" CssClass="btn btn-terracotta" OnClick="btnSubmitReview_Click" />
                    </div>
                </div>
                <div class="col-lg-7">
                    <div class="detail-card">
                        <h2 class="detail-heading mb-2"><i class="bi bi-chat-square-quote me-2 text-success"></i>Bình luận</h2>
                        <asp:TextBox ID="txtComment" runat="server" CssClass="form-control mb-2" TextMode="MultiLine" Rows="3" MaxLength="1000" placeholder="Viết bình luận của bạn..." />
                        <asp:Button ID="btnSubmitComment" runat="server" Text="Gửi bình luận" CssClass="btn btn-outline-terracotta btn-sm mb-3" OnClick="btnSubmitComment_Click" />
                        <asp:Repeater ID="rptComments" runat="server">
                            <ItemTemplate>
                                <article class="comment-item d-flex gap-3">
                                    <span class="comment-avatar"><%# GetInitial(Eval("HoTen")) %></span>
                                    <div><div class="fw-semibold"><%# Eval("HoTen") %></div><div class="small text-muted mb-1"><%# Eval("NgayBinhLuan", "{0:dd/MM/yyyy HH:mm}") %></div><p class="mb-0 text-muted"><%# Eval("NoiDung") %></p></div>
                                </article>
                            </ItemTemplate>
                        </asp:Repeater>
                        <asp:Panel ID="pnlNoComments" runat="server" CssClass="text-muted small" Visible="false">Chưa có bình luận nào đã được duyệt.</asp:Panel>
                    </div>
                </div>
            </section>
        </main>
    </asp:Panel>
</asp:Content>