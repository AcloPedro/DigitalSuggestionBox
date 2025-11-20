ModelType DigitalSuggestionBox.Models.Suggestion
Code
    ViewBag.Title = "Delete Suggestion"
End Code

<h2>Delete Suggestion</h2>

<h3>Are you sure?</h3>

<div>
    <h4>Model.Title</h4>
    <p>Model.Description</p>
</div>

Using Html.BeginForm("DeleteConfirmed", "Suggestions", FormMethod.Post)
    Html.AntiForgeryToken()
    Html.HiddenFor(Function(m) m.Id)
        <input type = "submit" value="Delete" class="btn btn-danger" /> |
    Html.ActionLink("Back to List", "Index")
End Using
