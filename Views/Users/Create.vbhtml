ModelType DigitalSuggestionBox.Models.User
Code
    ViewBag.Title = "Create User"
End Code

<h2>Create User</h2>

Using Html.BeginForm()
Html.AntiForgeryToken()

<div class="mb-3">
    Html.TextBoxFor(Function(m) m.Title)
    Html.LabelFor(Function(m) m.Title)
    Html.ValidationMessageFor(Function(m) m.Title)

</div>

<div class="mb-3">
    Html.TextBoxFor(Function(m) m.Title)
    Html.LabelFor(Function(m) m.Title)
    Html.ValidationMessageFor(Function(m) m.Title)

</div>

<input type="submit" value="Create" class="btn btn-primary" />
End Using
