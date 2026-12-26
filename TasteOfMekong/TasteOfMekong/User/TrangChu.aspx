<%@ Page Title="TasteOfMekong - Kho Công Thức Ẩm Thực Miền Tây" Language="C#" MasterPageFile="~/User/Site.Master" AutoEventWireup="true" CodeBehind="TrangChu.aspx.cs" Inherits="TasteOfMekong.TrangChu" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Hero */
        .hero-section {
            position: relative;
            overflow: hidden;
            background: linear-gradient(180deg, var(--color-cream) 0%, #FFFFFF 100%);
            background-size: 180% 180%;
            padding: 60px 0 50px;
            animation: heroGradient 13s ease-in-out infinite alternate;
        }
        .hero-badge {
            display: inline-block;
            background-color: rgba(104, 123, 83, 0.15);
            color: var(--color-green);
            font-weight: 700;
            font-size: 0.85rem;
            padding: 6px 16px;
            border-radius: 50px;
            margin-bottom: 16px;
            animation: badgeFloat 4s ease-in-out infinite;
        }
        .hero-title {
            font-size: 2.75rem;
            font-weight: 800;
            line-height: 1.25;
            color: var(--color-brown);
            animation: titleEnter .85s cubic-bezier(.2,.75,.25,1) both;
        }
        .hero-title span {
            color: var(--color-terracotta);
        }
        .search-bar-hero {
            background: #FFFFFF;
            padding: 8px;
            border-radius: 50px;
            box-shadow: 0 10px 30px rgba(56, 46, 38, 0.08);
            border: 1px solid rgba(184, 107, 61, 0.2);
            display: flex;
            align-items: center;
        }
        .search-bar-hero input {
            border: none;
            box-shadow: none !important;
            padding-left: 18px;
            font-size: 0.95rem;
        }
        .hero-img-frame {
            height: 400px;
            border-radius: 28px;
            box-shadow: 0 20px 40px rgba(56, 46, 38, 0.08);
            transition: transform .6s cubic-bezier(.2,.75,.25,1), box-shadow .6s ease;
            animation: heroImageEnter 1s .15s cubic-bezier(.2,.75,.25,1) both, gentleFloat 6s 1.2s ease-in-out infinite;
        }
        .hero-img-frame:hover {
            transform: translateY(-7px) scale(1.012);
            box-shadow: 0 28px 55px rgba(56, 46, 38, .15);
        }

        /* Section Titles */
        .section-padding { padding: 65px 0; }
        .section-subtitle {
            color: var(--color-green);
            font-weight: 700;
            font-size: 0.85rem;
            text-transform: uppercase;
            letter-spacing: 1px;
            transition: letter-spacing .3s ease, color .3s ease;
        }
        section:hover > .container .section-subtitle { letter-spacing: 1.35px; }
        .section-heading { font-weight: 800; font-size: 2rem; color: var(--color-brown); }

        /* Featured Banner */
        .featured-banner-card {
            background-color: var(--color-cream);
            border-radius: 28px;
            overflow: hidden;
            border: 1px solid rgba(184, 107, 61, 0.15);
            box-shadow: 0 15px 35px rgba(56, 46, 38, 0.05);
            transition: transform .45s cubic-bezier(.2,.75,.25,1), box-shadow .45s ease;
        }
        .featured-banner-card:hover {
            transform: translateY(-4px);
            box-shadow: 0 22px 48px rgba(56, 46, 38, .10);
        }
        .banner-img-frame {
            height: 100%;
            min-height: 360px;
            border-radius: 0;
            border: none;
            border-right: 2px dashed rgba(184, 107, 61, 0.3);
        }
        .tag-province {
            background-color: #FFFFFF;
            color: var(--color-terracotta);
            font-weight: 600;
            font-size: 0.82rem;
            padding: 5px 14px;
            border-radius: 50px;
            display: inline-flex;
            align-items: center;
            gap: 5px;
        }

        /* Categories */
        .category-card {
            position: relative;
            overflow: hidden;
            background: #FFFFFF;
            border: 1px solid #EFE6DA;
            border-radius: 20px;
            padding: 24px 16px;
            text-align: center;
            transition: transform .38s cubic-bezier(.2,.8,.2,1), box-shadow .38s ease, border-color .3s ease, background-color .3s ease;
            text-decoration: none;
            color: var(--color-brown);
            display: block;
            height: 100%;
        }
        .category-card::after {
            content: "";
            position: absolute;
            width: 115px;
            height: 115px;
            right: -65px;
            bottom: -70px;
            border-radius: 50%;
            background: rgba(184, 107, 61, .07);
            transition: transform .45s ease;
        }
        .category-card:hover {
            border-color: var(--color-terracotta);
            background-color: var(--color-cream-light);
            transform: translateY(-8px);
            box-shadow: 0 18px 34px rgba(56, 46, 38, .11);
            color: var(--color-terracotta);
        }
        .category-card:hover::after { transform: scale(2.1); }
        .category-icon-box {
            width: 64px;
            height: 64px;
            border-radius: 18px;
            background-color: var(--color-cream);
            color: var(--color-terracotta);
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 1.75rem;
            margin: 0 auto 14px;
            transition: transform .4s cubic-bezier(.2,.8,.2,1), background-color .3s ease, color .3s ease;
        }
        .category-card:hover .category-icon-box {
            background-color: var(--color-terracotta);
            color: #FFFFFF;
            transform: translateY(-3px) rotate(-5deg) scale(1.08);
        }

        /* Recipe Cards */
        .recipe-card {
            background: #FFFFFF;
            border-radius: 20px;
            border: 1px solid #F0E8DE;
            overflow: hidden;
            transition: transform .42s cubic-bezier(.2,.8,.2,1), box-shadow .42s ease, border-color .3s ease;
            height: 100%;
            display: flex;
            flex-direction: column;
        }
        .recipe-card:hover {
            transform: translateY(-9px);
            box-shadow: 0 22px 42px rgba(56, 46, 38, .13);
            border-color: rgba(184, 107, 61, 0.3);
        }
        .recipe-img-frame {
            height: 210px;
            border: none;
            border-bottom: 2px dashed rgba(184, 107, 61, 0.25);
            border-radius: 0;
        }
        .badge-new {
            position: absolute;
            top: 12px;
            left: 12px;
            background-color: var(--color-green);
            color: #fff;
            font-size: 0.75rem;
            font-weight: 700;
            padding: 4px 12px;
            border-radius: 50px;
            z-index: 2;
        }
        .badge-fav {
            position: absolute;
            top: 12px;
            right: 12px;
            background-color: rgba(255, 255, 255, 0.92);
            color: #D94E4E;
            font-size: 0.8rem;
            font-weight: 700;
            padding: 4px 12px;
            border-radius: 50px;
            z-index: 2;
            box-shadow: 0 2px 8px rgba(0,0,0,0.08);
        }
        .recipe-meta { font-size: 0.82rem; color: var(--color-text-muted); }
        .recipe-title {
            font-weight: 700;
            font-size: 1.12rem;
            color: var(--color-brown);
            text-decoration: none;
            display: -webkit-box;
            -webkit-line-clamp: 2;
            -webkit-box-orient: vertical;
            overflow: hidden;
        }
        .recipe-title:hover { color: var(--color-terracotta); }

        @keyframes heroGradient { from { background-position: 0% 40%; } to { background-position: 100% 60%; } }
        @keyframes titleEnter { from { opacity: 0; transform: translateY(22px); } to { opacity: 1; transform: translateY(0); } }
        @keyframes heroImageEnter { from { opacity: 0; transform: translateX(24px) scale(.97); } to { opacity: 1; transform: translateX(0) scale(1); } }
        @keyframes gentleFloat { 0%, 100% { translate: 0 0; } 50% { translate: 0 -7px; } }
        @keyframes badgeFloat { 0%, 100% { transform: translateY(0); } 50% { transform: translateY(-3px); } }
    </style>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- 1. HERO -->
    <section class="hero-section">
        <div class="container">
            <div class="row align-items-center g-5">
                <div class="col-lg-6">
                    <div class="hero-badge">
                        <i class="bi bi-stars me-1"></i> Tinh hoa ẩm thực Đồng bằng sông Cửu Long
                    </div>
                    <h1 class="hero-title mb-3">
                        Khám Phá Hương Vị Đậm Đà <span>Ẩm Thực Miền Tây</span>
                    </h1>
                    <p class="lead mb-4" style="color: var(--color-text-muted); font-size: 1.05rem;">
                        <strong>TasteOfMekong</strong> là kho lưu trữ và chia sẻ công thức nấu ăn đặc trưng của 13 tỉnh thành miền Tây Nam Bộ.
                    </p>
                    <div class="search-bar-hero mb-4">
                        <asp:TextBox ID="txtTimKiemNhanh" runat="server" CssClass="form-control" placeholder="Tìm tên món ăn (VD: Cá kho tộ, Bánh xèo, Lẩu mắm)..."></asp:TextBox>
                        <asp:Button ID="btnTimKiemNhanh" runat="server" Text="Tìm công thức" CssClass="btn btn-terracotta text-nowrap" OnClick="btnTimKiemNhanh_Click" />
                    </div>
                    <div class="d-flex gap-4 pt-2">
                        <div><h4 class="fw-bold mb-0" style="color: var(--color-terracotta);">100+</h4><small class="text-muted">Công thức chuẩn vị</small></div>
                        <div class="vr"></div>
                        <div><h4 class="fw-bold mb-0" style="color: var(--color-green);">13</h4><small class="text-muted">Tỉnh thành miền Tây</small></div>
                        <div class="vr"></div>
                        <div><h4 class="fw-bold mb-0" style="color: var(--color-terracotta);">5</h4><small class="text-muted">Nhóm món đặc trưng</small></div>
                    </div>
                </div>
                <div class="col-lg-6">
                <img src='<%= ResolveUrl("~/Images/Banner/hero-mekong.png") %>'
                     alt="Ẩm thực miền Tây TasteOfMekong"
                     class="hero-img-frame w-100 object-fit-cover"
                     onerror="this.onerror=null;this.src='<%= ResolveUrl("~/Images/MonAn/mam.jpg") %>';" />
                </div>
            </div>
        </div>
    </section>

    <!-- 2. BANNER -->
    <section class="section-padding pt-3">
        <div class="container">
            <div class="mb-4">
                <div class="section-subtitle">Gợi ý hôm nay</div>
                <h2 class="section-heading mb-0">Món Ăn Nổi Bật</h2>
            </div>
            <div id="featuredCarousel" class="carousel slide featured-banner-card" data-bs-ride="carousel">
                <div class="carousel-inner">
                    <div class="carousel-item active">
                        <div class="row g-0 align-items-center">
                            <div class="col-lg-6">
                                <img src='<%= ResolveUrl("~/Images/Banner/mam.jpg") %>'
                                     alt="Lẩu Mắm Miền Tây"
                                     class="banner-img-frame w-100 object-fit-cover"
                                     onerror="this.onerror=null;this.src='<%= ResolveUrl("~/Images/MonAn/laumam.jpg") %>';" />
                            </div>
                            <div class="col-lg-6 p-4 p-lg-5">
                                <div class="d-flex align-items-center gap-2 mb-3">
                                    <span class="tag-province"><i class="bi bi-geo-alt-fill"></i> Đặc sản Cần Thơ</span>
                                    <span class="badge rounded-pill" style="background-color: var(--color-green);">Món chính</span>
                                </div>
                                <h3 class="fw-bold mb-3" style="font-size: 1.85rem;">Lẩu Mắm Miền Tây Đậm Đà Hương Vị Sông Nước</h3>
                                <p class="mb-4" style="color: var(--color-text-muted);">
                                    Sự hòa quyện giữa mắm cá linh, mắm cá sặc nấu cùng nước dừa tươi và rau đồng đặc trưng.
                                </p>
                                <a href="ChiTietMonAn.aspx?id=1" class="btn btn-terracotta">Xem công thức chi tiết <i class="bi bi-arrow-right ms-1"></i></a>
                            </div>
                        </div>
                    </div>
                    <div class="carousel-item">
                        <div class="row g-0 align-items-center">
                            <div class="col-lg-6">
                                <img src='<%= ResolveUrl("~/Images/Banner/banhxeo.jpg") %>'
                                     alt="Bánh Xèo Miền Tây"
                                     class="banner-img-frame w-100 object-fit-cover"
                                     onerror="this.onerror=null;this.src='<%= ResolveUrl("~/Images/MonAn/banhxeo.jpg") %>';" />
                            </div>
                            <div class="col-lg-6 p-4 p-lg-5">
                                <div class="d-flex align-items-center gap-2 mb-3">
                                    <span class="tag-province"><i class="bi bi-geo-alt-fill"></i> Đặc sản Đồng Tháp</span>
                                    <span class="badge rounded-pill" style="background-color: var(--color-green);">Món ăn vặt</span>
                                </div>
                                <h3 class="fw-bold mb-3" style="font-size: 1.85rem;">Bánh Xèo Miền Tây Giòn Rụm Nhân Tép Đồng</h3>
                                <p class="mb-4" style="color: var(--color-text-muted);">
                                    Vỏ bánh vàng ươm từ bột gạo pha nước cốt dừa, cuốn rau rừng và nước mắm chua ngọt.
                                </p>
                                <a href="ChiTietMonAn.aspx?id=2" class="btn btn-terracotta">Xem công thức chi tiết <i class="bi bi-arrow-right ms-1"></i></a>
                            </div>
                        </div>
                    </div>
                </div>
                <button class="carousel-control-prev" type="button" data-bs-target="#featuredCarousel" data-bs-slide="prev" style="width: 5%;">
                    <span class="carousel-control-prev-icon bg-dark rounded-circle p-2" aria-hidden="true"></span>
                </button>
                <button class="carousel-control-next" type="button" data-bs-target="#featuredCarousel" data-bs-slide="next" style="width: 5%;">
                    <span class="carousel-control-next-icon bg-dark rounded-circle p-2" aria-hidden="true"></span>
                </button>
            </div>
        </div>
    </section>

    <!-- 3. DANH MỤC -->
    <section class="section-padding" style="background-color: var(--color-cream-light);">
        <div class="container">
            <div class="text-center mb-5">
                <div class="section-subtitle">Phân loại ẩm thực</div>
                <h2 class="section-heading">Danh Mục Món Ăn</h2>
            </div>
            <div class="row row-cols-2 row-cols-md-3 row-cols-lg-5 g-4">
                <div class="col"><a href="MonAn.aspx?madm=1" class="category-card"><div class="category-icon-box"><i class="bi bi-fire"></i></div><h5 class="fw-bold mb-1">Món Chính</h5><small class="text-muted">Cá kho tộ, lẩu mắm</small></a></div>
                <div class="col"><a href="MonAn.aspx?madm=2" class="category-card"><div class="category-icon-box"><i class="bi bi-cup-hot"></i></div><h5 class="fw-bold mb-1">Món Nước</h5><small class="text-muted">Hủ tiếu, bún cá</small></a></div>
                <div class="col"><a href="MonAn.aspx?madm=3" class="category-card"><div class="category-icon-box"><i class="bi bi-basket2"></i></div><h5 class="fw-bold mb-1">Món Ăn Vặt</h5><small class="text-muted">Bánh cống, bánh bò</small></a></div>
                <div class="col"><a href="MonAn.aspx?madm=4" class="category-card"><div class="category-icon-box"><i class="bi bi-flower1"></i></div><h5 class="fw-bold mb-1">Tráng Miệng</h5><small class="text-muted">Chè bưởi, bánh dân gian</small></a></div>
                <div class="col"><a href="MonAn.aspx?madm=5" class="category-card"><div class="category-icon-box"><i class="bi bi-award"></i></div><h5 class="fw-bold mb-1">Đặc Sản Quê</h5><small class="text-muted">Nem Lai Vung, bánh pía</small></a></div>
            </div>
        </div>
    </section>

    <!-- 4. MÓN MỚI -->
    <section class="section-padding">
        <div class="container">
            <div class="d-flex justify-content-between align-items-end mb-4">
                <div><div class="section-subtitle">Vừa lên sóng</div><h2 class="section-heading mb-0">Món Ăn Mới Cập Nhật</h2></div>
                <a href="MonAn.aspx?sort=newest" class="btn btn-outline-terracotta btn-sm">Xem tất cả <i class="bi bi-chevron-right"></i></a>
            </div>
            <div class="row row-cols-1 row-cols-md-2 row-cols-lg-4 g-4">
                <asp:Repeater ID="rptMonMoi" runat="server">
                    <ItemTemplate>
                        <div class="col">
                            <div class="recipe-card">
                                <div class="position-relative">
                                    <span class="badge-new">Mới</span>
                                    <img src='<%# ResolveImageUrl(Eval("HinhAnh")) %>'
                                         alt='<%# Eval("TenMonAn") %>'
                                         class="recipe-img-frame w-100 object-fit-cover"
                                         onerror="this.onerror=null;this.src='<%= ResolveUrl("~/Images/MonAn/cakhotu.jpg") %>';" />
                                </div>
                                <div class="p-3 d-flex flex-column flex-grow-1">
                                    <div class="d-flex justify-content-between align-items-center mb-2 recipe-meta">
                                        <span style="color: var(--color-terracotta); font-weight: 600;"><i class="bi bi-geo-alt"></i> <%# Eval("TenDiaPhuong") %></span>
                                        <span><i class="bi bi-clock"></i> <%# Eval("ThoiGianNau") %> phút</span>
                                    </div>
                                    <a href='ChiTietMonAn.aspx?id=<%# Eval("MaMonAn") %>' class="recipe-title mb-2"><%# Eval("TenMonAn") %></a>
                                    <p class="small text-muted mb-3 flex-grow-1"><%# Eval("MoTa") %></p>
                                    <div class="pt-2 border-top d-flex justify-content-between align-items-center">
                                        <span class="badge bg-light text-dark border"><%# Eval("TenDanhMuc") %></span>
                                        <a href='ChiTietMonAn.aspx?id=<%# Eval("MaMonAn") %>' class="text-decoration-none fw-bold small" style="color: var(--color-terracotta);">Xem cách làm &rarr;</a>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </section>

    <!-- 5. MÓN YÊU THÍCH -->
    <section class="section-padding" style="background-color: var(--color-cream-light);">
        <div class="container">
            <div class="d-flex justify-content-between align-items-end mb-4">
                <div><div class="section-subtitle">Cộng đồng bình chọn</div><h2 class="section-heading mb-0">Món Ăn Được Yêu Thích</h2></div>
                <a href="MonAn.aspx?sort=popular" class="btn btn-outline-terracotta btn-sm">Xem bảng xếp hạng <i class="bi bi-chevron-right"></i></a>
            </div>
            <div class="row row-cols-1 row-cols-md-2 row-cols-lg-4 g-4">
                <asp:Repeater ID="rptMonYeuThich" runat="server">
                    <ItemTemplate>
                        <div class="col">
                            <div class="recipe-card">
                                <div class="position-relative">
                                    <span class="badge-fav"><i class="bi bi-heart-fill"></i> <%# Eval("LuotThich") %></span>
                                    <img src='<%# ResolveImageUrl(Eval("HinhAnh")) %>'
                                         alt='<%# Eval("TenMonAn") %>'
                                         class="recipe-img-frame w-100 object-fit-cover"
                                         onerror="this.onerror=null;this.src='<%= ResolveUrl("~/Images/MonAn/laumam.jpg") %>';" />
                                </div>
                                <div class="p-3 d-flex flex-column flex-grow-1">
                                    <div class="d-flex justify-content-between align-items-center mb-2 recipe-meta">
                                        <span style="color: var(--color-green); font-weight: 600;"><i class="bi bi-geo-alt"></i> <%# Eval("TenDiaPhuong") %></span>
                                        <span class="text-warning fw-bold"><i class="bi bi-star-fill"></i> <%# Eval("DiemDanhGia") %></span>
                                    </div>
                                    <a href='ChiTietMonAn.aspx?id=<%# Eval("MaMonAn") %>' class="recipe-title mb-2"><%# Eval("TenMonAn") %></a>
                                    <p class="small text-muted mb-3 flex-grow-1"><%# Eval("MoTa") %></p>
                                    <div class="pt-2 border-top d-flex justify-content-between align-items-center">
                                        <span class="small text-muted"><i class="bi bi-clock"></i> <%# Eval("ThoiGianNau") %> phút</span>
                                        <a href='ChiTietMonAn.aspx?id=<%# Eval("MaMonAn") %>' class="text-decoration-none fw-bold small" style="color: var(--color-terracotta);">Xem công thức &rarr;</a>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </section>
</asp:Content>