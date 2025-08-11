<%@ Page Title="" Language="C#" MasterPageFile="~/ML/Site1.Master" AutoEventWireup="true" CodeBehind="upd_summary.aspx.cs" Inherits="summarize_project.ML.WebForm5" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
         <main class="main-wrapper">
<div class="main-content">
  <!--breadcrumb-->
			<div class="page-breadcrumb d-none d-sm-flex align-items-center mb-3">
				<div class="breadcrumb-title pe-3">Summary</div>
				<div class="ps-3">
					<nav aria-label="breadcrumb">
						<ol class="breadcrumb mb-0 p-0">
							<li class="breadcrumb-item"><a href="javascript:;"><i class="bx bx-home-alt"></i></a>
							</li>
							<li class="breadcrumb-item active" aria-current="page">Summary Details</li>
						</ol>
					</nav>
				</div>
				<div class="ms-auto">
					<div class="btn-group">
						<button type="button" class="btn btn-primary">Settings</button>
						<button type="button" class="btn btn-primary split-bg-primary dropdown-toggle dropdown-toggle-split" data-bs-toggle="dropdown">	<span class="visually-hidden">Toggle Dropdown</span>
						</button>
						<div class="dropdown-menu dropdown-menu-right dropdown-menu-lg-end">	<a class="dropdown-item" href="javascript:;">Action</a>
							<a class="dropdown-item" href="javascript:;">Another action</a>
							<a class="dropdown-item" href="javascript:;">Something else here</a>
							<div class="dropdown-divider"></div>	<a class="dropdown-item" href="javascript:;">Separated link</a>
						</div>
					</div>
				</div>
			</div>
			<!--end breadcrumb-->
	<br />
     <div class="row">
      <div class="col-12 col-lg-12">
					<div class="card">
						<div class="card-body p-4">
							<h5 class="mb-4">Edit Summary</h5>
							
								
								<div class="col-md-12">
									<label for="input3" class="form-label">Upload Id</label>
									<asp:TextBox ID="txt_vid" runat="server" class="form-control"></asp:TextBox>	
										<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="* please enter the value" ControlToValidate="txt_vid" ForeColor="Red"></asp:RequiredFieldValidator>
								</div>
								<div class="col-md-12">
									<label for="input4" class="form-label">Summary</label>
									<asp:TextBox ID="txt_smry" runat="server" class="form-control" TextMode="MultiLine"></asp:TextBox>
										<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="* please enter the value" ControlToValidate="txt_smry" ForeColor="Red"></asp:RequiredFieldValidator>
								</div>
								<div class="col-md-12">
									<label for="input5" class="form-label">Date</label>
									<asp:TextBox ID="txt_crtndte" runat="server" class="form-control" TextMode="Date"></asp:TextBox>		
										<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="* please enter the value" ControlToValidate="txt_crtndte" ForeColor="Red"></asp:RequiredFieldValidator>
								</div>
								<div class="col-md-12">
									<label for="input6" class="form-label">Format</label>
									<asp:TextBox ID="txt_frmt" runat="server" class="form-control"></asp:TextBox>	
										<asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="* please enter the value" ControlToValidate="txt_frmt" ForeColor="Red"></asp:RequiredFieldValidator>
								</div>
								<br />
								<div class="col-md-12">
									<div class="form-check">
										<input class="form-check-input" type="checkbox" id="input12">
										<label class="form-check-label" for="input12">Check me out</label>
									</div>
								</div>
							<br />
								<div class="col-md-12">
									<div class="d-md-flex d-grid align-items-center gap-3">
										<asp:Button ID="Button1" runat="server" Text="Update" class="btn btn-grd-primary px-4" OnClick="Button1_Click" ForeColor="White"/>
										<asp:Button ID="Button2" runat="server" Text="Reset" class="btn btn-grd-royal px-4" OnClick="Button2_Click" ForeColor="White"/>
									</div>
								</div>
							
						</div>
		</div>			
      </div>
		</div>
	</div>
	</main>
</asp:Content>
