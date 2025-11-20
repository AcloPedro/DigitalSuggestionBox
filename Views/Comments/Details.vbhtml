ModelType DigitalSuggestionBox.Models.Comment
Code
    ViewBag.Title = "Comment Details"
End Code

<h2>Comment Details</h2>

<p>Model.Text</p>
<p>
    Suggestion: If (Model.Suggestion IsNot Nothing, Model.Suggestion.Title, "")</p>
<p>User :If (Model.User IsNot Nothing, Model.User.Name, "")</p>

<p>
Html.ActionLink("Edit", "Edit", New With {.id = Model.Id}) |
Html.ActionLink("Back to List", "Index")
</p>
