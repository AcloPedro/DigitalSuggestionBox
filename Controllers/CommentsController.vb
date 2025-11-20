Imports System.Linq
Imports System.Web.Mvc
Imports DigitalSuggestionBox.Models

Namespace Controllers
    Public Class CommentsController
        Inherits Controller

        Private Shared Comments As New List(Of Comment)()
        Private Shared Suggestions As New List(Of Suggestion)() ' you can remove this if using DB

        ' GET: Comments
        Function Index() As ActionResult
            Return View(Comments)
        End Function

        ' GET: Comments/Create
        Function Create() As ActionResult
            Return View()
        End Function

        ' POST: Comments/Create
        <HttpPost()>
        Function Create(comment As Comment) As ActionResult
            Try
                Dim newId As Integer = If(Comments.Count = 0, 1, Comments.Max(Function(c) c.Id) + 1)
                comment.Id = newId
                comment.CreatedAt = DateTime.Now
                Comments.Add(comment)
                Return RedirectToAction("Index")
            Catch
                Return View()
            End Try
        End Function

        ' GET: Comments/Delete/5
        Function Delete(id As Integer) As ActionResult
            Dim comment = Comments.FirstOrDefault(Function(c) c.Id = id)
            If comment Is Nothing Then Return HttpNotFound()
            Return View(comment)
        End Function

        ' POST: Comments/Delete/5
        <HttpPost()>
        Function DeleteConfirmed(id As Integer) As ActionResult
            Try
                Dim comment = Comments.FirstOrDefault(Function(c) c.Id = id)
                If comment IsNot Nothing Then Comments.Remove(comment)
                Return RedirectToAction("Index")
            Catch
                Return View()
            End Try
        End Function

    End Class
End Namespace
