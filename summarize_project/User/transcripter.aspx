<%@ Page Title="" Language="C#" MasterPageFile="~/User/Site2.Master" AutoEventWireup="true" CodeBehind="transcripter.aspx.cs" Inherits="summarize_project.User.WebForm8" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Youtube Transcriptor</title>
    <link rel="stylesheet" href="project/style.css">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div class="search">
         <asp:TextBox ID="txt_search" placeholder="Search" class="input-field" runat="server"></asp:TextBox>
<%--        <button class="btn" id="btn" onclick="yt()">Search</button>--%>
         <asp:Button ID="Button1" runat="server" Text="Search" class="btn" />
    </div>
    <div class="loading">
        <div class="loader" id="loader"></div>
    </div>
    <div class="container" id="container">
        <div class="title">
            <span class="vid-title" id="vid-title"></span>
        </div>
        <div class="video-details">
            <div id="video-container"></div>
            <span class="vid-desc" id="vid-desc"></span>
        </div>
    </div>
    <script src="project/app.js"></script>
</asp:Content>
