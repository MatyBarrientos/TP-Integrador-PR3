<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="Vistas.InicioAdmin" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Clínica Privada Argentina</title>
    <link rel="stylesheet" href="/Estilos/EstiloIndex.css" />

    <link href='https://unpkg.com/boxicons@2.1.4/css/boxicons.min.css' rel='stylesheet'>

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

    <!-- LOGIN BOX -->
    <main class="main-content">
        <form id="form1" runat="server">
            <section class="box-login">

                <div class="form-header">
                   <h1 class="title-admin">Menú Principal</h1>
                  </div>

              <div class="menu-opciones-grid">
                    <div class="boton-contenedor">
                       <span class="boton-texto">Médicos</span>
                       <asp:ImageButton CssClass="boton-imagen" ID="imgBtnMedicos" runat="server" ImageUrl="~/imagenes/medicos.jpg" AlternateText="Médicos" OnClick="imgBtnMedicos_Click" />
                   </div>

                  <div class="boton-contenedor">
                     <span class="boton-texto">Pacientes</span>
                     <asp:ImageButton CssClass="boton-imagen" ID="imgBtnPacientes" runat="server" ImageUrl="~/imagenes/pacientes.jpg" AlternateText="Pacientes" OnClick="imgBtnPacientes_Click" />
                   </div>

                   <div class="boton-contenedor">
                        <span class="boton-texto">Turnos</span>
                       <asp:ImageButton CssClass="boton-imagen" ID="imgBtnTurnos" runat="server" ImageUrl="~/imagenes/turnos.png" AlternateText="Turnos" OnClick="imgBtnTurnos_Click" />
                    </div>
                  <div class="boton-contenedor">
                        <span class="boton-texto">Reportes</span>
                       <asp:ImageButton CssClass="boton-imagen" ID="imgBtnReportes" runat="server" ImageUrl="~/imagenes/reporte.png" AlternateText="Reporte" OnClick="imgBtnReportes_Click" />
                    </div>                  
                  <div class="boton-contenedor">
                        <span class="boton-texto">Ingresar Médico</span>
                       <asp:ImageButton CssClass="boton-imagen" ID="imgBtnAltaMed" runat="server" ImageUrl="~/imagenes/altamedico.jpg" AlternateText="Altamedico" OnClick="imgBtnAltaMed_Click" />
                    </div>                  
                  <div class="boton-contenedor">
                        <span class="boton-texto">Ingresar Paciente</span>
                       <asp:ImageButton CssClass="boton-imagen" ID="imgBtnAltaPac" runat="server" ImageUrl="~/imagenes/altapaciente.jpg" AlternateText="Altapaciente" OnClick="imgBtnAltaPac_Click" />
                    </div>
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
