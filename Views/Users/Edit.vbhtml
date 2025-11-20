ModelType DigitalSuggestionBox.Models.User
Code
    ViewBag.Title = "Edit User"
End Code

<h2>Edit User</h2>

Using Html.BeginForm()
Html.AntiForgeryToken()
Html.HiddenFor(Function(m) m.Id)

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

<input type="submit" value="Save" class="btn btn-primary" />
End Using
