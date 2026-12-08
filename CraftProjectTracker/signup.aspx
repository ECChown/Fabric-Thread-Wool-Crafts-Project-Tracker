<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="signup.aspx.cs" Inherits="CraftProjectTracker.signup" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Sign Up</title>
		<link rel="stylesheet" href="styles.css" />
</head>
<body>
    <div class="box" style = "width: 50%; line-height: 24px;">
		<label style = "font-size:150%; color:#ffffff;"" type="text">Sign Up</label><br/>
		<form class="loginForm" runat="server">
			Username: <input name="username" type="text" placeholder="Username" class="signUpInput" id="unSUfield" maxlength="16" runat="server"/> <br/>
			Password: <input name="password" type="password" placeholder="Password" class="signUpInput" id="pwSUfield" runat="server"/> <br/>
            Re-enter password: <input name="passwordReEntry" type="password" placeholder="Password" class="signUpInput" id="pw2SUfield" runat="server"/> <br/>
            First Name: <input name="firstName" type="text" placeholder="John" class="signUpInput" id="fnSUfield" runat="server"/><br/>
            Last Name: <input name="surname" type="text" placeholder="Doe" class="signUpInput" id="lnSUfield" runat="server"/> <br/>
            Email: <input name="email" type="text" placeholder="user@example.com"  class="signUpInput" id="emSUfield" runat="server"/><br/>
            DoB: <input name="dob" type="text"  class="signUpInput" id="dobSUfield" runat="server"/><br/><br/>
            
			<text class="warningText" id="warningTxt" runat="server"></text></br><br/>
			<asp:Button ID="signUpSUbutton" runat="server" Text="SIGN UP" class="bigButton" OnClick="signUpSUbutton_Click1"/><br /><br />
			<asp:Button ID="loginSUbutton" runat="server" Text="Log in" class="smallButton" OnClick="loginSUButton_Click" style="display:block; margin-left:auto; margin-right:auto"/>
		</form>
	</div>
</body>
</html>
