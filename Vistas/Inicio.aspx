<%@ Page Language="C#" AutoEventWireup="true" Async="true" CodeBehind="Inicio.aspx.cs" Inherits="UICalcu.Inicio" %>
<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>UICalcu | Conversión de bases</title>
    <link href="../Estilos/Estilos.css" rel="stylesheet" />
</head>
<body>
    <form id="frmCalculadora" runat="server" class="pagina">
        <header class="encabezado">
            <div>
                <p class="etiqueta">UICalcu</p>
                <h1>Calculadora de conversión de bases</h1>
                <p>Seleccione una operación, digite el valor y obtenga el resultado desde el API.</p>
            </div>
            <asp:HyperLink ID="lnkCrearHistorial" runat="server" NavigateUrl="~/Vistas/CrearHistorial.aspx" CssClass="boton secundario">Registrar historial</asp:HyperLink>
        </header>

        <main class="contenido">
            <section class="tarjeta formulario-conversion" aria-labelledby="tituloConversion">
                <h2 id="tituloConversion">Nueva conversión</h2>
                <div class="campos">
                    <div class="campo">
                        <asp:Label ID="lblValorEntrada" runat="server" AssociatedControlID="txtValorEntrada">Valor de entrada</asp:Label>
                        <asp:TextBox ID="txtValorEntrada" runat="server" MaxLength="64" CssClass="entrada" placeholder="Digite un número válido"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="valValorEntrada" runat="server" ControlToValidate="txtValorEntrada" CssClass="validacion" Display="Dynamic" ErrorMessage="Debe ingresar un valor." ValidationGroup="conversion"></asp:RequiredFieldValidator>
                    </div>
                    <div class="campo">
                        <asp:Label ID="lblTipoConversion" runat="server" AssociatedControlID="ddlTipoConversion">Conversión</asp:Label>
                        <asp:DropDownList ID="ddlTipoConversion" runat="server" CssClass="entrada">
                            <asp:ListItem Value="binario-a-decimal">Binario a decimal</asp:ListItem>
                            <asp:ListItem Value="binario-a-hexadecimal">Binario a hexadecimal</asp:ListItem>
                            <asp:ListItem Value="binario-a-octal">Binario a octal</asp:ListItem>
                            <asp:ListItem Value="decimal-a-binario">Decimal a binario</asp:ListItem>
                            <asp:ListItem Value="decimal-a-hexadecimal">Decimal a hexadecimal</asp:ListItem>
                            <asp:ListItem Value="decimal-a-octal">Decimal a octal</asp:ListItem>
                            <asp:ListItem Value="hexadecimal-a-binario">Hexadecimal a binario</asp:ListItem>
                            <asp:ListItem Value="hexadecimal-a-decimal">Hexadecimal a decimal</asp:ListItem>
                            <asp:ListItem Value="octal-a-binario">Octal a binario</asp:ListItem>
                            <asp:ListItem Value="octal-a-decimal">Octal a decimal</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <asp:Button ID="btnConvertir" runat="server" Text="Convertir" CssClass="boton" OnClick="btnConvertir_Click" ValidationGroup="conversion" />
                <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje" EnableViewState="false"></asp:Label>
                <asp:Panel ID="pnlResultado" runat="server" CssClass="resultado" Visible="false">
                    <span>Resultado</span>
                    <strong><asp:Label ID="lblResultado" runat="server"></asp:Label></strong>
                </asp:Panel>
            </section>

            <section class="tarjeta" aria-labelledby="tituloHistorial">
                <div class="encabezado-seccion">
                    <div>
                        <h2 id="tituloHistorial">Historial de conversiones</h2>
                        <p>Las operaciones se registran mediante los procedimientos almacenados del API.</p>
                    </div>
                </div>
                <div class="campos">
                    <div class="campo">
                        <asp:Label ID="lblBuscarTipo" runat="server" AssociatedControlID="txtBuscarTipo">Buscar por tipo</asp:Label>
                        <asp:TextBox ID="txtBuscarTipo" runat="server" CssClass="entrada" MaxLength="100" placeholder="Ejemplo: Binario"></asp:TextBox>
                    </div>
                    <div class="campo campo-boton">
                        <asp:Button ID="btnBuscarTipo" runat="server" Text="Buscar" CssClass="boton" CausesValidation="false" OnClick="btnBuscarTipo_Click" />
                    </div>
                </div>
                <asp:GridView ID="gvHistorial" runat="server" AutoGenerateColumns="False" CssClass="tabla" GridLines="None" EmptyDataText="Aún no existen conversiones registradas." OnRowCommand="gvHistorial_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="IdHistorialConversion" HeaderText="Id" />
                        <asp:BoundField DataField="TipoConversion" HeaderText="Conversión" />
                        <asp:BoundField DataField="ValorEntrada" HeaderText="Entrada" />
                        <asp:BoundField DataField="ValorSalida" HeaderText="Salida" />
                        <asp:BoundField DataField="FechaCreacion" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                        <asp:TemplateField HeaderText="Acciones">
                            <ItemTemplate>
                                <asp:HyperLink ID="lnkEditar" runat="server" CssClass="enlace-tabla" NavigateUrl='<%# "EditarHistorial.aspx?id=" + Eval("IdHistorialConversion") %>'>Editar</asp:HyperLink>
                                <asp:LinkButton ID="btnEliminar" runat="server" CssClass="enlace-tabla peligro" CommandName="EliminarHistorial" CommandArgument='<%# Eval("IdHistorialConversion") %>' OnClientClick="return confirm('¿Desea eliminar este registro?');">Eliminar</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </section>
        </main>
    </form>
</body>
</html>
