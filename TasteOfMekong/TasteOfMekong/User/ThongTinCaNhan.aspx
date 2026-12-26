<%@ Page Title="Thông tin cá nhân - TasteOfMekong" Language="C#" MasterPageFile="~/User/Site.Master" AutoEventWireup="true" CodeBehind="ThongTinCaNhan.aspx.cs" Inherits="TasteOfMekong.User.ThongTinCaNhan" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <style>
        .profile-header {
            background: linear-gradient(180deg, var(--color-cream) 0%, #fff 100%);
            padding: 44px 0 30px;
        }
        .profile-title {
            color: var(--color-brown);
            font-size: 2.15rem;
            font-weight: 800;
        }
        .profile-card {
            background: #fff;
            border: 1px solid #efe6da;
            border-radius: 20px;
            box-shadow: 0 12px 30px rgba(56, 46, 38, .05);
            padding: 26px;
        }
        .avatar-circle {
            width: 72px;
            height: 72px;
            border-radius: 50%;
            background: var(--color-cream);
            color: var(--color-terracotta);
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 1.75rem;
            font-weight: 800;
            border: 2px solid rgba(184, 107, 61, .25);
        }
        .stat-box {
            background: var(--color-cream-light);
            border: 1px solid #f0e8de;
            border-radius: 16px;
            padding: 16px;
            text-align: center;
        }
        .stat-number {
            font-size: 1.5rem;
            font-weight: 800;
            color: var(--color-terracotta);
        }
        .form-control:focus {
            border-color: var(--color-terracotta);
            box-shadow: 0 0 0 .2rem rgba(184, 107, 61, .12);
        }
    </style>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="profile-header">
        <div class="container">
            <span class="section-subtitle">Tài khoản thành viên</span>
            <h1 class="profile-title mt-1 mb-1">Thông tin cá nhân</h1>
            <p class="text-muted mb-0">Quản lý hồ sơ và theo dõi hoạt động ẩm thực của bạn trên TasteOfMekong.</p>
        </div>
    </section>

    <main class="container py-4 pb-5">
        <div class="row g-4">
            <div class="col-lg-4">
                <div class="profile-card">
                    <div class="d-flex align-items-center gap-3 mb-4">
                        <div class="avatar-circle">
                            <asp:Literal ID="litAvatarInitial" runat="server" />
                        </div>
                        <div>
                            <h2 class="h5 fw-bold mb-1"><asp:Literal ID="litHeaderName" runat="server" /></h2>
                            <div class="small text-muted">@<asp:Literal ID="litUsername" runat="server" /></div>
                        </div>
                    </div>

                    <div class="row g-3">
                        <div class="col-4">
                            <div class="stat-box">
                                <div class="stat-number"><asp:Literal ID="litFavCount" runat="server" Text="0" /></div>
                                <div class="small text-muted">Đã lưu</div>
                            </div>
                        </div>
                        <div class="col-4">
                            <div class="stat-box">
                                <div class="stat-number"><asp:Literal ID="litReviewCount" runat="server" Text="0" /></div>
                                <div class="small text-muted">Đánh giá</div>
                            </div>
                        </div>
                        <div class="col-4">
                            <div class="stat-box">
                                <div class="stat-number"><asp:Literal ID="litCommentCount" runat="server" Text="0" /></div>
                                <div class="small text-muted">Bình luận</div>
                            </div>
                        </div>
                    </div>

                    <div class="d-grid gap-2 mt-4">
                        <a href="<%= ResolveUrl("~/User/MonAnYeuThich.aspx") %>" class="btn btn-outline-terracotta btn-sm">
                            <i class="bi bi-heart me-1"></i>Xem món ăn đã lưu
                        </a>
                        <a href="<%= ResolveUrl("~/User/MonAn.aspx") %>" class="btn btn-terracotta btn-sm">
                            <i class="bi bi-compass me-1"></i>Khám phá công thức
                        </a>
                    </div>
                </div>
            </div>

            <div class="col-lg-8">
                <div class="profile-card">
                    <h2 class="h5 fw-bold mb-4"><i class="bi bi-person-lines-fill me-2 text-success"></i>Cập nhật hồ sơ</h2>

                    <div class="mb-3">
                        <label class="form-label fw-semibold" for="<%= txtHoTen.ClientID %>">Họ và tên</label>
                        <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-control" MaxLength="100" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label fw-semibold" for="<%= txtEmail.ClientID %>">Email</label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" MaxLength="150" />
                    </div>

                    <asp:Button ID="btnSave" runat="server" Text="Lưu thay đổi" CssClass="btn btn-terracotta" OnClick="btnSave_Click" />

                    <asp:Label ID="lblStatus" runat="server" Visible="false" CssClass="alert d-block mt-3 mb-0" />
                </div>
            </div>
        </div>
    </main>
</asp:Content>