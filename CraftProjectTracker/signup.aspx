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
		<form class="loginForm">
			Username: <input name="username" type="text" placeholder="Username" class="signUpInput" required/> <br/>
			Password: <input name="password" type="password" placeholder="Password" class="signUpInput" required/> <br/>
            Re-enter password: <input name="passwordReEntry" type="password" placeholder="Password" class="signUpInput" required/> <br/>
            First Name: <input name="firstName" type="text" placeholder="John" class="signUpInput" required/><br/>
            Last Name: <input name="surname" type="text" placeholder="Doe" class="signUpInput" required/> <br/>
            Email: <input name="email" type="email" placeholder="user@example.com" required class="signUpInput" required/><br/>
            DoB: <input name="dob" type="date"  class="signUpInput" required/><br/><br/>
		</form>
		<input type="submit" value="Sign up" class="bigButton" onclick="newUser();"/><br/>
        <text class="warningText"></text></br><br/>
        <input type="button" value="Log in" class="smallButton" onclick="loadPage('index');"//>
	</div>
</body>
</html>
