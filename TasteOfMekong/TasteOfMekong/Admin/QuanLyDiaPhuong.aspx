<%@ Page
    Title="Quản lý địa phương"
    Language="C#"
    MasterPageFile="~/Admin/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="QuanLyDiaPhuong.aspx.cs"
    Inherits="TasteOfMekong.Admin.QuanLyDiaPhuong" %>

<asp:Content
    ID="TitleContent"
    ContentPlaceHolderID="TitleContent"
    runat="server">
    Quản lý địa phương - TasteOfMekong Admin
</asp:Content>

<asp:Content
    ID="Content"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="d-flex flex-wrap justify-content-between align-items-end gap-3 mb-4">
        <div>
            <h1 class="h4 fw-bold mb-1">Quản lý địa phương</h1>
            <p class="text-muted small mb-0">
                Quản lý các tỉnh, thành phố và hình ảnh địa phương.
            </p>
        </div>
    </div>

    <asp:Literal ID="litMessage" runat="server" />

    <div class="row g-4">
        <div class="col-lg-4">
            <div class="admin-card p-3">
                <h2 class="h6 fw-bold mb-3">
                    <asp:Literal
                        ID="litFormTitle"
                        runat="server"
                        Text="Thêm địa phương mới" />
                </h2>

                <asp:HiddenField
                    ID="hfMaDiaPhuong"
                    runat="server"
                    Value="0" />

                <div class="mb-3">
                    <label
                        for="<%= txtTenDiaPhuong.ClientID %>"
                        class="form-label small fw-semibold">
                        Tên địa phương
                    </label>

                    <asp:TextBox
                        ID="txtTenDiaPhuong"
                        runat="server"
                        CssClass="form-control"
                        MaxLength="150"
                        placeholder="Ví dụ: Cần Thơ, Đồng Tháp..." />

                    <asp:RequiredFieldValidator
                        ID="valTenDiaPhuong"
                        runat="server"
                        ControlToValidate="txtTenDiaPhuong"
                        ErrorMessage="Vui lòng nhập tên địa phương."
                        CssClass="text-danger small"
                        Display="Dynamic" />
                </div>

                <div class="mb-3">
                    <label
                        for="<%= txtMoTa.ClientID %>"
                        class="form-label small fw-semibold">
                        Vùng miền / Mô tả
                    </label>

                    <asp:TextBox
                        ID="txtMoTa"
                        runat="server"
                        CssClass="form-control"
                        TextMode="MultiLine"
                        Rows="4"
                        placeholder="Nhập vùng miền hoặc mô tả địa phương..." />
                </div>

                <div class="mb-3">
                    <label
                        for="<%= fuHinhAnh.ClientID %>"
                        class="form-label small fw-semibold">
                        Hình ảnh
                    </label>

                    <asp:FileUpload
                        ID="fuHinhAnh"
                        runat="server"
                        CssClass="form-control"
                        accept=".jpg,.jpeg,.png,.gif,.webp" />

                    <div class="form-text">
                        Định dạng: JPG, JPEG, PNG, GIF hoặc WEBP.
                    </div>

                    <asp:Image
                        ID="imgCurrent"
                        runat="server"
                        CssClass="img-thumbnail mt-2"
                        Width="120"
                        Height="80"
                        Visible="false" />
                </div>

                <div class="d-flex gap-2">
                    <asp:Button
                        ID="btnSave"
                        runat="server"
                        CssClass="btn admin-primary"
                        Text="Lưu địa phương"
                        OnClick="btnSave_Click" />

                    <asp:Button
                        ID="btnCancel"
                        runat="server"
                        CssClass="btn btn-outline-secondary"
                        Text="Hủy"
                        Visible="false"
                        CausesValidation="false"
                        OnClick="btnCancel_Click" />
                </div>
            </div>
        </div>

        <div class="col-lg-8">
            <div class="admin-card">
                <div class="table-responsive">
                    <asp:Repeater
                        ID="rptLocations"
                        runat="server"
                        OnItemCommand="rptLocations_ItemCommand">

                        <HeaderTemplate>
                            <table class="table table-hover align-middle mb-0">
                                <thead class="table-light">
                                    <tr>
                                        <th class="ps-3">Ảnh</th>
                                        <th>Tên địa phương</th>
                                        <th>Vùng miền / Mô tả</th>
                                        <th class="text-center">Số món ăn</th>
                                        <th class="text-end pe-3">Thao tác</th>
                                    </tr>
                                </thead>
                                <tbody>
                        </HeaderTemplate>

                        <ItemTemplate>
                            <tr>
                                <td class="ps-3">
                                    <asp:Image
                                        ID="imgLocation"
                                        runat="server"
                                        CssClass="rounded"
                                        Width="72"
                                        Height="48"
                                        ImageUrl='<%# ResolveImageUrl(Eval("HinhAnh")) %>'
                                        AlternateText='<%# Encode(Eval("TenDiaPhuong")) %>'
                                        Visible='<%# HasImage(Eval("HinhAnh")) %>' />

                                    <asp:Label
                                        ID="lblNoImage"
                                        runat="server"
                                        CssClass="text-muted small"
                                        Text="Chưa có ảnh"
                                        Visible='<%# !HasImage(Eval("HinhAnh")) %>' />
                                </td>

                                <td class="fw-semibold">
                                    <%# Encode(Eval("TenDiaPhuong")) %>
                                </td>

                                <td class="small text-muted">
                                    <%# Encode(Eval("MoTa")) %>
                                </td>

                                <td class="text-center">
                                    <span class="badge text-bg-light">
                                        <%# Eval("SoLuongMonAn") %>
                                    </span>
                                </td>

                                <td class="text-end pe-3 text-nowrap">
                                    <asp:LinkButton
                                        ID="btnEdit"
                                        runat="server"
                                        CssClass="btn btn-sm btn-outline-primary me-1"
                                        CommandName="Edit"
                                        CommandArgument='<%# Eval("MaDiaPhuong") %>'
                                        CausesValidation="false">
                                        <i class="bi bi-pencil me-1"></i>Sửa
                                    </asp:LinkButton>

                                    <asp:LinkButton
                                        ID="btnDelete"
                                        runat="server"
                                        CssClass="btn btn-sm btn-outline-danger"
                                        CommandName="Delete"
                                        CommandArgument='<%# Eval("MaDiaPhuong") %>'
                                        CausesValidation="false"
                                        OnClientClick="return confirm('Bạn có chắc muốn xóa địa phương này không?');">
                                        <i class="bi bi-trash me-1"></i>Xóa
                                    </asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>

                        <FooterTemplate>
                                </tbody>
                            </table>
                        </FooterTemplate>
                    </asp:Repeater>

                    <asp:Panel
                        ID="pnlEmpty"
                        runat="server"
                        CssClass="text-center text-muted small p-4"
                        Visible="false">
                        Chưa có địa phương nào.
                    </asp:Panel>
                </div>
            </div>
        </div>
    </div>
</asp:Content>