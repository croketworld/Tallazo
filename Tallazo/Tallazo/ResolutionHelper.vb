Public Class ResolutionHelper
    Public Shared Function GetBiggestScreenWorkingArea() As Rectangle
        Return Screen.AllScreens.OrderByDescending(Of Integer)(Function(x)
                                                                   Return x.WorkingArea.X
                                                               End Function).FirstOrDefault().WorkingArea
    End Function
    Public Shared Function GetPrimaryScreenWorkingArea() As Rectangle
        Return Screen.PrimaryScreen.WorkingArea
    End Function

    Public Shared Function GetBiggestScreenResolution() As Point
        Dim rectan = GetBiggestScreenWorkingArea()
        Return New Point(rectan.X, rectan.Y)
    End Function
    Public Shared Function GetPrimaryScreenResolution() As Point
        Dim rectan = GetPrimaryScreenWorkingArea()
        Return New Point(rectan.X, rectan.Y)
    End Function

    Public Shared Function GetResolutionsList(Optional max As Point = Nothing) As String()
        Dim resus = Resoluciones.All()
        If (max <> Nothing) Then
            resus = resus.Where(Function(k)
                                    Return k.X <= max.X And k.Y <= max.Y
                                End Function)
        End If
        Dim res As New List(Of String)
        For Each re As Point In resus
            res.Add(re.ToString())
        Next

        Return res.ToArray()
    End Function

End Class
