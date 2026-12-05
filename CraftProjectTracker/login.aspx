<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="CraftProjectTracker.login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Theatre: Login</title>
		<link rel="stylesheet" href="styles.css" />
</head>
<body>
    <div class="box" style = "width: 34%; line-height: 30px;">
		<label style = "font-size:150%; color:#ffffff;" type="text">Login</label><br/><br/>
		<form class="loginForm">
			Username: <input name="username" type="text" placeholder="Username" id="unField" class="loginInput"/> <br/><br/>
			Password: <input name="password" type="password" placeholder="Password" id="pwField" class="loginInput"/> <br/> <br/><br/>
		</form>
		<text class="warningText" id="errTxt"></text><br/>
		<input type="submit" value="Log in" class="bigButton" onclick="loginVerification();"/><br/><br/>
		<input type="button" value="Sign up!" class="smallButton" onclick="loadPage('signUp');"/>
	</div>
</body>
</html>