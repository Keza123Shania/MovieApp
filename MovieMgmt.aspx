<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" EnableEventValidation="False" CodeBehind="MovieMgmt.aspx.cs" Inherits="MovieApp.MovieMgmt" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Label ID="Label1" runat="server" Text="MOVIE APP" ForeColor="#7D0221" Font-Size="Larger" Font-Bold="True"></asp:Label> <br />
      <asp:Label ID="MessageLbl" runat="server" Text="" ></asp:Label> <br />

        <asp:Label ID="Label6" runat="server" Text="Movie ID"></asp:Label><br />
    <asp:TextBox ID="MovieIDBox"  runat="server"  CssClass="form-control" ReadOnly="true"></asp:TextBox><br />

    <asp:Label ID="Label2" runat="server" Text="Name"></asp:Label><br />
    <asp:TextBox ID="NameBox"  runat="server"  CssClass="form-control"></asp:TextBox><br />

    <asp:Label ID="Label3" runat="server" Text="Director"></asp:Label><br />
    <asp:TextBox ID="DirectorBox" runat="server"  CssClass="form-control"></asp:TextBox><br />

  <asp:Label ID="Label4" runat="server" Text="Description"></asp:Label><br />
  <asp:TextBox ID="DescriptionBox" runat="server"  CssClass="form-control"></asp:TextBox><br />

  <asp:Label ID="Label5" runat="server" Text="Rating"></asp:Label><br />
  <asp:TextBox ID="RatingBox" runat="server"  CssClass="form-control"></asp:TextBox><br />

     <div class="form-group">
     <asp:Button ID="SaveBtn" runat="server"  CssClass="btn btn-dark" Text="Save Movie" OnClick="SaveBtn_Click" />
     <asp:Button ID="UpdateBtn" runat="server" Text="Update" CssClass="btn btn-primary" OnClick="UpdateBtn_Click" />
     <asp:Button ID="DeleteBtn" runat="server" Text="Delete" CssClass="btn btn-danger" OnClick="DeleteBtn_Click" /> 
 </div>
    

    <br />
    <asp:GridView ID="MovieGridView" runat="server" CssClass="table" AutoGenerateColumns="False" OnRowCommand="MovieGridView_RowCommand"  >

         <Columns>
<asp:BoundField DataField="movieID" HeaderText="Movie ID" />
<asp:BoundField DataField="name" HeaderText="Movie Name" />
<asp:BoundField DataField="director" HeaderText="Director" />
<asp:BoundField DataField="rating" HeaderText="Rating" />
   
    
     <asp:TemplateField HeaderText="Action">
         <ItemTemplate>
             <asp:Button ID="editBtn" runat="server" Text="Edit" CssClass="btn btn-warning" CommandArgument='<%# Bind("movieID") %>' CommandName="EditView"/>
             <asp:Button ID="deleteBtn" runat="server" Text="Delete" CssClass="btn btn-danger" CommandArgument='<%# Bind("movieID") %>' CommandName="DeleteMovie" />
         </ItemTemplate>
     </asp:TemplateField>
        
 </Columns>
  </asp:GridView>
</asp:Content>
