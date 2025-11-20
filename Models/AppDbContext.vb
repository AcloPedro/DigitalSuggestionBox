Imports System.Data.Entity

Namespace DigitalSuggestionBox.Models
    Public Class AppDbContext
        Inherits DbContext

        Public Sub New()
            MyBase.New("name=DigitalSuggestionBoxContext")
        End Sub

        Public Property Users As DbSet(Of User)
        Public Property Suggestions As DbSet(Of Suggestion)
        Public Property Comments As DbSet(Of Comment)
    End Class
End Namespace