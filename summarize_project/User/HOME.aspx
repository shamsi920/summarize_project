<%@ Page Title="" Language="C#" MasterPageFile="~/User/Site1.Master" AutoEventWireup="true" CodeBehind="HOME.aspx.cs" Inherits="summarize_project.User.WebForm9" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <main class="main-wrapper ">
    <div class="main-content bg-grd-danger bg-gradient text-white">
        <div class="text-center">
            <h4 class="text-white">YouTube Video Summarizer</h4>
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
   <a href="add_feedback.aspx" class="wh-64 bg-pinterest text-white rounded-circle d-flex align-items-center justify-content-center"><i class="bi bi-pinterest fs-3"></i>
        <img src="assets/images/apps/10.png" width="36" alt="">
   </a>
   <p class="mb-0">Feedback</p>
             

            </div>
          </div>
        </div>
      </div>
         </main>
</asp:Content>
