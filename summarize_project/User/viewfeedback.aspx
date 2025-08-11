<%@ Page Title="" Language="C#" MasterPageFile="~/User/Site3.Master" AutoEventWireup="true" CodeBehind="viewfeedback.aspx.cs" Inherits="summarize_project.User.WebForm12" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <style>
     .card-custom {
         box-shadow: 0 0.5rem 1rem rgba(0, 0, 0, 0.1);
         border: none;
         border-radius: 10px;
     }
     .btn-grd-primary {
         background: linear-gradient(to right, #4e54c8, #8f94fb);
         border: none;
     }
     body, html {
         height: 100%;
     }
     .center-wrapper {
         min-height: 100vh;
         display: flex;
         align-items: center;
         justify-content: center;
         background-color: #f4f6f9;
     }
 </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
         <div class="page-header ">
				<div class="row ">
					<div class="col-xl-12">
						<ul class="breadcrumb ">
							<li class="breadcrumb-item float-end mt-2"><a href="demo.aspx" class="text-white"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" fill="none" stroke="currentColor"
     stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-arrow-left">
  <line x1="19" y1="12" x2="5" y2="12"/>
  <polyline points="12 19 5 12 12 5"/>
</svg>
Back</a></li></ul></div></div></div>
    <div class="center-wrapper bg-grd-danger bg-gradient">
        <div class="col-md-8 col-lg-10">
            <div class="card card-custom ">
                <div class="card-body p-5">
                    <h4 class="mb-4 text-center text-primary ">View Feedback</h4>
                 
                   <asp:Repeater ID="Repeater1" runat="server">
    <ItemTemplate>
        <div class="col-12 mb-4">
            <div class="d-flex align-items-start">
                <!-- Avatar (optional placeholder) -->
                <img src="assets\images\avatars\12.png" class="rounded-circle me-3" alt="Avatar" style="width: 48px; height: 48px;">

                <!-- Comment content -->
                <div>
                    <h6 class="mb-1 fw-bold text-dark">
                        <%# Eval("Username") %>
                    </h6>
                    <p class="mb-1 text-muted">
                        <%# Eval("Comments") %>
                    </p>

                    <!-- Optional buttons like Like/Reply -->
                    <div>
                        <a href="#" class="me-3 text-primary small">Like</a>
                        <a href="feedback.aspx" class="text-primary small">Reply</a>
                    </div>
                </div>
            </div>
        </div>
    </ItemTemplate>
</asp:Repeater>


                    <br />
                    <asp:Button ID="Button1" runat="server" Text="New Feedback" OnClick="Button1_Click" class="btn btn-grd-primary px-4" ForeColor="White"/>
                    </div>

                
            </div>
            </div>
        </div>
    
</asp:Content>
