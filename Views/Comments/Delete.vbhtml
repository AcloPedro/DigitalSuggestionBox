ModelType DigitalSuggestionBox.Models.Comment
Code
    ViewBag.Title = "Delete Comment"
End Code

<h2>Delete Comment</h2>

<h3>Are you sure?</h3>

<div>
    <p>Model.Text</p>
    <p>
        Suggestion: If (Model.Suggestion IsNot Nothing, Model.Suggestion.Title, "")</p>
</div>

Using Html.BeginForm("DeleteConfirmed", "Comments", FormMethod.Post)
Html.AntiForgeryToken()
Html.HiddenFor(Function(m) m.Id)
    <input type = "submit" value="Delete" class="btn btn-danger" /> |
Html.ActionLink("Back to List", "Index")
End Using
