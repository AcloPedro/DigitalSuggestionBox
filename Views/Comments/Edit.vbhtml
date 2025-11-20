ModelType DigitalSuggestionBox.Models.Comment
Code
    ViewBag.Title = "Edit Comment"
End Code

<h2>Edit Comment</h2>

Using Html.BeginForm()
    Html.AntiForgeryToken()
    Html.HiddenFor(Function(m) m.Id)

<div class="mb-3">
    Html.TextBoxFor(Function(m) m.Title)
    Html.LabelFor(Function(m) m.Title)
    Html.ValidationMessageFor(Function(m) m.Title)

</div>

    <div class="mb-3">
Html.Label("Suggestion")
Html.DropDownList("SuggestionId", CType(ViewBag.Suggestions, SelectList), "Select Suggestion", New With {.class = "form-control"})
    </div>

    <div class="mb-3">
Html.Label("User (optional)")
Html.DropDownList("UserId", CType(ViewBag.Users, SelectList), "Select User (optional)", New With {.class = "form-control"})
    </div>

    <input type = "submit" value="Save" class="btn btn-primary" />
End Using
