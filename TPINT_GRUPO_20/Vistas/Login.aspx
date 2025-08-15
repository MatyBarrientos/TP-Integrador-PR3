<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Vistas.FormularioLogin" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Clínica Privada Argentina</title>
    <link rel="stylesheet" href="./Estilos/EstiloLogin.css" />
    <link href='https://unpkg.com/boxicons@2.1.4/css/boxicons.min.css' rel='stylesheet'>
</head>
<body>
    <!-- HEADER BOX -->
    <header class="header-box">
        <h1>Clínica Privada Argentina</h1>
    </header>

    
    <!-- LOGIN BOX -->
    <main class="main-content">
        <form id="form1" runat="server">
            <section class="box-login">
                <div class="form-header">
                    <h2 class="title-login">Login</h2>
                </div>
                <div class="login-form">
                    <div class="input-box">
                        <asp:TextBox ID="txtUsuario" runat="server" CssClass="input-field" placeholder=" "></asp:TextBox>
                        <label for="txtUsuario" class="label">Usuario</label>
                        <i class='bx bx-envelope icon'></i>
                    </div>

                    <div class="input-box">
                        <asp:TextBox ID="txtContrasena" runat="server" TextMode="Password" CssClass="input-field" placeholder=" "></asp:TextBox>
                        <label for="txtContrasena" class="label">Contraseña</label>
                        <i class='bx bx-lock-alt icon'></i>
                    </div>
                        
                    <div class="input-box">
                        <asp:Button ID="btnLogin" runat="server" CssClass="btn-submit" Text="Iniciar Sesión" OnClick="btnLogin_Click" />
                    </div>
                    <asp:Label ID="lblMensaje" runat="server"></asp:Label>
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
