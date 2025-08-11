<%@ Page Title="" Language="C#" MasterPageFile="~/public_users/Site1.Master" AutoEventWireup="true" CodeBehind="sign-up.aspx.cs" Inherits="summarize_project.public_users.WebForm2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    

    <!--authentication-->

  <div class="mx-3 mx-lg-0">

  <div class="card my-5 col-xl-9 col-xxl-8 mx-auto rounded-4 overflow-hidden border-3 p-4">
    <div class="row g-4">
      <div class="col-lg-6 d-flex">
        <div class="card-body">
          <img src="assets/images/logo1.png" class="mb-4" width="145" alt="">
          <h4 class="fw-bold">Get Started Now</h4>
          <p class="mb-0">Enter your credentials to login your account</p>
         
          <div class="form-body mt-4">
           
              <div class="col-12">
                <label for="inputUsername" class="form-label">Full Name</label>
               
                   <asp:TextBox ID="txt_name" runat="server" class="form-control" placeholder="Enter your name"></asp:TextBox> 
  <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="* please enter the value" ControlToValidate="txt_name" ForeColor="Red"></asp:RequiredFieldValidator>
              </div>
              <div class="col-12">
                <label for="inputEmailAddress" class="form-label">Address</label>
                 <asp:TextBox ID="txt_add" runat="server" class="form-control" placeholder="Enter your address" TextMode="MultiLine"></asp:TextBox>       
             <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="* please enter the value" ControlToValidate="txt_add" ForeColor="Red"></asp:RequiredFieldValidator>
              </div>
              <div class="col-12">
                <label for="inputChoosePassword" class="form-label">Age</label>
                 <asp:TextBox ID="txt_age" runat="server" class="form-control" placeholder="Enter your age"></asp:TextBox>     
              <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="* please enter the value" ControlToValidate="txt_age" ForeColor="Red"></asp:RequiredFieldValidator>
              </div>
              <div class="col-12">
                <label for="inputSelectCountry" class="form-label">Gender</label>
                <asp:RadioButtonList ID="rdbn_gndr" runat="server" RepeatDirection="Horizontal">
    <asp:ListItem>&nbsp;Male&nbsp;</asp:ListItem>
    <asp:ListItem>&nbsp;Female&nbsp;</asp:ListItem>
    <asp:ListItem>&nbsp;Others</asp:ListItem>
</asp:RadioButtonList>
 <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="* please enter the value" ControlToValidate="rdbn_gndr" ForeColor="Red"></asp:RequiredFieldValidator>
              </div>
              <div class="col-12">
  <label for="inputSelectCountry" class="form-label">Phone Number</label>
                  <asp:TextBox ID="txt_phno" runat="server" class="form-control" TextMode="Phone" placeholder="Enter your phoneno"></asp:TextBox>
             <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="* please enter the value" ControlToValidate="txt_phno" ForeColor="Red"></asp:RequiredFieldValidator><br />
            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ErrorMessage="* phoneno is not in correct format" ForeColor="Red" ControlToValidate="txt_phno" ValidationExpression="^(0|\+91)?[789]\d{9}$"></asp:RegularExpressionValidator>
        </div>
            <div class="col-12">
<label for="inputSelectCountry" class="form-label">Email Address</label>
                <asp:TextBox ID="txt_email" runat="server" class="form-control" TextMode="Email" placeholder="Enter your email"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="* please enter the value" ControlToValidate="txt_email" ForeColor="Red"></asp:RequiredFieldValidator><br />
            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="* email not in correct format" ControlToValidate="txt_email" ForeColor="Red" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
            </div>

              <div class="col-12">
                <div class="form-check form-switch">
                  <input class="form-check-input" type="checkbox" id="flexSwitchCheckChecked">
                  <label class="form-check-label" for="flexSwitchCheckChecked">I read and agree to Terms &amp; Conditions</label>
                </div>
              </div><br />
              <div class="col-12">
                <div class="d-grid">
                                <asp:Button ID="Button1" runat="server" Text="Register" class="btn btn-grd-info" OnClick="Button1_Click" ForeColor="White"/>
                </div>
              </div><br />
              <div class="col-12">
                <div class="text-start">
                  <p class="mb-0">Already have an account? <a href="Login.aspx">Sign in here</a></p>
                </div>
              </div>
            
          </div>
        </div>
      </div>
      <div class="col-lg-6 d-lg-flex d-none">
        <div class="p-3 rounded-4 w-100 d-flex align-items-center justify-content-center bg-grd-info">
          <img src="assets/images/auth/register1.png" class="img-fluid" alt="">
        </div>
      </div>
    </div><!--end row-->
  </div>

</div>

<!--authentication-->

</asp:Content>