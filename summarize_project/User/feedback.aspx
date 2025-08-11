<%@ Page Title="" Language="C#" MasterPageFile="~/User/Site3.Master" AutoEventWireup="true" CodeBehind="feedback.aspx.cs" Inherits="summarize_project.User.WebForm11" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Rating System */
.rating-container {
    margin-bottom: 20px;
    text-align: left;
}

.rating-container p {
    margin-bottom: 10px;
    font-size: 16px;
    color: #333;
}

.rating {
    font-size: 30px;
    cursor: pointer;
    color: #ddd;
    transition: color 0.3s ease;
}

.rating input {
    display: none;
}

.rating:hover,
.rating:hover ~ .rating {
 color: #FFBC00;
}

.rating input:checked ~ .rating {
    color: #FFBC00;
}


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
					<div class="col-sm-12">
						<ul class="breadcrumb ">
							<li class="breadcrumb-item float-end mt-2"><a href="demo.aspx" class="text-white"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" fill="none" stroke="currentColor"
     stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-arrow-left">
  <line x1="19" y1="12" x2="5" y2="12"/>
  <polyline points="12 19 5 12 12 5"/>
</svg>
Back</a></li></ul></div></div></div>
    <div class="center-wrapper bg-grd-danger bg-gradient">
        <div class="col-md-8 col-lg-5">
            <div class="card card-custom bg-grd-info bg-gradient">
                <div class="card-body p-5">
                    <h4 class="mb-4 text-center text-primary text-white">Feedback</h4>

                    <div class="mb-3">
                        <label for="txt_uid" class="form-label text-white">User ID</label>
                        <asp:TextBox ID="txt_uid" runat="server" CssClass="form-control" placeholder="Enter your User ID"></asp:TextBox>
                       
                    </div>
                     
                    <div class="mb-3">
                        <label for="txt_cmt" class="form-label text-white">Comment</label>
                        <asp:TextBox ID="txt_cmt" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4"  text="Write your feedback here..." placeholder="Write your feedback here..."></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="* Please enter your comment" ControlToValidate="txt_cmt" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                    </div>

                    <div class="form-check mb-4">
                        <input class="form-check-input" type="checkbox" id="input12">
                        <label class="form-check-label text-white" for="input12">Subscribe</label>
                    </div>

                    <div class="col-md-12">
				<div class="d-md-flex d-grid align-items-center gap-3">
								<asp:Button ID="Button1" runat="server" Text="Submit" class="btn btn-grd-primary px-4" OnClick="Button1_Click" ForeColor="White"/>
								<asp:Button ID="Button2" runat="server" Text="View Feedback" class="btn btn-grd-royal px-4" OnClick="Button2_Click" ForeColor="White"/>
				</div>
</div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
