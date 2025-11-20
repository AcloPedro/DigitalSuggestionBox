Imports DigitalSuggestionBox.Models
ModelType List(Of Suggestion)

Code
    Layout = "~/Views/Shared/_Layout.vbhtml"
End Code

<h2>Suggestions</h2>
<p>
    Html.ActionLink("Add New Suggestion", "Create", Nothing, New With {.class = "btn btn-primary"})
</p>

<table class="table table-striped">
    <thead>
        <tr>
            <th>Title</th>
            <th>Description</th>
        </tr>
    </thead>
    <tbody>
        For Each s In Model
            <tr>
                <td>s.Title</td>
                <td>s.Description</td>
            </tr>
        Next
    </tbody>
</table>
