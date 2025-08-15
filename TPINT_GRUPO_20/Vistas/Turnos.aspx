<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Turnos.aspx.cs" Inherits="Vistas.Turnos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <link rel="stylesheet" href="./Estilos/EstiloTurno.css" />
    <link href='https://unpkg.com/boxicons@2.1.4/css/boxicons.min.css' rel='stylesheet'>
    <style type="text/css">
        .auto-style1 {
            position: relative;
            display: flex;
            flex-direction: column;
            left: 0px;
            top: 0px;
        }
    </style>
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

        </div>
    </header>

    <!-- TURNO BOX -->
    <main class="main-content">
        <h2>Gestión de Turnos Médicos </h2>
        <form id="form1" runat="server">
            <section class="auto-style1">
                <div class="box-select">
                    <label for="ddlPaciente" class="label">Paciente:</label>
                    <asp:DropDownList ID="ddlPaciente" runat="server">
                    </asp:DropDownList>
                </div>
                <div class="box-select">
                    <label for="ddlEspecialidad" class="label">Especialidad:</label>
                    <asp:DropDownList ID="ddlEspecialidad" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlEspecialidad_SelectedIndexChanged">
                    </asp:DropDownList>
                </div>
                <div class="box-select">
                    <label for="ddlMedico" class="label">Medico:</label>
                    <asp:DropDownList ID="ddlMedico" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlMedico_SelectedIndexChanged">
                    </asp:DropDownList>
                </div>                
                <div class="box-select">
                    <label for="ddlDia" class="label">Dia:</label>
                    <asp:DropDownList ID="ddlDia" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlDia_SelectedIndexChanged">
                    </asp:DropDownList>
                </div>
                <div class="box-select">
                    <label for="ddlHorario" class="label">Horario:</label>
                    <asp:DropDownList ID="ddlHorario" runat="server" AutoPostBack="True">
                    </asp:DropDownList>
                </div>
                <div class="box-select">
                    <label for="txtObservacions" class="label">Observacion:</label>
                    <asp:TextBox ID="txtObservacion" runat="server"></asp:TextBox>
                </div>    
                <asp:Button ID="btnTurno" runat="server" Text="Confirmar Turno" OnClick="btnTurno_Click" />
                <asp:Label ID="lblEspecialidad" runat="server"></asp:Label>
                <asp:Button ID="btn_generarTurnos" runat="server" Text="Ir a generador de turnos" OnClick="btn_generarTurnos_Click" />
                <asp:Label ID="lbl_msj_generadorTurno" runat="server"></asp:Label>
            </section>
        </form>
        <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje-status"></asp:Label>
        <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/Index.aspx">Volver</asp:HyperLink>
    </main>
       <!-- FOOTER BOX -->
    <footer class="footer-box">
        <p>&copy; 2025 Clínica Privada Argentina.</p>
    </footer>
</body>
</html>
