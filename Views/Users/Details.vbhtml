ModelType DigitalSuggestionBox.Models.User
Code
    ViewBag.Title = "User Details"
End Code

<h2>User Details</h2>

<div>
    <h4>Model.Name</h4>
    <p>Model.Email</p>
</div>

<p>
    Html.ActionLink("Edit", "Edit", New With {.id = Model.Id}) |
    Html.ActionLink("Back to List", "Index")
</p>
