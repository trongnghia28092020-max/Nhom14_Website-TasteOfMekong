<%@ Page
    Title="Quản lý tài khoản"
    Language="C#"
    MasterPageFile="~/Admin/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="QuanLyTaiKhoan.aspx.cs"
    Inherits="TasteOfMekong.Admin.QuanLyTaiKhoan" %>

<asp:Content
    ID="TitleContent"
    ContentPlaceHolderID="TitleContent"
    runat="server">
    Quản lý tài khoản - TasteOfMekong Admin
</asp:Content>

<asp:Content
    ID="Content"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="d-flex flex-wrap justify-content-between align-items-end gap-3 mb-4">
        <div>
            <h1 class="h4 fw-bold mb-1">Quản lý tài khoản</h1>
            <p class="text-muted small mb-0">
                Quản lý vai trò và trạng thái tài khoản người dùng.
            </p>
        </div>
    </div>

    <asp:Literal ID="litMessage" runat="server" />

    <asp:Panel
        ID="pnlFilter"
        runat="server"
        CssClass="admin-card p-3 mb-4">

        <div class="row g-3 align-items-end">
            <div class="col-lg-5 col-md-6">
                <label
                    for="<%= txtSearch.ClientID %>"
                    class="form-label small fw-semibold">
                    Tìm kiếm
                </label>

                <asp:TextBox
                    ID="txtSearch"
                    runat="server"
                    CssClass="form-control"
                    placeholder="Tìm theo họ tên hoặc email..." />
            </div>

            <div class="col-lg-2 col-md-3">
                <label
                    for="<%= ddlVaiTro.ClientID %>"
                    class="form-label small fw-semibold">
                    Vai trò
                </label>

                <asp:DropDownList
                    ID="ddlVaiTro"
                    runat="server"
                    CssClass="form-select">
                    <asp:ListItem Text="Tất cả vai trò" Value="" />
                    <asp:ListItem Text="Admin" Value="Admin" />
                    <asp:ListItem Text="User" Value="User" />
                </asp:DropDownList>
            </div>

            <div class="col-lg-2 col-md-3">
                <label
                    for="<%= ddlTrangThai.ClientID %>"
                    class="form-label small fw-semibold">
                    Trạng thái
                </label>

                <asp:DropDownList
                    ID="ddlTrangThai"
                    runat="server"
                    CssClass="form-select">
                    <asp:ListItem Text="Tất cả trạng thái" Value="" />
                    <asp:ListItem Text="Đang hoạt động" Value="1" />
                    <asp:ListItem Text="Đã khóa" Value="0" />
                </asp:DropDownList>
            </div>

            <div class="col-lg-3 col-md-12">
                <asp:Button
                    ID="btnFilter"
                    runat="server"
                    CssClass="btn admin-primary w-100"
                    Text="Lọc danh sách"
                    OnClick="btnFilter_Click" />
            </div>
        </div>
    </asp:Panel>

    <div class="admin-card">
        <div class="table-responsive">
            <asp:Repeater
                ID="rptAccounts"
                runat="server"
                OnItemCommand="rptAccounts_ItemCommand">

                <HeaderTemplate>
                    <table class="table table-hover align-middle mb-0">
                        <thead class="table-light">
                            <tr>
                                <th class="ps-3">Họ tên</th>
                                <th>Email</th>
                                <th>Vai trò</th>
                                <th>Ngày tạo</th>
                                <th>Trạng thái</th>
                                <th class="text-end pe-3">Thao tác</th>
                            </tr>
                        </thead>
                        <tbody>
                </HeaderTemplate>

                <ItemTemplate>
                    <tr>
                        <td class="ps-3 fw-semibold">
                            <%# Encode(Eval("HoTen")) %>

                            <asp:Label
                                ID="lblCurrentAccount"
                                runat="server"
                                CssClass="badge text-bg-info ms-1"
                                Text="Tài khoản hiện tại"
                                Visible='<%# IsCurrentAccount(Eval("MaTaiKhoan")) %>' />
                        </td>

                        <td class="small text-muted">
                            <%# Encode(Eval("Email")) %>
                        </td>

                        <td>
                            <span class='<%# Convert.ToString(Eval("VaiTro")) == "Admin"
                                ? "badge bg-dark"
                                : "badge bg-light text-dark border" %>'>
                                <%# Encode(Eval("VaiTro")) %>
                            </span>
                        </td>

                        <td class="small text-muted">
                            <%# Convert.ToDateTime(Eval("NgayTao")).ToString("dd/MM/yyyy HH:mm") %>
                        </td>

                        <td>
                            <span class='<%# Convert.ToBoolean(Eval("TrangThai"))
                                ? "admin-status-visible small fw-semibold"
                                : "admin-status-hidden small fw-semibold" %>'>
                                <%# Convert.ToBoolean(Eval("TrangThai"))
                                    ? "Hoạt động"
                                    : "Đã khóa" %>
                            </span>
                        </td>

                        <td class="text-end pe-3 text-nowrap">
                            <asp:LinkButton
                                ID="btnToggleRole"
                                runat="server"
                                CssClass="btn btn-sm btn-outline-primary me-1"
                                CommandName="ToggleRole"
                                CommandArgument='<%# Eval("MaTaiKhoan") %>'
                                CausesValidation="false"
                                OnClientClick="return confirm('Bạn có chắc muốn đổi vai trò tài khoản này không?');">
                                <%# Convert.ToString(Eval("VaiTro")) == "Admin"
                                    ? "Hạ xuống User"
                                    : "Đổi thành Admin" %>
                            </asp:LinkButton>

                            <asp:LinkButton
                                ID="btnToggleStatus"
                                runat="server"
                                CssClass='<%# Convert.ToBoolean(Eval("TrangThai"))
                                    ? "btn btn-sm btn-outline-danger"
                                    : "btn btn-sm btn-outline-success" %>'
                                CommandName="ToggleStatus"
                                CommandArgument='<%# Eval("MaTaiKhoan") %>'
                                CausesValidation="false"
                                OnClientClick="return confirm('Bạn có chắc muốn thay đổi trạng thái tài khoản này không?');">
                                <%# Convert.ToBoolean(Eval("TrangThai"))
                                    ? "Khóa"
                                    : "Mở khóa" %>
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
                Không tìm thấy tài khoản nào.
            </asp:Panel>
        </div>
    </div>
</asp:Content>