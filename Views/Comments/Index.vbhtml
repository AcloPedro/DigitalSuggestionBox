ModelType IEnumerable(Of DigitalSuggestionBox.Models.Comment)
Code
    ViewBag.Title = "Comments"
End Code

<h2>Comments</h2>

<p>
    Html.ActionLink("Create New", "Create")
</p>

<table class="table table-striped">
    <tr>
        <th>Comment</th>
        <th>Suggestion</th>
        <th>User</th>
        <th>Actions</th>
    </tr>
    For Each item In Model
        <tr>
            <td>item.Text</td>
            <td>
                If (item.Suggestion IsNot Nothing, item.Suggestion.Title, "")</td>
        <td>If (item.User IsNot Nothing, item.User.Name, "")</td>
<td>
Html.ActionLink("Edit", "Edit", New With {.id = item.Id}) |
Html.ActionLink("Details", "Details", New With {.id = item.Id}) |
Html.ActionLink("Delete", "Delete", New With {.id = item.Id})
        </td>
    </tr>
Next
</table>
