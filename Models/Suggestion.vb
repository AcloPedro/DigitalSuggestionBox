Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Namespace DigitalSuggestionBox.Models
    Public Class Suggestion
        <Key>
        Public Property SuggestionId As Integer

        <Required>
        <StringLength(200)>
        Public Property Title As String

        <Required>
        <DataType(DataType.MultilineText)>
        Public Property Message As String

        <Display(Name:="Date Submitted")>
        Public Property DateSubmitted As DateTime

        ' Foreign key
        Public Property UserId As Integer

        ' Navigation properties
        Public Overridable Property User As User
        Public Overridable Property Comments As ICollection(Of Comment)

        Public Sub New()
            DateSubmitted = DateTime.Now
            Comments = New List(Of Comment)()
        End Sub
    End Class
End Namespace