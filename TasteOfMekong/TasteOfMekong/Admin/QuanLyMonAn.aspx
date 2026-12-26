<%@ Page Title="Quản lý món ăn" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="QuanLyMonAn.aspx.cs" Inherits="TasteOfMekong.Admin.QuanLyMonAn" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Quản lý món ăn - TasteOfMekong Admin
</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="d-flex flex-wrap justify-content-between align-items-end gap-3 mb-4">
        <div>
            <h1 class="h4 fw-bold mb-1">Quản lý món ăn</h1>
            <p class="text-muted small mb-0">
                Quản lý danh sách món ăn trên hệ thống.
            </p>
        </div>

        <a class="btn admin-primary" href="<%= ResolveUrl("~/Admin/ThemMonAn.aspx") %>">
            <i class="bi bi-plus-lg me-1"></i>Thêm món ăn
        </a>
    </div>

    <asp:Panel ID="pnlFilter" runat="server" CssClass="admin-card p-3 mb-4">
        <div class="row g-3 align-items-end">
            <div class="col-lg-4 col-md-6">
                <label for="<%= txtKeyword.ClientID %>" class="form-label small fw-semibold">
                    Từ khóa
                </label>
                <asp:TextBox
                    ID="txtKeyword"
                    runat="server"
                    CssClass="form-control"
                    placeholder="Tên món ăn hoặc mô tả..." />
            </div>

            <div class="col-lg-2 col-md-6">
                <label for="<%= ddlDanhMuc.ClientID %>" class="form-label small fw-semibold">
                    Danh mục
                </label>
                <asp:DropDownList
                    ID="ddlDanhMuc"
                    runat="server"
                    CssClass="form-select" />
            </div>

            <div class="col-lg-2 col-md-6">
                <label for="<%= ddlDiaPhuong.ClientID %>" class="form-label small fw-semibold">
                    Địa phương
                </label>
                <asp:DropDownList
                    ID="ddlDiaPhuong"
                    runat="server"
                    CssClass="form-select" />
            </div>

            <div class="col-lg-2 col-md-6">
                <label for="<%= ddlTrangThai.ClientID %>" class="form-label small fw-semibold">
                    Trạng thái
                </label>
                <asp:DropDownList
                    ID="ddlTrangThai"
                    runat="server"
                    CssClass="form-select">
                    <asp:ListItem Text="Tất cả trạng thái" Value="" />
                    <asp:ListItem Text="Đang hiển thị" Value="1" />
                    <asp:ListItem Text="Đang ẩn" Value="0" />
                </asp:DropDownList>
            </div>

            <div class="col-lg-2 col-md-12">
                <asp:Button
                    ID="btnFilter"
                    runat="server"
                    CssClass="btn btn-outline-secondary w-100"
                    Text="Lọc danh sách"
                    OnClick="btnFilter_Click" />
            </div>
        </div>
    </asp:Panel>

    <asp:Literal ID="litMessage" runat="server" />

    <div class="admin-card">
        <div class="table-responsive">
            <asp:GridView
                ID="gvMonAn"
                runat="server"
                AutoGenerateColumns="false"
                CssClass="table table-hover align-middle mb-0"
                GridLines="None"
                AllowPaging="true"
                PageSize="10"
                EmptyDataText="Không tìm thấy món ăn phù hợp."
                OnPageIndexChanging="gvMonAn_PageIndexChanging"
                OnRowCommand="gvMonAn_RowCommand">
                <HeaderStyle CssClass="table-light" />
                <PagerStyle CssClass="pagination-row" />

                <Columns>
                    <asp:TemplateField HeaderText="Ảnh">
                        <ItemStyle Width="90px" />
                        <ItemTemplate>
                            <asp:Image
                                ID="imgMonAn"
                                runat="server"
                                CssClass="rounded"
                                Width="64"
                                Height="64"
                                ImageUrl='<%# ResolveImageUrl(Eval("HinhAnh")) %>'
                                AlternateText='<%# Server.HtmlEncode(Convert.ToString(Eval("TenMonAn"))) %>' />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Tên món ăn">
                        <ItemTemplate>
                            <div class="fw-semibold">
                                <%# Server.HtmlEncode(Convert.ToString(Eval("TenMonAn"))) %>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Địa phương">
                        <ItemTemplate>
                            <span class="small text-muted">
                                <%# Server.HtmlEncode(Convert.ToString(Eval("TenDiaPhuong"))) %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Danh mục">
                        <ItemTemplate>
                            <span class="small text-muted">
                                <%# Server.HtmlEncode(Convert.ToString(Eval("TenDanhMuc"))) %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:BoundField
                        DataField="DoKho"
                        HeaderText="Độ khó"
                        ItemStyle-CssClass="small" />

                    <asp:BoundField
                        DataField="LuotThich"
                        HeaderText="Lượt thích"
                        ItemStyle-CssClass="small" />

                    <asp:TemplateField HeaderText="Trạng thái">
                        <ItemTemplate>
                            <span class='<%# Convert.ToBoolean(Eval("TrangThai")) ? "admin-status-visible small fw-semibold" : "admin-status-hidden small fw-semibold" %>'>
                                <%# Convert.ToBoolean(Eval("TrangThai")) ? "Hiển thị" : "Đang ẩn" %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Thao tác">
                        <ItemStyle CssClass="text-nowrap" />
                        <ItemTemplate>
                            <a
                                class="btn btn-sm btn-outline-primary me-1"
                                href='<%# ResolveUrl("~/Admin/ThemMonAn.aspx?id=" + Eval("MaMonAn")) %>'>
                                <i class="bi bi-pencil me-1"></i>Sửa
                            </a>

                            <asp:LinkButton
                                ID="btnToggleTrangThai"
                                runat="server"
                                CssClass="btn btn-sm btn-outline-warning me-1"
                                CommandName="ToggleTrangThai"
                                CommandArgument='<%# Eval("MaMonAn") %>'
                                CausesValidation="false">
                                <%# Convert.ToBoolean(Eval("TrangThai")) ? "Tắt" : "Bật" %>
                            </asp:LinkButton>

                            <asp:LinkButton
                                ID="btnDeleteMonAn"
                                runat="server"
                                CssClass="btn btn-sm btn-outline-danger"
                                CommandName="DeleteMonAn"
                                CommandArgument='<%# Eval("MaMonAn") %>'
                                CausesValidation="false"
                                OnClientClick="return confirm('Bạn có chắc muốn xóa món ăn này không?');">
                                <i class="bi bi-trash me-1"></i>Xóa
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>