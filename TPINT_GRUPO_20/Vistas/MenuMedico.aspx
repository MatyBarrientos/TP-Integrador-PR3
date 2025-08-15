<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MenuMedico.aspx.cs" Inherits="Vistas.MenuMedico" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Clínica Privada Argentina</title>
    <link rel="stylesheet" href="/Estilos/EstiloMenuMedico.css" />
    <link href='https://unpkg.com/boxicons@2.1.4/css/boxicons.min.css' rel='stylesheet' />
</head>
<body>
    <!-- HEADER BOX -->
    <header class="header-box">
        <div>
            <asp:Label ID="lblNombreUsuario" runat="server" ></asp:Label>
        </div>
        <div>
            <h1>Clínica Privada Argentina</h1>
        </div>
        <div></div>
    </header>

    <!-- MAIN CONTENT -->
    <main class="main-content">
        <form id="form1" runat="server">
            <section class="box-login">

                <div class="form-header">
                    <h1 class="title-admin">Menú del Médico</h1>
                </div>

                <div class="filtro-fila">
                    <asp:TextBox ID="txtDNI" runat="server" CssClass="input-filtro" placeholder="Filtrar por DNI" />
                    <asp:Button ID="btnApellido" runat="server" Text="Buscar" CssClass="btn-submit" OnClick="btnApellido_Click" />
                    <asp:Button ID="btnTodos" runat="server" Text="Ver todos los Pacientes" CssClass="btn-submit" OnClick="btnTodos_Click" />
                    <asp:Button ID="btnCambioPassword" runat="server" OnClick="btnCambioPassword_Click" CssClass="btn-submit" Text="Cambiar Password" />
                    <asp:RequiredFieldValidator ID="rfvApellido" runat="server" ControlToValidate="txtDNI" ErrorMessage="Ingrese un DNI" ValidationGroup="Grupo1" Visible="False">*</asp:RequiredFieldValidator>
                </div>

                <div class="grid-container">
                    <asp:GridView ID="gvTurnos" runat="server" AutoGenerateColumns="False" OnRowCommand="gvTurnos_RowCommand" OnRowDataBound="gvTurnos_RowDataBound" DataKeyNames="ID_TURNO_T" OnPageIndexChanging="gvTurnos_PageIndexChanging">
                        <Columns>
                            <asp:TemplateField HeaderText="Turno">
                                <EditItemTemplate>
                                    <asp:Label ID="eit_lbl_turno" runat="server" Text='<%# Bind("ID_TURNO_T") %>'></asp:Label>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="it_lbl_turno" runat="server" Text='<%# Bind("ID_TURNO_T") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Fecha">
                                <EditItemTemplate>
                                    <asp:Label ID="eit_lbl_fecha" runat="server" Text='<%# Bind("FECHA_T") %>'></asp:Label>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="it_lbl_fecha" runat="server" Text='<%# Bind("FECHA_T") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Hora">
                                <EditItemTemplate>
                                    <asp:Label ID="eit_lbl_hora" runat="server" Text='<%# Bind("HORA_T") %>'></asp:Label>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="it_lbl_hora" runat="server" Text='<%# Bind("HORA_T") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Nombre">
                                <EditItemTemplate>
                                    <asp:Label ID="eit_lbl_nombre" runat="server" Text='<%# Bind("NOMBRE_PAC") %>'></asp:Label>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="it_lbl_nombre" runat="server" Text='<%# Bind("NOMBRE_PAC") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Apellido">
                                <EditItemTemplate>
                                    <asp:Label ID="eit_lbl_apellido" runat="server" Text='<%# Bind("APELLIDO_PAC") %>'></asp:Label>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="it_lbl_apellido" runat="server" Text='<%# Bind("APELLIDO_PAC") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="DNI">
                                <ItemTemplate>
                                    <asp:Label ID="lblDNI" runat="server" Text='<%# Eval("DNI_PAC") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Asistencia">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnAsistencia" runat="server"
                                        CommandName="asistencia"
                                        CommandArgument='<%# Eval("ID_TURNO_T") %>'
                                        Text='<%# Convert.ToBoolean(Eval("ASISTENCIA_T")) ? "Presente" : "Ausente" %>'
                                        ForeColor='<%# Convert.ToBoolean(Eval("ASISTENCIA_T")) ? System.Drawing.Color.Green : System.Drawing.Color.Red %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                
                            <asp:TemplateField HeaderText="Observacion">
                                <ItemTemplate>

                            <div class="contenedor-observacion">
                                    <asp:TextBox ID="txtObservacion" runat="server" Text='<%# Bind("OBSERVACION_T") %>' MaxLength="100" Width="90%" CssClass="textbox-observacion" TextMode="MultiLine"/>
                                    <asp:Button ID="btnGuardarObs" runat="server" Text="Guardar" CommandName="guardarObservacion" CommandArgument='<%# Eval("ID_TURNO_T") %>' CssClass="btn-guardar-observacion"/>
                            </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
                    <div class="filtro-fila">
                    <asp:Label ID="lblMjs" runat="server" Visible="False"></asp:Label>

                    <asp:Label ID="lblPassword" runat="server" Visible="False">Ingrese nuevo password</asp:Label>
                    <asp:TextBox ID="txtbPassword" runat="server" Visible="False" CssClass="input-filtro"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtbPassword" ErrorMessage="Ingrese Password" ValidationGroup="Grupo2" Visible="False">*</asp:RequiredFieldValidator>

                    <asp:Label ID="lblRePassword" runat="server" Visible="False">Repita password</asp:Label>
                    <asp:TextBox ID="txtbRePassword" runat="server" Visible="False" CssClass="input-filtro"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvRePassword" runat="server" ControlToValidate="txtbRePassword" ErrorMessage="Ingrese Password (Confirmación)" ValidationGroup="Grupo2" Visible="False">*</asp:RequiredFieldValidator>
                    <asp:CompareValidator ID="cvPasswords" runat="server" ControlToCompare="txtbRePassword" ControlToValidate="txtbPassword" ErrorMessage="Las contraseñas deber ser iguales" ValidationGroup="Grupo2">*</asp:CompareValidator>

                    </div>

                    <div class="boton-confirmar-password">
                    <asp:Button ID="btnConfirmar" runat="server" OnClick="btnConfirmar_Click" Text="Realizar cambio" Visible="False" CssClass="btn-submit"/>
                    <asp:ValidationSummary ID="vs1" runat="server" ValidationGroup="Grupo1" />
                    <asp:ValidationSummary ID="vs2" runat="server" ValidationGroup="Grupo2" Visible="False" />
                    </div>



                <div class="boton-cerrar-sesion">
                    <asp:Button ID="btnCerrarSesion" runat="server" CssClass="btn-submit" OnClick="btnCerrarSesion_Click" Text="Cerrar Sesión" />
                </div>
            </section>
        </form>
    </main>

    <!-- FOOTER BOX -->
    <footer class="footer-box">
        <p>&copy; 2025 Clínica Privada Argentina.</p>
    </footer>
</body>
</html>
