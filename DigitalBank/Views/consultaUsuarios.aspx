<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="consultaUsuarios.aspx.cs" Inherits="DigitalBank.Views.consultaUsuarios" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Consulta de Usuarios</h2>
    <asp:GridView ID="gvUsuarios" runat="server" AutoGenerateColumns="False" 
    OnRowCommand="gvUsuarios_RowCommand" CssClass="table" Width="100%">
        <Columns>
            <asp:BoundField DataField="Id" HeaderText="ID" />
            <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
            <asp:BoundField DataField="FechaNacimiento" HeaderText="Fecha Nacimiento" DataFormatString="{0:dd/MM/yyyy}" />
            <asp:BoundField DataField="Sexo" HeaderText="Sexo" />
        
            <asp:TemplateField HeaderText="Acciones">
                <ItemTemplate>
                    <asp:Button ID="btnModificar" runat="server" Text="Modificar" 
                        CommandName="Modificar" CommandArgument='<%# Eval("Id") %>' />
                
                    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" 
                        CommandName="Eliminar" CommandArgument='<%# Eval("Id") %>' 
                        OnClientClick="return confirm('¿Está seguro de eliminar este usuario?');" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
    <br />
    <asp:Label ID="lblMensajes" runat="server" ForeColor="#FF3300"></asp:Label>
</asp:Content>
