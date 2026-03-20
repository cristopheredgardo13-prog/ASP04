<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CategoryUseArraySessionVariables.aspx.cs" Inherits="ASP_4_20253446.CategoryUseArraySessionVariables" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h4>Use Category Array</h4>

<div class="lookup-container">
    <asp:TextBox ID="txtIndex" runat="server" Width="150px"></asp:TextBox>
    <br /><br />
    <asp:Button ID="btnLookup" runat="server" Text="Lookup" OnClick="btnLookup_Click" />
    &nbsp;
    <asp:Label ID="lblCategory" runat="server"></asp:Label>
</div>
        </div>
    </form>
</body>
</html>
