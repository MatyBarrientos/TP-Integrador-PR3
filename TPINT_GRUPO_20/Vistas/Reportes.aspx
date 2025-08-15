<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Reportes.aspx.cs" Inherits="Vistas.Reportes" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <link rel="stylesheet" href="./Estilos/EstiloReportes.css" />

</head>
<body>
        <!-- HEADER BOX -->
        <header  class="header-box">
            <div>
                <asp:Label ID="lblNombreUsuario" runat="server"></asp:Label>
            </div>
            <div>
                <h1>Clínica Privada Argentina</h1>
            </div>
            <div>
                <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/Index.aspx" CssClass="btnVolver">Volver</asp:HyperLink>
            </div>
        </header>
    <form id="form1" runat="server">

        <!-- MAIN -->
        <main class="main-content">
            <h2>Reportes de Turnos</h2>

            <section class="box-reportes">

                <div class="box-select">
                    <label for="txtDesde">Desde:</label>
                    <asp:TextBox ID="txtDesde" runat="server" placeholder="YYYY-MM-DD"></asp:TextBox>
                </div>

                <div class="box-select">
                    <label for="txtHasta">Hasta:</label>
                    <asp:TextBox ID="txtHasta" runat="server" placeholder="YYYY-MM-DD"></asp:TextBox>
                </div>

                <div class="box-select">
                    <label for="ddlTipoReporte">Tipo de Reporte:</label>
                    <asp:DropDownList ID="ddlTipoReporte" runat="server">
                        <asp:ListItem Value="0">Seleccione un tipo de reporte</asp:ListItem>
                        <asp:ListItem Value="1">Médicos con más turnos</asp:ListItem>
                        <asp:ListItem Value="2">Especialidades más solicitadas</asp:ListItem>
                        <asp:ListItem Value="3">Porcentaje de Ausentes/Presentes</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <asp:Button ID="btnReporte" runat="server" Text="Generar Reporte" OnClick="btnReporte_Click" />

            </section>

            <asp:Label ID="lblResultado" runat="server"></asp:Label>

            <asp:GridView ID="GridViewReporte" runat="server" AutoGenerateColumns="true"></asp:GridView>
        </main>
    </form>
    <!-- FOOTER -->
    <footer class="footer-box">
        <p>&copy; 2025 Clínica Privada Argentina.</p>
    </footer>
</body>
</html>
