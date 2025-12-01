<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DBwebpage.aspx.cs" Inherits="DBoperationProject.DBwebpage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" Text="NAME"></asp:Label>
            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
        </div>
        <div>
        <asp:Label ID="Label2" runat="server" Text="AGE"></asp:Label>
        <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox></div>
        <div>
        <asp:Label ID="Label3" runat="server" Text="EMAIL"></asp:Label>
        <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox></div>
        <div>
        <asp:Label ID="Label4" runat="server" Text="PASSWORD"></asp:Label>
        <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox></div>
        <asp:Button ID="Button1" runat="server" Text="SUBMIT" OnClick="Button1_Click" />
        </div>
        <div>
        <asp:Button ID="Button2" runat="server" Text="Search" OnClick="Button2_Click" />
            <asp:TextBox ID="TextBox5" runat="server"></asp:TextBox>
            <br />
            <asp:Button ID="Button3" runat="server" OnClick="Button3_Click" Text="count" />
            </div>
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
            <Columns>
                <asp:BoundField DataField="REG_ID" HeaderText="ID" />
                <asp:BoundField DataField="NAME" HeaderText="NAME" />
                <asp:BoundField DataField="AGE" HeaderText="AGE" />
                <asp:BoundField DataField="EMAIL" HeaderText="EMAIL" />
                <asp:BoundField DataField="PASSWORD" HeaderText="PASSWORD" />
                <asp:TemplateField >
                <ItemTemplate>
                <asp:LinkButton ID="LinkButton2" runat="server" 
                    CommandArgument='<%# Eval("REG_ID") %>'
                    OnClick="LinkButton2_Click">Edit</asp:LinkButton>
            </ItemTemplate>
                </asp:TemplateField >
                <asp:TemplateField >

            <ItemTemplate>
                 
                <asp:LinkButton ID="LinkButton3" runat="server"
                    CommandArgument='<%# Eval("REG_ID") %>'
                    OnClick="LinkButton3_Click"
                    OnClientClick="return confirm('Are you sure you want to delete this record?');">
                    Delete
                </asp:LinkButton>
            </ItemTemplate>
        </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>
