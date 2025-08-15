<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AltaPacientes.aspx.cs" Inherits="Vistas.AltaPacientes" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <link rel="stylesheet" href="/Estilos/EstiloAltaPaciente.css" />
    <title>Alta Paciente - Clínica Privada Argentina</title>
</head>
<body>
    <!-- HEADER BOX -->
    <header  class="header-box">
        <div>
            <asp:Label ID="lblNombreUsuario" runat="server" ></asp:Label>
        </div>
        <div>
            <h1>Clínica Privada Argentina</h1>
        </div>
        <div>
            <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/Index.aspx" CssClass="btnVolver">Volver</asp:HyperLink>
        </div>
    </header>
    <!-- FORMULARIO ALTA PACIENTE -->
    <main class="main-content">
        <form id="form1" runat="server">
            <div class="form-content">
                <div class="form-datos">
                    <!-- SECCION DATOS PERSONALES (NOMBRE, DNI, FECHA DE NAC, SEXO) -->
                    <section class="form-section">
                                <h2>Datos Personales:</h2>
                                <!-- GRUPO NOMBRE -->
                                <div class="form-group">
                                    <h4>Nombre Completo:</h4>
                                    <div class="form-nombre">
                                        <div>
                                            <asp:TextBox ID="txt_nombre" runat="server" CssClass="input-field"></asp:TextBox>
                                            <div class="form-validator">
                                                <p>Nombre</p>
                                                <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txt_nombre" ErrorMessage="Nombre requerido" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                            </div>
                                        </div>  
                                        <div>
                                            <asp:TextBox ID="txt_apellido" runat="server" CssClass="input-field"></asp:TextBox>
                                            <div class="form-validator">
                                                <p>Apellido</p>
                                                <asp:RequiredFieldValidator ID="rfvApellido" runat="server" ControlToValidate="txt_apellido" ErrorMessage="Apellido requerida" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                             </div>

                                        </div>
                                    </div>
                                </div>
                                <!-- GRUPO DNI -->
                                <div class="form-group">
                                    <div class="form-validator">
                                        <h4>DNI:</h4>
                                        <asp:RequiredFieldValidator ID="rfvDNI" runat="server" ControlToValidate="txt_dni" ErrorMessage="DNI  requerido" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="revDNI" runat="server" ControlToValidate="txt_dni" ErrorMessage="Ingrese un DNI valido" ValidationExpression="^\d{7,8}$" ValidationGroup="Grupo1">*</asp:RegularExpressionValidator>
                                    </div>
                                    <asp:TextBox ID="txt_dni" runat="server" CssClass="input-field"></asp:TextBox>
                                </div>
                                <!-- GRUPO FECHA DE NAC -->
                                <div class="form-group">
                                    <div class="form-validator">
                                        <h4>Fecha de Nacimiento:</h4>
                                        <asp:RequiredFieldValidator ID="rfvFecha" runat="server" ControlToValidate="txt_fechaNac" ErrorMessage="Ingrese Fecha" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="revFecha" runat="server" ControlToValidate="txt_fechaNac" ErrorMessage="Formato AAAA-MM-DD" ValidationExpression="\d{4}-(0[1-9]|1[0-2])-(0[1-9]|[12]\d|3[01])$" ValidationGroup="Grupo1">*</asp:RegularExpressionValidator>
                                    </div>
                                    <asp:TextBox ID="txt_fechaNac" runat="server" CssClass="input-field" placeholder="AAA-MM-DD"></asp:TextBox>
                                </div>
                                <!-- GRUPO SEXO -->
                                <div class="form-group">
                                    <div class="form-validator">
                                        <h4>Sexo:</h4>
                                        <asp:RequiredFieldValidator ID="rfvSexo" runat="server" ControlToValidate="ddl_sexo" ErrorMessage="Seleccione una opción" InitialValue="--Seleccione--" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                    </div>
                                    <asp:DropDownList ID="ddl_sexo" runat="server" CssClass="input-field">
                                        <asp:ListItem Value="--Seleccione--"></asp:ListItem>
                                        <asp:ListItem>Masculino</asp:ListItem>
                                        <asp:ListItem>Femenino</asp:ListItem>
                                    </asp:DropDownList>

                                </div>
                    </section>
                    <!-- SECCION RESIDENCIA (DIRECCION, LOCALIDAD, NACIONALIDAD, PROVINCIA) -->
                    <section class="form-section">
                        <h2>Residencia:</h2>
                            <!-- GRUPO DIRECCION -->
                            <div class="form-group">
                                <div class="form-validator">
                                    <h4>Direccion:</h4>
                                    <asp:RequiredFieldValidator ID="rfvDirección" runat="server" ControlToValidate="txt_direccion" ErrorMessage="Dirección requerida" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                </div>
                                <asp:TextBox ID="txt_direccion" runat="server" CssClass="input-field"></asp:TextBox>
                            </div>
                            <!-- GRUPO PROVINCIA -->
                            <div class="form-group">
                                <div class="form-validator">
                                    <h4>Provincia:</h4>
                                    <asp:RequiredFieldValidator ID="rfvProvincia" runat="server" ControlToValidate="ddl_provincia" ErrorMessage="Seleccione provincia" InitialValue="0" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>                
                                </div>
                                <asp:DropDownList ID="ddl_provincia" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddl_provincia_SelectedIndexChanged" CssClass="input-field">
                                </asp:DropDownList>
                            </div>
                            <!-- GRUPO LOCALIDAD -->
                            <div class="form-group">
                                <div class="form-validator">
                                    <h4>Localidad:</h4>
                                    <asp:RequiredFieldValidator ID="rfvLocalidades" runat="server" ControlToValidate="ddl_localidad" ErrorMessage="Seleccione localidad" InitialValue="0" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                </div>
                                <asp:DropDownList ID="ddl_localidad" runat="server" CssClass="input-field">
                                </asp:DropDownList>
                            </div>
                            <!-- GRUPO NACIONALIDAD -->
                            <div class="form-group">
                                <div class="form-validator">
                                    <h4>Nacionalidad:</h4>
                                    <asp:RequiredFieldValidator ID="rfvNacionalidad" runat="server" ControlToValidate="txt_nacionalidad" ErrorMessage="Ingrese una nacionalidad" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                </div>
                                <asp:TextBox ID="txt_nacionalidad" runat="server" CssClass="input-field"></asp:TextBox>
                            </div>
                    </section>
                </div>
                <!-- SECCION CONTACTO (EMAIL, TELEFONO) -->
                <section class="form-section-bottom">
                    <h2>Contacto:</h2>
                    <div class="form-contacto">
                        <!-- GRUPO EMAIL -->
                        <div class="form-group">
                            <div class="form-validator">
                                <h4>Correo Electronico:</h4>
                                <asp:RequiredFieldValidator ID="rfvMail" runat="server" ControlToValidate="txt_mail" ErrorMessage="Mail requerido" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revMail" runat="server" ControlToValidate="txt_mail" ErrorMessage="Ingrese un formato valido" ValidationExpression="^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$" ValidationGroup="Grupo1">*</asp:RegularExpressionValidator>
                            </div>
                            <asp:TextBox ID="txt_mail" runat="server" CssClass="input-field"></asp:TextBox>
                        </div>
                        <!-- GRUPO TELEFONO -->
                        <div class="form-group">
                            <div class="form-validator">
                                <h4>Telefono:</h4>
                                <asp:RequiredFieldValidator ID="rfvTelefono" runat="server" ControlToValidate="txt_telefono" ErrorMessage="Teléfono requerido" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revTelefono" runat="server" ControlToValidate="txt_telefono" ErrorMessage="Ingrese un formato valido" ValidationExpression="^\d{8,15}$" ValidationGroup="Grupo1">*</asp:RegularExpressionValidator>
                            </div>
                            <asp:TextBox ID="txt_telefono" runat="server" CssClass="input-field"></asp:TextBox>
                        </div>
                    </div>
                </section>
            </div>
            <div class="btnAgregar">
                <asp:Button ID="btnAgregarPaciente" runat="server" OnClick="Btn_AgregarPaciente_Click" Text="Agregar" />
                <asp:Label ID="lblMsj" runat="server" Text=""></asp:Label>
            </div>
        </form>
    </main>
    <!-- FOOTER BOX -->
    <footer class="footer-box">
        <p>&copy; 2025 Clínica Privada Argentina.</p>
    </footer>
</body>
</html>