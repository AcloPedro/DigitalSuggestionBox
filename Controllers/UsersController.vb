Imports System.Data.Entity
Imports System.Linq
Imports System.Web.Mvc
Imports DigitalSuggestionBox.Models

Namespace Controllers
    Public Class UsersController
        Inherits Controller

        Private db As New AppDbContext()

        ' GET: Users
        Function Index() As ActionResult
            Return View(db.Users.ToList())
        End Function

        ' GET: Users/Create
        Function Create() As ActionResult
            Return View()
        End Function

        ' POST: Users/Create
        <HttpPost()>
        <ValidateAntiForgeryToken()>
        Function Create(user As User) As ActionResult
            If ModelState.IsValid Then
                db.Users.Add(user)
                db.SaveChanges()
                Return RedirectToAction("Index")
            End If
            Return View(user)
        End Function

        ' GET: Users/Edit/5
        Function Edit(id As Integer?) As ActionResult
            If Not id.HasValue Then
                Return New HttpStatusCodeResult(400, "Bad Request")
            End If

            Dim user = db.Users.Find(id)
            If user Is Nothing Then
                Return HttpNotFound()
            End If
            Return View(user)
        End Function

        ' POST: Users/Edit/5
        <HttpPost()>
        <ValidateAntiForgeryToken()>
        Function Edit(user As User) As ActionResult
            If ModelState.IsValid Then
                db.Entry(user).State = EntityState.Modified
                db.SaveChanges()
                Return RedirectToAction("Index")
            End If
            Return View(user)
        End Function

        ' GET: Users/Delete/5
        Function Delete(id As Integer?) As ActionResult
            If Not id.HasValue Then
                Return New HttpStatusCodeResult(400, "Bad Request")
            End If

            Dim user = db.Users.Find(id)
            If user Is Nothing Then
                Return HttpNotFound()
            End If
            Return View(user)
        End Function

        ' POST: Users/Delete/5
        <HttpPost()>
        <ActionName("Delete")>
        <ValidateAntiForgeryToken()>
        Function DeleteConfirmed(id As Integer) As ActionResult
            Dim user = db.Users.Find(id)
            If user IsNot Nothing Then
                db.Users.Remove(user)
                db.SaveChanges()
            End If
            Return RedirectToAction("Index")
        End Function

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing Then
                db.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub
    End Class
End Namespace