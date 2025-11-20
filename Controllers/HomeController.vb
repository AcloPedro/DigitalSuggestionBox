
Imports System.Linq
Imports System.Web.Mvc
Imports DigitalSuggestionBox.Models

Namespace Controllers
    Public Class HomeController
        Inherits Controller

        Function Index() As ActionResult
            Return View()
        End Function

        Function About() As ActionResult
            ViewBag.Message = "Your application description page."
            Return View()
        End Function

        Function Contact() As ActionResult
            ViewBag.Message = "Your contact page."
            Return View()
        End Function

    End Class
End Namespace
