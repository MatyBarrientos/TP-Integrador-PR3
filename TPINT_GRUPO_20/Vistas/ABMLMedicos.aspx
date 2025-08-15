<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ABMLMedicos.aspx.cs" Inherits="Vistas.ABMLMedicos" EnableEventValidation="false" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <link rel="stylesheet" href="/Estilos/EstiloABMLMedicos.css" /> <%-- Asegúrate de que esta ruta sea correcta --%>
    <title>Gestión de Médicos - Clínica Privada Argentina</title>
</head>
<body>

    <header class="header-box">
        <div>
            <asp:Label ID="lblNombreUsuario" runat="server"></asp:Label>
        </div>
        <div>
            <h1>Clínica Privada Argentina</h1>
        </div>
        <div>
            <%-- Puedes agregar contenido adicional aquí si es necesario --%>
        </div>
    </header>

    <main class="main-content">
        <form id="form1" runat="server">
            <section class="filtro-box">
                <h2 class="titulo-seccion">Gestión de Médicos</h2>
                <div class="filtro-form">
                    <div class="filtro-legajo"> <%-- Clase para el contenedor del filtro por legajo --%>
                        <asp:TextBox ID="txtLegajo" runat="server" OnTextChanged="txtLegajo_TextChanged" CssClass="input-filtro" placeholder="Filtrar por Legajo"></asp:TextBox> <%-- Clase para el TextBox --%>
                        <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" OnClick="btnFiltrar_Click" CssClass="btn-filtrar" /> <%-- Clase para el botón filtrar --%>
                        <asp:Label ID="lblMsj" runat="server" CssClass="mensaje-label"></asp:Label> <%-- Clase para mensajes --%>
                    </div>
                    <asp:Button ID="btnMostrarTodos" runat="server" CssClass="btn-mostrar" OnClick="btnMostrarTodos_Click" Text="Ver todos los Médicos" /> <%-- Clase para el botón mostrar todos --%>
                    <asp:Button ID="btnMostrarActivos" runat="server" CssClass="btn-mostrar" OnClick="btnMostrarTodosActivos_Click" Text="Ver Activos" /> <%-- Clase para el botón mostrar todos --%>

                                <br />
                    <br />

                                <section class="acciones-box"> <%-- Contenedor para botones de acción inferiores --%>
                <asp:Label ID="lblMedico" runat="server"></asp:Label>
                <asp:Button ID="btnXLS" runat="server" Text="Exportar a Excel" CssClass="btn-mostrar" OnClick="btnXLS_Click" /> <%-- Clase para el botón de exportar --%>
                <asp:ValidationSummary ID="vsMedicos" runat="server" ValidationGroup="Grupo1" />
            </section>
                    <div>
                        <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/Index.aspx" CssClass="btn-volver">Volver</asp:HyperLink> <%-- Clase para el botón volver --%>
                    </div>
                </div>
            </section>

            <section class="scrollable-grilla">
                <div class="grilla-box">
                    <%-- ¡CORRECCIÓN IMPORTANTE: ID y runat="server" para gvMedicos! --%>
                    <asp:GridView ID="gvMedicos" runat="server" AllowPaging="True" OnRowCommand="gvMedicos_RowCommand" CausesValidation="true" AutoGenerateEditButton="True" CellPadding="4" ForeColor="#333333" GridLines="None" AutoGenerateColumns="False"
                        CssClass="grilla-style"
                        OnRowCancelingEdit="gvMedicos_RowCancelingEdit" OnRowDataBound="gvMedicos_RowDataBound" OnRowDeleting="gvMedicos_RowDeleting" OnRowEditing="gvMedicos_RowEditing" OnRowUpdating="gvMedicos_RowUpdating" OnPageIndexChanging="gvMedicos_PageIndexChanging">
                        <AlternatingRowStyle BackColor="White" />
                        <Columns>
                            <asp:TemplateField HeaderText="Legajo">
                                <EditItemTemplate>
                                    <asp:Label ID="eit_Legajo" runat="server" Text='<%# Bind("LEGAJO_MED") %>'></asp:Label>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="it_lbl_Legajo" runat="server" Text='<%# Bind("LEGAJO_MED") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="DNI">
                                <EditItemTemplate>
                                    <asp:Label ID="eit_lbl_DNI" runat="server" Text='<%# Bind("DNI_MED") %>'></asp:Label>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="it_lbl_DNI" runat="server" Text='<%# Bind("DNI_MED") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Nombre">
                                <EditItemTemplate>
                                    <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="eit_txtb_Nombre" ErrorMessage="Nombre requerido" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                    <asp:TextBox ID="eit_txtb_Nombre" runat="server" Text='<%# Bind("NOMBRE_MED") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="it_lbl_Nombre" runat="server" Text='<%# Bind("NOMBRE_MED") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Apellido">
                                <EditItemTemplate>
                                    <asp:RequiredFieldValidator ID="rffApellido" runat="server" ControlToValidate="eit_txtb_Apellido" ErrorMessage="Apellido requerido" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                    <asp:TextBox ID="eit_txtb_Apellido" runat="server" Text='<%# Bind("APELLIDO_MED") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="it_lbl_Apellido" runat="server" Text='<%# Bind("APELLIDO_MED") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sexo">
                                <EditItemTemplate>
                                    <asp:RequiredFieldValidator ID="rfvSexo" runat="server" ControlToValidate="eit_txtb_Sexo" ErrorMessage="Sexo requerido" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                    <asp:TextBox ID="eit_txtb_Sexo" runat="server" Text='<%# Bind("SEXO_MED") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="it_lbl_Sexo" runat="server" Text='<%# Bind("SEXO_MED") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Telefono">
                                <EditItemTemplate>
                                    <asp:RequiredFieldValidator ID="rfvTelefono" runat="server" ControlToValidate="eit_txtb_Tel" ErrorMessage="Ingrese teléfono" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                    <asp:TextBox ID="eit_txtb_Tel" runat="server" Text='<%# Bind("TELEFONO_MED") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="it_lbl_Tel" runat="server" Text='<%# Bind("TELEFONO_MED") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Nacionalidad">
                                <EditItemTemplate>
                                    <asp:RequiredFieldValidator ID="rfvNacionalidad" runat="server" ControlToValidate="eit_txtb_Nacionalidad" ErrorMessage="Ingrese nacionalidad" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                    <asp:TextBox ID="eit_txtb_Nacionalidad" runat="server" Text='<%# Bind("NACIONALIDAD_MED") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="it_lbl_Nacionalidad" runat="server" Text='<%# Bind("NACIONALIDAD_MED") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Fecha de Nacimiento">
                                <EditItemTemplate>
                                    <asp:RequiredFieldValidator ID="rfvFechaN" runat="server" ControlToValidate="eit_txtb_FnD" ErrorMessage="Ingrese fecha" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                    <asp:TextBox ID="eit_txtb_FnD" runat="server" Text='<%# Bind("FECHA_NAC_MED","{0:dd/MM/yyyy}") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="it_lbl_FdN" runat="server" Text='<%# Bind("FECHA_NAC_MED","{0:dd/MM/yyyy}") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Dirección">
                                <EditItemTemplate>
                                    <asp:RequiredFieldValidator ID="rfvDire" runat="server" ControlToValidate="eit_txtb_Direcc" ErrorMessage="Ingrese dirección" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                    <asp:TextBox ID="eit_txtb_Direcc" runat="server" Text='<%# Bind("DIRECCION_MED") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="it_lbl_Direc" runat="server" Text='<%# Bind("DIRECCION_MED") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Provincia">
                                <EditItemTemplate>
                                    <asp:RequiredFieldValidator ID="rfvProvincia" runat="server" ControlToValidate="eit_ddl_provincia" ErrorMessage="Seleccione provincia" InitialValue="0" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                    <asp:DropDownList ID="eit_ddl_provincia" runat="server" AutoPostBack="True" OnSelectedIndexChanged="eit_ddl_provincia_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="it_lbl_Provincia" runat="server" Text='<%# Bind("NOMBRE_PROV") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Localidad">
                                <EditItemTemplate>
                                    <asp:RequiredFieldValidator ID="rfvLocalidades" runat="server" ControlToValidate="eit_ddl_localidades" ErrorMessage="Seleccione localidad" InitialValue="0" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                    <asp:DropDownList ID="eit_ddl_localidades" runat="server">
                                    </asp:DropDownList>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="it_lbl_Localidad" runat="server" Text='<%# Bind("NOMBRE_LOC") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Mail">
                                <EditItemTemplate>
                                    <asp:RequiredFieldValidator ID="rfvMail" runat="server" ControlToValidate="eit_txtb_mail" ErrorMessage="ingrese mail" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="revMail" runat="server" ControlToValidate="eit_txtb_mail" ErrorMessage="debe ser un mail" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ValidationGroup="Grupo1">*</asp:RegularExpressionValidator>
                                    <asp:TextBox ID="eit_txtb_mail" runat="server" Text='<%# Bind("MAIL_MED") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="it_lbl_mail" runat="server" Text='<%# Bind("MAIL_MED") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Especialidad">
                                <EditItemTemplate>
                                    <asp:Label ID="eit_lbl_Especialiad" runat="server" Text='<%# Bind("NOMBRE_ESP") %>'></asp:Label>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="it_lbl_Especialiad" runat="server" Text='<%# Bind("NOMBRE_ESP") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ID Usuario">
                                <EditItemTemplate>
                                    <asp:Label ID="eit_lbl_IDUser" runat="server" Text='<%# Bind("ID_USER_MED") %>'></asp:Label>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="it_lbl_IDUser" runat="server" Text='<%# Bind("ID_USER_MED") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Cambiar estado">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnCambiarEstado" runat="server"
                                        CommandName="CambiarEstado"
                                        CommandArgument='<%# Eval("LEGAJO_MED") %>'
                                        Text='<%# Convert.ToBoolean(Eval("ACTIVO_MED")) ? "Baja" : "Alta" %>'
                                        ForeColor='<%# System.Drawing.Color.Black %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <EditRowStyle BackColor="#7C6F57" />
                        <FooterStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="#666666" ForeColor="White" HorizontalAlign="Center" />
                        <RowStyle BackColor="#E3EAEB" />
                        <SelectedRowStyle BackColor="#C5BBAF" Font-Bold="True" ForeColor="#333333" />
                        <SortedAscendingCellStyle BackColor="#F8FAFA" />
                        <SortedAscendingHeaderStyle BackColor="#246B61" />
                        <SortedDescendingCellStyle BackColor="#D4DFE1" />
                        <SortedDescendingHeaderStyle BackColor="#15524A" />
                    </asp:GridView>
                </div>
                <div class="grilla-box">
                    <%-- ¡CORRECCIÓN IMPORTANTE: ID y runat="server" para gvMedicos! --%>
    
</div>
            </section>


        </form>
    </main>

    <footer class="footer-box">
        <p>&copy; 2025 Clínica Privada Argentina.</p>
    </footer>

</body>
</html>