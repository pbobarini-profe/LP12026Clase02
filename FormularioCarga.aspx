<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="FormularioCarga.aspx.cs" Inherits="LP12026Clase02.FormularioCarga" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            Nombre
            <asp:TextBox ID="nombre" runat="server" Width="240px"></asp:TextBox>
            <br />
            Fecha de Nacimiento
            <asp:TextBox ID="fechaNacimiento" runat="server" TextMode="Date"></asp:TextBox>
            <br />
            Comentarios <asp:TextBox ID="comentario" runat="server" Height="37px" TextMode="MultiLine" Width="286px"></asp:TextBox>
            <br />
            <asp:Label ID="Label1" runat="server"></asp:Label>
            <br />
            <asp:Button ID="Button1" runat="server" Text="Carga" OnClick="Button1_Click" />
        </div>
    </form>
</body>
</html>
