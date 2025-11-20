ModelType IEnumerable(Of DigitalSuggestionBox.Models.User)
Code
    ViewBag.Title = "Users"
End Code

<h2>Users</h2>

<p>
    Html.ActionLink("Create New", "Create")
</p>

<table class="table table-striped">
    <tr>
        <th>Name</th>
        <th>Email</th>
        <th>Actions</th>
    </tr>
    For Each item In Model
    
    <tr>
        <td>item.Name</td>
        <td>item.Email</td>
        <td>
            Html.ActionLink("Edit", "Edit", New With {.id = item.Id}) |
            Html.ActionLink("Details", "Details", New With {.id = item.Id}) |
            Html.ActionLink("Delete", "Delete", New With {.id = item.Id})
        </td>
    </tr>
    Next
</table>
