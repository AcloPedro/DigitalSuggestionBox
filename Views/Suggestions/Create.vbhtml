Imports DigitalSuggestionBox.Models
ModelType Suggestion

Code
    Layout = "~/Views/Shared/_Layout.vbhtml"
End Code

<h2>Create Suggestion</h2>

Using Html.BeginForm()
<div class="mb-3">
Html.LabelFor(Function(m) m.Title)
Html.TextBoxFor(Function(m) m.Title, New With {.class = "form-control"})
Html.ValidationMessageFor(Function(m) m.Title, "", New With {.class = "text-danger"})
    </div>

    <div class="mb-3">
Html.LabelFor(Function(m) m.Description)
Html.TextAreaFor(Function(m) m.Description, New With {.class = "form-control"})
Html.ValidationMessageFor(Function(m) m.Description, "", New With {.class = "text-danger"})
    </div>

    <button type = "submit" class="btn btn-success">Submit</button>
End Using
