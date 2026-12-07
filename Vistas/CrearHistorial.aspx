<%@ Page Language="C#" AutoEventWireup="true" Async="true" CodeBehind="CrearHistorial.aspx.cs" Inherits="UICalcu.CrearHistorial" %>
<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>UICalcu | Crear historial</title>
    <link href="../Estilos/Estilos.css" rel="stylesheet" />
</head>
<body>
    <form id="frmCrearHistorial" runat="server" class="pagina">
        <main class="contenido contenido-angosto">
            <section class="tarjeta formulario-conversion">
                <a class="enlace-regreso" href="Inicio.aspx">← Volver a la calculadora</a>
                <h1>Registrar historial manual</h1>
                <p>Esta vista consume el endpoint POST del CRUD de HistorialConversiones.</p>
                <div class="campo">
                    <asp:Label ID="lblTipo" runat="server" AssociatedControlID="txtTipo">Tipo de conversión</asp:Label>
                    <asp:TextBox ID="txtTipo" runat="server" CssClass="entrada" MaxLength="100"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="valTipo" runat="server" ControlToValidate="txtTipo" CssClass="validacion" ErrorMessage="El tipo es obligatorio." ValidationGroup="historial"></asp:RequiredFieldValidator>
                </div>
                <div class="campo">
                    <asp:Label ID="lblEntrada" runat="server" AssociatedControlID="txtEntrada">Valor de entrada</asp:Label>
                    <asp:TextBox ID="txtEntrada" runat="server" CssClass="entrada" MaxLength="64"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="valEntrada" runat="server" ControlToValidate="txtEntrada" CssClass="validacion" ErrorMessage="La entrada es obligatoria." ValidationGroup="historial"></asp:RequiredFieldValidator>
                </div>
                <div class="campo">
                    <asp:Label ID="lblSalida" runat="server" AssociatedControlID="txtSalida">Valor de salida</asp:Label>
                    <asp:TextBox ID="txtSalida" runat="server" CssClass="entrada" MaxLength="64"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="valSalida" runat="server" ControlToValidate="txtSalida" CssClass="validacion" ErrorMessage="La salida es obligatoria." ValidationGroup="historial"></asp:RequiredFieldValidator>
                </div>
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar registro" CssClass="boton" ValidationGroup="historial" OnClick="btnGuardar_Click" />
                <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje"></asp:Label>
            </section>
        </main>
    </form>
</body>
</html>
