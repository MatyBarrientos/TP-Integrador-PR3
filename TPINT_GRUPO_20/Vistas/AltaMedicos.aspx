<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AltaMedicos.aspx.cs" Inherits="Vistas.AltaMedicos" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Alta Medicos y- Clínica Privada Argentina</title>
    <link rel="stylesheet" href="/Estilos/EstiloAltaMedicos.css" />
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
            <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl="~/Index.aspx" CssClass="btnVolver">Volver</asp:HyperLink>
        </div>
    </header>
    <!-- FORMULARIO ALTA PACIENTE -->
    <main class="main-content">
        <form id="form1" runat="server">
            <div class="form-content">
                <div class="form-datos">
                    <!-- SECCION DATOS MEDICO (NOMBRE, DNI, FECHA DE NAC, SEXO) -->
                    <section class="form-section">
                                <h2>DATOS DEL MEDICO:</h2>
                                <!-- GRUPO LEGAJO -->
                                <div class="form-group">
                                    <h4>Legajo:</h4>                   
                                    <asp:Label ID="lbl_legajo" runat="server"></asp:Label>
                                </div>
                                <!-- GRUPO NOMBRE -->
                                <div class="form-group">
                                    <h4>Nombre Completo:</h4>
                                    <div class="form-nombre">
                                        <div>
                                            <asp:TextBox ID="txt_nombreMedico" runat="server" CssClass="input-field"></asp:TextBox>
                                            <div class="form-validator">
                                                <p>Nombre</p>
                                                <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txt_nombreMedico" ErrorMessage="Ingrese Nonbre" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                            </div>
                                        </div>  
                                        <div>
                                            <asp:TextBox ID="txt_apellidoMedico" runat="server" CssClass="input-field"></asp:TextBox>
                                            <div class="form-validator">
                                                <p>Apellido</p>
                                                <asp:RequiredFieldValidator ID="rfvApellido" runat="server" ControlToValidate="txt_apellidoMedico" ErrorMessage="Ingrese Apellido" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                             </div>

                                        </div>
                                    </div>
                                </div>
                                <!-- GRUPO DNI -->
                                <div class="form-group">
                                    <div class="form-validator">
                                        <h4>DNI:</h4>
                                        <asp:Label ID="lblMsjDNI" runat="server"></asp:Label>
                                        <asp:RequiredFieldValidator ID="rfvMedico" runat="server" ControlToValidate="txt_dniMedico" ErrorMessage="Ingrese DNI" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="revDNI" runat="server" ControlToValidate="txt_dniMedico" ErrorMessage="Ingrese un formato valido de DNI" ValidationExpression="^\d{7,8}$" ValidationGroup="Grupo1">*</asp:RegularExpressionValidator>
                                    </div>
                                    <asp:TextBox ID="txt_dniMedico" runat="server" CssClass="input-field"></asp:TextBox>
                                </div>
                                <!-- GRUPO FECHA DE NAC -->
                                <div class="form-group">
                                    <div class="form-validator">
                                        <h4>Fecha de Nacimiento:</h4>
                                        <asp:RequiredFieldValidator ID="rfvFecha" runat="server" ControlToValidate="txt_fechaNacimiento" ErrorMessage="Ingrese Fecha" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="revFecha" runat="server" ErrorMessage="Formato de Fecha AAAA-MM-DD" ControlToValidate="txt_fechaNacimiento" ValidationExpression="^\d{4}-(0[1-9]|1[0-2])-(0[1-9]|[12]\d|3[01])$" ValidationGroup="Grupo1">*</asp:RegularExpressionValidator>
                                    </div>
                                    <asp:TextBox ID="txt_fechaNacimiento" runat="server" CssClass="input-field" placeholder="AAA-MM-DD"></asp:TextBox>
                                </div>
                                <!-- GRUPO SEXO -->
                                <div class="form-group">
                                    <div class="form-validator">
                                        <h4>Sexo:</h4>
                                        <asp:RequiredFieldValidator ID="rfvSexo" runat="server" ControlToValidate="ddl_sexo" ErrorMessage="Seleccione Sexo" InitialValue="Seleccionar" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                    </div>
                                        <asp:DropDownList ID="ddl_sexo" runat="server" CssClass="input-field">
                                            <asp:ListItem>--Seleccionar--</asp:ListItem>
                                            <asp:ListItem>Masculino</asp:ListItem>
                                            <asp:ListItem>Femenino</asp:ListItem>
                                        </asp:DropDownList>
                                </div>
                                <!-- GRUPO NACIONALIDAD -->
                                <div class="form-group">
                                    <div class="form-validator">
                                        <h4>Nacionalidad:</h4>
                                        <asp:RequiredFieldValidator ID="rfvNacionalidad" runat="server" ControlToValidate="txt_nacionalidad" ErrorMessage="Ingrese nacionalidad" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                    </div>
                                    <asp:TextBox ID="txt_nacionalidad" runat="server" CssClass="input-field"></asp:TextBox>
                                </div>
                    </section>
                    <!-- SECCION RESIDENCIA (DIRECCION, LOCALIDAD, NACIONALIDAD, PROVINCIA) -->
                    <section class="form-section">
                            <!-- GRUPO DIRECCION -->
                            <div class="form-group">
                                <div class="form-validator">
                                    <h4>Direccion:</h4>
                                    <asp:RequiredFieldValidator ID="rfvDirección" runat="server" ControlToValidate="txt_direccion" ErrorMessage="Ingrese Dirección" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                </div>
                                <asp:TextBox ID="txt_direccion" runat="server" CssClass="input-field"></asp:TextBox>
                            </div>
                            <!-- GRUPO PROVINCIA -->
                            <div class="form-group">
                                <div class="form-validator">
                                    <h4>Provincia:</h4>
                                    <asp:RequiredFieldValidator ID="rfvProvincia" runat="server" ControlToValidate="ddl_Provincia" ErrorMessage="Seleccione provincia" InitialValue="0" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                </div>
                                <asp:DropDownList ID="ddl_Provincia" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddl_Provincia_SelectedIndexChanged" CssClass="input-field">
                                </asp:DropDownList>
                            </div>
                            <!-- GRUPO LOCALIDAD -->
                            <div class="form-group">
                                <div class="form-validator">
                                    <h4>Localidad:</h4>
                                    <asp:RequiredFieldValidator ID="rfvLocalidad" runat="server" ErrorMessage="Seleccione localidad" ValidationGroup="Grupo1" ControlToValidate="ddl_Localidad" InitialValue="0">*</asp:RequiredFieldValidator>
                                </div>
                                <asp:DropDownList ID="ddl_Localidad" runat="server" CssClass="input-field">
                                </asp:DropDownList>
                            </div>

                            <!-- GRUPO ESPECIALIDAD -->
                            <div class="form-group">
                                <div class="form-validator">
                                    <h4>Especialidad:</h4>
                                    <asp:RequiredFieldValidator ID="rfvEspecialidad" runat="server" ErrorMessage="seleccione Especialidad" ControlToValidate="ddl_especialidad" InitialValue="0" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                </div>
                                <asp:DropDownList ID="ddl_especialidad" runat="server" CssClass="input-field">
                                </asp:DropDownList>
                            </div>
                            <!-- GRUPO EMAIL -->
                            <div class="form-group">
                                <div class="form-validator">
                                    <h4>Correo Electronico:</h4>
                                    <asp:RequiredFieldValidator ID="rfvMail" runat="server" ControlToValidate="txt_mail" ErrorMessage="Ingrese mail" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="revMail" runat="server" ControlToValidate="txt_mail" ErrorMessage="Ingrese un formato valido" ValidationExpression="^[\w\.-]+@[\w\.-]+\.\w{2,4}$" ValidationGroup="Grupo1">*</asp:RegularExpressionValidator>
                                </div>
                                <asp:TextBox ID="txt_mail" runat="server" CssClass="input-field"></asp:TextBox>
                            </div>
                            <!-- GRUPO TELEFONO -->
                            <div class="form-group">
                                <div class="form-validator">
                                    <h4>Telefono:</h4>
                                    <asp:RequiredFieldValidator ID="rfvTelefono" runat="server" ControlToValidate="txt_telefono" ErrorMessage="Ingrese Teléfono" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="revTelefono" runat="server" ControlToValidate="txt_telefono" ErrorMessage="Ingrese un formato valido" ValidationExpression="^\d{8,15}$" ValidationGroup="Grupo1">*</asp:RegularExpressionValidator>
                                </div>
                                <asp:TextBox ID="txt_telefono" runat="server" CssClass="input-field"></asp:TextBox>
                            </div>
                    </section>
                </div>
                <!-- SECCION USUARIO (EMAIL, TELEFONO) -->
                <section class="form-section-bottom">
                    <div class="form-contacto">
                        <!-- GRUPO NOMBRE DE USUARIO -->
                        <div class="form-group">
                            <div class="form-validator">
                                <h4>Nombre de Usuario:</h4>
                                <asp:RequiredFieldValidator ID="rfvNombreUsuario" runat="server" ControlToValidate="txt_nombreUsuario" ErrorMessage="Ingrese Nombre de Usuario" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                            </div>
                            <asp:TextBox ID="txt_nombreUsuario" runat="server" CssClass="input-field"></asp:TextBox>
                        </div>
                        <!-- GRUPO CONTRA -->
                        <div class="form-group">
                            <div class="form-validator">
                                <h4>Contraseña:</h4>
                                <asp:RequiredFieldValidator ID="rfvPass" runat="server" ControlToValidate="txt_contraseña" ErrorMessage="Ingrese Contraseña" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                            </div>
                            <asp:TextBox ID="txt_contraseña" runat="server" CssClass="input-field"></asp:TextBox>
                        </div>
                        <!-- GRUPO REP CONTRA -->
                        <div class="form-group">
                            <div class="form-validator">
                                <h4>Repetir Contraseña:</h4>
                                <asp:RequiredFieldValidator ID="rfvRePess" runat="server" ControlToValidate="txt_RepContraseña" ErrorMessage="Ingrese confirmación" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                <asp:CompareValidator ID="cvPass" runat="server" ControlToCompare="txt_RepContraseña" ControlToValidate="txt_contraseña" ErrorMessage="Las contraseñas deben ser las mismas" ValidationGroup="Grupo1">*</asp:CompareValidator>
                            </div>
                            <asp:TextBox ID="txt_RepContraseña" runat="server" CssClass="input-field"></asp:TextBox>
                        </div>
                    </div>
                </section>

                <!-- SECCION HORARIOS  -->
                <section class="form-section-bottom">
                    <div class="form-horarios">
                        <!-- GRUPO FECHA ACTUAL -->
                        <div class="form-group">
                            <h4>FECHA ACTUAL:</h4>
                            <asp:Label ID="lblHorarios" runat="server" ></asp:Label>
                        </div>
                        <div class="grupo-horario">
                            <!-- GRUPO DIAS DE LA SEMANA -->
                            <div class="form-group">
                                <div class="form-validator">
                                    <h4>Dias de la semana:</h4>
                                    <asp:CustomValidator ID="cvDias" runat="server"
                                    ErrorMessage="Seleccione al menos un día"
                                    OnServerValidate="cvDias_ServerValidate"
                                    ValidationGroup="Grupo1">*</asp:CustomValidator>
                                </div>
                                <asp:CheckBoxList ID="cbl_dias" runat="server" Width="127px">
                                    <asp:ListItem Value="1">Lunes</asp:ListItem>
                                    <asp:ListItem Value="2">Martes</asp:ListItem>
                                    <asp:ListItem Value="3">Miercoles</asp:ListItem>
                                    <asp:ListItem Value="4">Jueves</asp:ListItem>
                                    <asp:ListItem Value="5">Viernes</asp:ListItem>
                                    <asp:ListItem Value="6">Sabado</asp:ListItem>
                                </asp:CheckBoxList>
                            </div>
                        </div>
                        <div class="grupo-horas">
                                <!-- GRUPO HORA INICIO -->
                                <div class="form-group">
                                    <div class="form-validator">
                                        <h4>Hora Inicio:</h4>
                                        <asp:RequiredFieldValidator ID="rfvHInicio" runat="server" ErrorMessage="Seleccione Hora de Inicio" ControlToValidate="ddl_horaInicio" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                    </div>
                                    <asp:DropDownList ID="ddl_horaInicio" runat="server" CssClass="input-field">
                                        <asp:ListItem>08:00</asp:ListItem>
                                        <asp:ListItem>09:00</asp:ListItem>
                                        <asp:ListItem>10:00</asp:ListItem>
                                        <asp:ListItem>11:00</asp:ListItem>
                                        <asp:ListItem>12:00</asp:ListItem>
                                        <asp:ListItem>13:00</asp:ListItem>
                                        <asp:ListItem>14:00</asp:ListItem>
                                        <asp:ListItem>15:00</asp:ListItem>
                                        <asp:ListItem>16:00</asp:ListItem>
                                        <asp:ListItem>17:00</asp:ListItem>
                                        <asp:ListItem>18:00</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <!-- GRUPO HORA FIN -->
                                <div class="form-group">
                                    <div class="form-validator">
                                        <h4>Hora Fin:</h4>
                                        <asp:RequiredFieldValidator ID="rfvHFin" runat="server" ErrorMessage="Seleccione Hora de Fin" ControlToValidate="ddl_horaFin" ValidationGroup="Grupo1">*</asp:RequiredFieldValidator>
                                        <asp:CompareValidator ID="cvHora" runat="server" ErrorMessage="La hora de Inicio debe ser menor" ControlToCompare="ddl_horaFin" ControlToValidate="ddl_horaInicio" Display="Dynamic" Operator="LessThan" ValidationGroup="Grupo1">*</asp:CompareValidator>
                                    </div>
                                    <asp:DropDownList ID="ddl_horaFin" runat="server" CssClass="input-field">
                                        <asp:ListItem>09:00</asp:ListItem>
                                        <asp:ListItem>10:00</asp:ListItem>
                                        <asp:ListItem>11:00</asp:ListItem>
                                        <asp:ListItem>12:00</asp:ListItem>
                                        <asp:ListItem>13:00</asp:ListItem>
                                        <asp:ListItem>14:00</asp:ListItem>
                                        <asp:ListItem>15:00</asp:ListItem>
                                        <asp:ListItem>16:00</asp:ListItem>
                                        <asp:ListItem>17:00</asp:ListItem>
                                        <asp:ListItem>18:00</asp:ListItem>
                                        <asp:ListItem>19:00</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                    </div>
                </section>
                 <!-- BOTON -->
                <div class="btnAgregar">
                    <asp:Button ID="btnCrearUsuario" runat="server" OnClick="BtnCrearUsuario_Click" Text="Crear Usuario" />
                    <asp:Label ID="lblMsj_altaUsuario" runat="server"></asp:Label>
                    <asp:Label ID="lblMsj" runat="server"></asp:Label>
                    <asp:Label ID="lblMsj_nombreUser" runat="server"></asp:Label>


                </div>
                 <!-- BOTON -->
                <div class="btnAgregar2">
                    <asp:Button ID="btnAgregarHorarios" runat="server" OnClick="BtnCrearUsuario_Click" Text="Agregar Horarios" />
                    <asp:Label ID="lbl_horarios" runat="server"></asp:Label>
                </div>
            </div>
        </form>
    </main>
    <!-- FOOTER BOX -->
    <footer class="footer-box">
        <p>&copy; 2025 Clínica Privada Argentina.</p>
    </footer> 
</body>
</html>

