<%@ Page Title="" Language="C#" MasterPageFile="~/public_users/Site1.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="summarize_project.public_users.WebForm1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    	
      <!--authentication-->

  <div class="mx-3 mx-lg-0">

  <div class="card my-5 col-xl-9 col-xxl-8 mx-auto rounded-4 overflow-hidden p-4">
    <div class="row g-4">
      <div class="col-lg-6 d-flex">
        <div class="card-body">
          <img src="assets/images/logo1.png" class="mb-4" width="145" alt="">
          <h4 class="fw-bold">Get Started Now</h4>
          <p class="mb-0">Enter your credentials to login your account</p>
         
          
          <div class="form-body mt-4">
            
              <div class="col-12">
                <label for="inputEmailAddress" class="form-label">Username</label>
               <asp:TextBox ID="txt_uname" runat="server" class="form-control" placeholder="Enter your username"></asp:TextBox>            
<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="* please enter the value" ControlToValidate="txt_uname" ForeColor="Red"></asp:RequiredFieldValidator>
              </div>
              <div class="col-12">
                <label for="inputChoosePassword" class="form-label">Password</label>
                <asp:TextBox ID="txt_pswd" runat="server" class="form-control" TextMode="Password" placeholder="Enter your password"></asp:TextBox>       
              <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="* please enter the value" ControlToValidate="txt_pswd" ForeColor="Red"></asp:RequiredFieldValidator>
              </div>
              <div class="col-md-6">
                <div class="form-check form-switch">
                  <input class="form-check-input" type="checkbox" id="flexSwitchCheckChecked" checked="">
                  <label class="form-check-label" for="flexSwitchCheckChecked">Remember Me</label>
                </div>
              </div>
              <br />
              <div class="col-12">
                <div class="d-grid">
                     <asp:Button ID="Button1" runat="server" Text="Login" OnClick="Button1_Click1" class="btn btn-grd-primary" ForeColor="White"/>   
                </div>
              </div><br />
              <div class="col-12">
                <div class="text-start">
                  <p class="mb-0">Don't have an account yet? <a href="sign-up.aspx">Sign up here</a>
                  </p>
                </div>
              </div>
            
          </div>
        </div>
      </div>
      <div class="col-lg-6 d-lg-flex d-none">
        <div class="p-3 rounded-4 w-100 d-flex align-items-center justify-content-center bg-grd-primary">
          <img src="assets/images/auth/login1.png" class="img-fluid" alt="">
        </div>
      </div>

    </div><!--end row-->
  </div>

</div>




  <!--authentication-->
</asp:Content>
