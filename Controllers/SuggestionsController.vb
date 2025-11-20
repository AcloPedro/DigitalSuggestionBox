Imports System.Linq
Imports System.Web.Mvc
Imports DigitalSuggestionBox.DigitalSuggestionBox.Models
Imports DigitalSuggestionBox.Models

Namespace Controllers
    Public Class SuggestionsController
        Inherits Controller

        Private Shared Suggestions As New List(Of Suggestion)()

        ' GET: Suggestions
        Function Index() As ActionResult
            Return View(Suggestions)
        End Function

        ' GET: Suggestions/Create
        Function Create() As ActionResult
            Return View()
        End Function

        ' POST: Suggestions/Create
        <HttpPost()>
        Function Create(suggestion As Suggestion) As ActionResult
            Try
                Dim newId As Integer = If(Suggestions.Count = 0, 1, Suggestions.Max(Function(s) s.Id) + 1)
                suggestion.Id = newId
                suggestion.CreatedAt = DateTime.Now
                Suggestions.Add(suggestion)
                Return RedirectToAction("Index")
            Catch
                Return View()
            End Try
        End Function

        ' GET: Suggestions/Edit/5
        Function Edit(id As Integer) As ActionResult
            Dim suggestion = Suggestions.FirstOrDefault(Function(s) s.Id = id)
            If suggestion Is Nothing Then Return HttpNotFound()
            Return View(suggestion)
        End Function

        ' POST: Suggestions/Edit/5
        <HttpPost()>
        Function Edit(id As Integer, suggestion As Suggestion) As ActionResult
            Try
                Dim existing = Suggestions.FirstOrDefault(Function(s) s.Id = id)
                If existing IsNot Nothing Then
                    existing.Title = suggestion.Title
                    existing.Description = suggestion.Description
                End If
                Return RedirectToAction("Index")
            Catch
                Return View()
            End Try
        End Function

        ' GET: Suggestions/Delete/5
        Function Delete(id As Integer) As ActionResult
            Dim suggestion = Suggestions.FirstOrDefault(Function(s) s.Id = id)
            If suggestion Is Nothing Then Return HttpNotFound()
            Return View(suggestion)
        End Function

        ' POST: Suggestions/Delete/5
        <HttpPost()>
        Function DeleteConfirmed(id As Integer) As ActionResult
            Try
                Dim suggestion = Suggestions.FirstOrDefault(Function(s) s.Id = id)
                If suggestion IsNot Nothing Then Suggestions.Remove(suggestion)
                Return RedirectToAction("Index")
            Catch
                Return View()
            End Try
        End Function

    End Class
End Namespace
