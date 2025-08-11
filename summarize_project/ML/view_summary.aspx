<%@ Page Title="" Language="C#" MasterPageFile="~/ML/Site1.Master" AutoEventWireup="true" CodeBehind="view_summary.aspx.cs" Inherits="summarize_project.ML.WebForm8" %>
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
								<li class="breadcrumb-item active" aria-current="page">Summary Table</li>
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
					<div class="col-xl-12">
    <h6 class="mb-0 text-uppercase">View Summary</h6>
						<hr>
						<div class="card">
							<div class="card-body">
								<asp:GridView ID="GridView1" runat="server" class="table mb-0 table-hover" OnRowCommand="GridView1_RowCommand">
									<Columns>
    <asp:ButtonField CommandName="del" Text="Delete" >
    <ControlStyle ForeColor="Red"  />
    </asp:ButtonField>
    <asp:ButtonField CommandName="upd" Text="Update">
    <ControlStyle ForeColor="#0099FF" />
    </asp:ButtonField>
</Columns>
								</asp:GridView>
								</div>
							</div>
						</div>
			</div>
		</div>
		</main>
</asp:Content>
