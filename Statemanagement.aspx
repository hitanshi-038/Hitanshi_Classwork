<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Statemanagement.aspx.cs" Inherits="Classwork1.Statemanagement" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            Client Side State Management
            <br />
            <br />
            1. ViewState Example
            <br />
            <br />
            <asp:TextBox ID="txtviewstate" runat="server" OnTextChanged="txtviewstate_TextChanged"></asp:TextBox>
&nbsp;
            <asp:Label ID="lblviewstate" runat="server"></asp:Label>
            <br />
            <br />
            <br />
            2. HiddenField Example
            <br />
            <asp:HiddenField ID="HiddenField1" runat="server" Visible="False" />
            <asp:Button ID="btnhiddenfield" runat="server" OnClick="Button2_Click" Text="Store Hidden Value " />
&nbsp;
            <asp:Label ID="lblhiddenfield" runat="server" Visible="False"></asp:Label>
            <br />
            <br />
            <br />
            3. Cookie Example
            <br />
            <br />
            <asp:TextBox ID="txtcookie" runat="server"></asp:TextBox>
&nbsp;<asp:Button ID="btncrdeatecookie" runat="server" OnClick="btncrdeatecookie_Click" Text="Create Cookie" />
&nbsp;<asp:Button ID="btnresponsecookie" runat="server" OnClick="btnresponsecookie_Click" Text="Read Cookie" />
&nbsp;<asp:Label ID="lblcookie" runat="server"></asp:Label>
            <br />
            <br />
            <br />
            4. Query String Example : Data Passed Through URL
            <br />
            <br />
            <asp:TextBox ID="txtsquery" runat="server"></asp:TextBox>
&nbsp;<asp:Button ID="btncrdeatecookie0" runat="server" OnClick="btncrdeatecookie0_Click" Text="Send Query via String" />
&nbsp;<asp:Label ID="lblsquery" runat="server"></asp:Label>
        </div>
    </form>
</body>
</html>
