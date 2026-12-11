<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="crearUsuario.aspx.cs" Inherits="DigitalBank.Views.crearUsuario" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Label ID="Label1" runat="server" Text="Nombre"></asp:Label>
    <asp:TextBox ID="txtNombre" runat="server"></asp:TextBox>
    <br />
    <asp:Label ID="Label2" runat="server" Text="Fecha de nacimiento"></asp:Label>
    <asp:TextBox ID="txtFechaNacimiento" runat="server" TextMode="Date"></asp:TextBox>
    <br />
    <asp:Label ID="Label3" runat="server" Text="Sexo"></asp:Label>
    <asp:DropDownList ID="ddlSexo" runat="server"></asp:DropDownList>
    <br />
    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
    <br />
    <asp:Label ID="lblMensajes" runat="server" ForeColor="#FF3300"></asp:Label>
</asp:Content>
