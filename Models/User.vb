Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Namespace DigitalSuggestionBox.Models
    Public Class User
        <Key>
        Public Property UserId As Integer

        <Required>
        <Display(Name:="Full Name")>
        <StringLength(100)>
        Public Property FullName As String

        <Required>
        <EmailAddress>
        <StringLength(100)>
        Public Property Email As String

        ' Navigation properties
        Public Overridable Property Suggestions As ICollection(Of Suggestion)

        Public Sub New()
            Suggestions = New List(Of Suggestion)()
        End Sub
    End Class
End Namespace