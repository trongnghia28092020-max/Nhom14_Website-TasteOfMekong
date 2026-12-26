<%@ Page
    Title="Quản lý bình luận"
    Language="C#"
    MasterPageFile="~/Admin/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="QuanLyBinhLuan.aspx.cs"
    Inherits="TasteOfMekong.Admin.QuanLyBinhLuan" %>

<asp:Content
    ID="TitleContent"
    ContentPlaceHolderID="TitleContent"
    runat="server">
    Quản lý bình luận - TasteOfMekong Admin
</asp:Content>

<asp:Content
    ID="Content"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="d-flex flex-wrap justify-content-between align-items-end gap-3 mb-4">
        <div>
            <h1 class="h4 fw-bold mb-1">Quản lý bình luận</h1>
            <p class="text-muted small mb-0">
                Duyệt, ẩn hoặc xóa bình luận của người dùng.
            </p>
        </div>
    </div>

    <asp:Literal ID="litMessage" runat="server" />

    <asp:Panel
        ID="pnlFilter"
        runat="server"
        CssClass="admin-card p-3 mb-4">

        <div class="row g-3 align-items-end">
            <div class="col-lg-6 col-md-6">
                <label
                    for="<%= txtSearch.ClientID %>"
                    class="form-label small fw-semibold">
                    Tìm kiếm
                </label>

                <asp:TextBox
                    ID="txtSearch"
                    runat="server"
                    CssClass="form-control"
                    placeholder="Tìm theo nội dung hoặc tên món ăn..." />
            </div>

            <div class="col-lg-3 col-md-3">
                <label
                    for="<%= ddlFilter.ClientID %>"
                    class="form-label small fw-semibold">
                    Trạng thái
                </label>

                <asp:DropDownList
                    ID="ddlFilter"
                    runat="server"
                    CssClass="form-select">
                    <asp:ListItem Text="Tất cả" Value="all" />
                    <asp:ListItem Text="Chờ duyệt" Value="pending" />
                    <asp:ListItem Text="Đã duyệt" Value="approved" />
                    <asp:ListItem Text="Ẩn" Value="hidden" />
                </asp:DropDownList>
            </div>

            <div class="col-lg-3 col-md-3">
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
                ID="rptComments"
                runat="server"
                OnItemCommand="rptComments_ItemCommand">

                <HeaderTemplate>
                    <table class="table table-hover align-middle mb-0">
                        <thead class="table-light">
                            <tr>
                                <th class="ps-3">Người dùng</th>
                                <th>Món ăn</th>
                                <th>Nội dung</th>
                                <th>Ngày tạo</th>
                                <th>Trạng thái</th>
                                <th class="text-end pe-3">Thao tác</th>
                            </tr>
                        </thead>
                        <tbody>
                </HeaderTemplate>

                <ItemTemplate>
                    <tr>
                        <td class="ps-3 fw-semibold small">
                            <%# Encode(Eval("HoTen")) %>
                        </td>

                        <td class="small">
                            <%# Encode(Eval("TenMonAn")) %>
                        </td>

                        <td
                            class="small text-muted"
                            style="max-width: 320px; white-space: normal;">
                            <%# Encode(Eval("NoiDung")) %>
                        </td>

                        <td class="small text-muted">
                            <%# Convert.ToDateTime(Eval("NgayBinhLuan"))
                                .ToString("dd/MM/yyyy HH:mm") %>
                        </td>

                        <td>
                            <span class='<%# Convert.ToBoolean(Eval("TrangThai"))
                                ? "admin-status-visible small fw-semibold"
                                : "admin-status-pending small fw-semibold" %>'>
                                <%# Convert.ToBoolean(Eval("TrangThai"))
                                    ? "Đã duyệt"
                                    : "Chờ duyệt / Đã ẩn" %>
                            </span>
                        </td>

                        <td class="text-end pe-3 text-nowrap">
                            <asp:LinkButton
                                ID="btnApprove"
                                runat="server"
                                CssClass="btn btn-sm btn-outline-success me-1"
                                CommandName="Approve"
                                CommandArgument='<%# Eval("MaBinhLuan") %>'
                                CausesValidation="false"
                                Visible='<%# !Convert.ToBoolean(Eval("TrangThai")) %>'>
                                <i class="bi bi-check-lg me-1"></i>Duyệt
                            </asp:LinkButton>

                            <asp:LinkButton
                                ID="btnHide"
                                runat="server"
                                CssClass="btn btn-sm btn-outline-warning me-1"
                                CommandName="Hide"
                                CommandArgument='<%# Eval("MaBinhLuan") %>'
                                CausesValidation="false"
                                Visible='<%# Convert.ToBoolean(Eval("TrangThai")) %>'>
                                <i class="bi bi-eye-slash me-1"></i>Ẩn
                            </asp:LinkButton>

                            <asp:LinkButton
                                ID="btnDelete"
                                runat="server"
                                CssClass="btn btn-sm btn-outline-danger"
                                CommandName="Delete"
                                CommandArgument='<%# Eval("MaBinhLuan") %>'
                                CausesValidation="false"
                                OnClientClick="return confirm('Bạn có chắc muốn xóa bình luận này không?');">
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
                Không tìm thấy bình luận nào.
            </asp:Panel>
        </div>
    </div>
</asp:Content>