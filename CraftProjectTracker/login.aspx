<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="CraftProjectTracker.login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Crafting Tracker: Login</title>
		<link rel="stylesheet" href="styles.css" />
</head>
<body runat="server">
    <div runat="server" class="box" style = "width: 34%; line-height: 30px;">
		<label style = "font-size:150%; color:#ffffff;" type="text">Login</label><br/><br/>
	
		<form id="form1" runat="server" class="loginForm">
			Username: <asp:TextBox name="username" ID="unField" placeholder="Username" class="loginInput" runat="server"></asp:TextBox>
			Password: <input name="password" type="password" placeholder="Password" id="pwField" class="loginInput" runat="server"/> <br/> <br/>
			<text class="warningText" id="errTxt"></text><br/>
			<asp:Button ID="loginButton" runat="server" Text="LOG IN" class="bigButton" OnClick="loginButton_Click"/><br /><br />
			<asp:Button ID="signupButton" runat="server" Text="Sign up!" class="smallButton" OnClick="signupButton_Click" style="display:block; margin-left:auto; margin-right:auto"/>
		</form>


	</div>
</body>
</html>