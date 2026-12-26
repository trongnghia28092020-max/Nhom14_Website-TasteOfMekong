<%@ Page Title="Thêm món ăn" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="ThemMonAn.aspx.cs" Inherits="TasteOfMekong.Admin.ThemMonAn" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    <asp:Literal ID="litPageTitle" runat="server" Text="Thêm món ăn" />
</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <div>
            <h1 class="h4 fw-bold mb-1">
                <asp:Literal ID="litHeading" runat="server" Text="Thêm món ăn mới" />
            </h1>
            <p class="text-muted small mb-0">
                Nhập thông tin món ăn, nguyên liệu và các bước thực hiện.
            </p>
        </div>

        <a
            class="btn btn-outline-secondary"
            href="<%= ResolveUrl("~/Admin/QuanLyMonAn.aspx") %>">
            <i class="bi bi-arrow-left me-1"></i>Quay lại
        </a>
    </div>

    <asp:Literal ID="litMessage" runat="server" />

    <asp:HiddenField ID="hfMaMonAn" runat="server" Value="0" />
    <asp:HiddenField ID="hfCurrentImage" runat="server" />

    <div class="admin-card p-4 mb-4">
        <h2 class="h6 fw-bold border-bottom pb-3 mb-4">
            <i class="bi bi-info-circle me-2"></i>Thông tin món ăn
        </h2>

        <div class="row g-3">
            <div class="col-md-6">
                <label class="form-label small fw-semibold">
                    Tên món ăn <span class="text-danger">*</span>
                </label>
                <asp:TextBox
                    ID="txtTenMonAn"
                    runat="server"
                    CssClass="form-control"
                    MaxLength="200"
                    placeholder="Ví dụ: Hủ tiếu Sa Đéc" />
            </div>

            <div class="col-md-3">
                <label class="form-label small fw-semibold">
                    Danh mục <span class="text-danger">*</span>
                </label>
                <asp:DropDownList
                    ID="ddlDanhMuc"
                    runat="server"
                    CssClass="form-select" />
            </div>

            <div class="col-md-3">
                <label class="form-label small fw-semibold">
                    Địa phương <span class="text-danger">*</span>
                </label>
                <asp:DropDownList
                    ID="ddlDiaPhuong"
                    runat="server"
                    CssClass="form-select" />
            </div>

            <div class="col-md-3">
                <label class="form-label small fw-semibold">Thời gian nấu</label>
                <div class="input-group">
                    <asp:TextBox
                        ID="txtThoiGianNau"
                        runat="server"
                        CssClass="form-control"
                        TextMode="Number"
                        min="0"
                        placeholder="30" />
                    <span class="input-group-text">phút</span>
                </div>
            </div>

            <div class="col-md-3">
                <label class="form-label small fw-semibold">Độ khó</label>
                <asp:DropDownList
                    ID="ddlDoKho"
                    runat="server"
                    CssClass="form-select">
                    <asp:ListItem Text="Dễ" Value="Dễ" />
                    <asp:ListItem Text="Trung bình" Value="Trung bình" />
                    <asp:ListItem Text="Khó" Value="Khó" />
                </asp:DropDownList>
            </div>

            <div class="col-md-6">
                <label class="form-label small fw-semibold">Hình ảnh món ăn</label>
                <asp:FileUpload
                    ID="fuHinhAnh"
                    runat="server"
                    CssClass="form-control"
                    accept="image/jpeg,image/png,image/webp" />
                <small class="text-muted">
                    Chỉ nhận JPG, PNG hoặc WEBP; tối đa 5 MB.
                </small>
            </div>

            <div class="col-12">
                <label class="form-label small fw-semibold">
                    Mô tả ngắn
                </label>
                <asp:TextBox
                    ID="txtMoTa"
                    runat="server"
                    CssClass="form-control"
                    TextMode="MultiLine"
                    Rows="4"
                    placeholder="Giới thiệu ngắn về món ăn..." />
            </div>

            <div class="col-12">
                <div class="form-check form-switch">
                    <asp:CheckBox
                        ID="chkTrangThai"
                        runat="server"
                        CssClass="form-check-input"
                        Checked="true" />
                    <label class="form-check-label small fw-semibold">
                        Hiển thị món ăn trên website
                    </label>
                </div>
            </div>
        </div>
    </div>

    <div class="admin-card p-4 mb-4">
        <div class="d-flex justify-content-between align-items-center border-bottom pb-3 mb-4">
            <h2 class="h6 fw-bold mb-0">
                <i class="bi bi-basket me-2"></i>Nguyên liệu
            </h2>
        </div>

        <div class="row g-2 align-items-end mb-3">
            <div class="col-md-5">
                <label class="form-label small fw-semibold">Nguyên liệu</label>
                <asp:DropDownList
                    ID="ddlNguyenLieu"
                    runat="server"
                    CssClass="form-select" />
            </div>

            <div class="col-md-3">
                <label class="form-label small fw-semibold">Số lượng</label>
                <asp:TextBox
                    ID="txtSoLuong"
                    runat="server"
                    CssClass="form-control"
                    placeholder="Ví dụ: 500" />
            </div>

            <div class="col-md-2">
                <label class="form-label small fw-semibold">Đơn vị</label>
                <asp:TextBox
                    ID="txtDonVi"
                    runat="server"
                    CssClass="form-control"
                    placeholder="kg, g, ml..." />
            </div>

            <div class="col-md-2">
                <asp:Button
                    ID="btnAddNguyenLieu"
                    runat="server"
                    CssClass="btn btn-outline-primary w-100"
                    Text="Thêm"
                    OnClick="btnAddNguyenLieu_Click"
                    CausesValidation="false" />
            </div>
        </div>

        <asp:GridView
            ID="gvNguyenLieu"
            runat="server"
            AutoGenerateColumns="false"
            CssClass="table table-sm align-middle"
            GridLines="None"
            EmptyDataText="Chưa có nguyên liệu."
            OnRowCommand="gvNguyenLieu_RowCommand">
            <Columns>
                <asp:BoundField
                    DataField="TenNguyenLieu"
                    HeaderText="Nguyên liệu" />

                <asp:BoundField
                    DataField="SoLuong"
                    HeaderText="Số lượng" />

                <asp:BoundField
                    DataField="DonVi"
                    HeaderText="Đơn vị" />

                <asp:TemplateField HeaderText="Thao tác">
                    <ItemTemplate>
                        <asp:LinkButton
                            ID="btnRemoveNguyenLieu"
                            runat="server"
                            CssClass="btn btn-sm btn-outline-danger"
                            CommandName="RemoveIngredient"
                            CommandArgument='<%# Container.DataItemIndex %>'
                            CausesValidation="false"
                            OnClientClick="return confirm('Xóa nguyên liệu này?');">
                            <i class="bi bi-trash"></i>
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <div class="admin-card p-4 mb-4">
        <div class="d-flex justify-content-between align-items-center border-bottom pb-3 mb-4">
            <h2 class="h6 fw-bold mb-0">
                <i class="bi bi-list-ol me-2"></i>Các bước thực hiện
            </h2>
        </div>

        <div class="row g-2 align-items-end mb-3">
            <div class="col-md-2">
                <label class="form-label small fw-semibold">Bước số</label>
                <asp:TextBox
                    ID="txtBuocSo"
                    runat="server"
                    CssClass="form-control"
                    TextMode="Number"
                    min="1" />
            </div>

            <div class="col-md-4">
                <label class="form-label small fw-semibold">Tiêu đề</label>
                <asp:TextBox
                    ID="txtTieuDeBuoc"
                    runat="server"
                    CssClass="form-control"
                    MaxLength="200"
                    placeholder="Ví dụ: Sơ chế nguyên liệu" />
            </div>

            <div class="col-md-4">
                <label class="form-label small fw-semibold">Nội dung</label>
                <asp:TextBox
                    ID="txtMoTaBuoc"
                    runat="server"
                    CssClass="form-control"
                    placeholder="Mô tả chi tiết bước thực hiện..." />
            </div>

            <div class="col-md-2">
                <asp:Button
                    ID="btnAddCongThuc"
                    runat="server"
                    CssClass="btn btn-outline-primary w-100"
                    Text="Thêm bước"
                    OnClick="btnAddCongThuc_Click"
                    CausesValidation="false" />
            </div>
        </div>

        <asp:GridView
            ID="gvCongThuc"
            runat="server"
            AutoGenerateColumns="false"
            CssClass="table table-sm align-middle"
            GridLines="None"
            EmptyDataText="Chưa có bước thực hiện."
            OnRowCommand="gvCongThuc_RowCommand">
            <Columns>
                <asp:BoundField
                    DataField="BuocSo"
                    HeaderText="Bước" />

                <asp:BoundField
                    DataField="TieuDe"
                    HeaderText="Tiêu đề" />

                <asp:BoundField
                    DataField="NoiDung"
                    HeaderText="Nội dung" />

                <asp:TemplateField HeaderText="Thao tác">
                    <ItemTemplate>
                        <asp:LinkButton
                            ID="btnRemoveCongThuc"
                            runat="server"
                            CssClass="btn btn-sm btn-outline-danger"
                            CommandName="RemoveStep"
                            CommandArgument='<%# Container.DataItemIndex %>'
                            CausesValidation="false"
                            OnClientClick="return confirm('Xóa bước này?');">
                            <i class="bi bi-trash"></i>
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <div class="d-flex gap-2 mb-4">
        <asp:Button
            ID="btnSave"
            runat="server"
            CssClass="btn admin-primary px-4"
            Text="Lưu món ăn"
            OnClick="btnSave_Click" />

        <a
            class="btn btn-outline-secondary"
            href="<%= ResolveUrl("~/Admin/QuanLyMonAn.aspx") %>">
            Hủy
        </a>
    </div>
</asp:Content>