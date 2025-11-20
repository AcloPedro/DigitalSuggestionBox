Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Namespace DigitalSuggestionBox.Models
    Public Class Comment
        <Key>
        Public Property CommentId As Integer

        <Required>
        <DataType(DataType.MultilineText)>
        <Display(Name:="Comment")>
        Public Property CommentText As String

        <Display(Name:="Date Posted")>
        Public Property DatePosted As DateTime

        ' Foreign key
        Public Property SuggestionId As Integer

        ' Navigation properties
        Public Overridable Property Suggestion As Suggestion

        Public Sub New()
            DatePosted = DateTime.Now
        End Sub
    End Class
End Namespace