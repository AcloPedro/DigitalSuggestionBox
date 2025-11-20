ModelType DigitalSuggestionBox.Models.User
Code
    ViewBag.Title = "Delete User"
End Code

<h2>Delete User</h2>

<h3>Are you sure you want to delete this?</h3>

<div>
    <h4>Model.Name</h4>
    <p>Model.Email</p>
</div>

Using Html.BeginForm("DeleteConfirmed", "Users", FormMethod.Post)
Html.AntiForgeryToken()
Html.HiddenFor(Function(m) m.Id)
<input type="submit" value="Delete" class="btn btn-danger" /> |
Html.ActionLink("Back to List", "Index")
End Using
