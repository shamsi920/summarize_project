<%@ Page Title="" Language="C#" MasterPageFile="~/User/Site3.Master" AutoEventWireup="true" CodeBehind="demo.aspx.cs" Inherits="summarize_project.User.WebForm10" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid">
        <div class="page-header ">
					<div class="row ">
						<div class="col-sm-12">
							<ul class="breadcrumb ">
								<li class="breadcrumb-item float-end mt-2"><a href="../public_users/Login.aspx" class="text-white"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
  <path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"/>
  <polyline points="16 17 21 12 16 7"/>
  <line x1="21" y1="12" x2="9" y2="12"/>
</svg>
Log Out </a></li>
</ul></div></div>
        <div class="card mt-5">

        <div class="card-body bg-grd-danger bg-gradient text-white">
    <div class="justify-content-center">
   <div class="main-content mt-5">
       <div class="text-center mt-5">
           <h4 class="text-white" >YouTube Video Summarizer</h4>
           <p>Get YouTube transcript and use AI to summarize YouTube Videos.</p>
           <div class="d-flex align-items-center justify-content-center flex-wrap gap-4 py-5">
             <div class="d-flex flex-column align-items-center justify-content-center gap-2">
               <a href="http://localhost:3000/" class="wh-64 bg-facebook text-white rounded-circle d-flex align-items-center justify-content-center"><i class="app-icon""></i>
                   <img src="assets/images/apps/02.png" width="36" alt="">
               </a>
               <p class="mb-0">Summary</p>
             </div>
            
             
             <div class="d-flex flex-column align-items-center justify-content-center gap-2">
               <a href="../Transcript/index.html" class="wh-64 bg-orange text-white rounded-circle d-flex align-items-center justify-content-center"><i class="bi bi-youtube fs-3"></i>
                   <img src="assets/images/apps/04.png" width="36" alt="">
               </a>
               <p class="mb-0">Transcript</p>
             </div>
              
<div class="d-flex flex-column align-items-center justify-content-center gap-2">
  <a href="viewfeedback.aspx" class="wh-64 bg-pinterest text-white rounded-circle d-flex align-items-center justify-content-center"><i class="bi bi-pinterest fs-3"></i>
       <img src="assets/images/apps/10.png" width="36" alt="">
  </a>
  <p class="mb-0">Feedback</p>
            

           </div>
         </div>
       </div>
     </div>
       </div>
        </div>
            </div>
            </div>
        </div>
</asp:Content>
