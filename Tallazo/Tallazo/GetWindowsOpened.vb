Imports System.Runtime.InteropServices
Imports System.Text

Public Class GetWindowsOpened
    ' Declarar EnumWindows
    <DllImport("user32.dll")>
    Private Shared Function EnumWindows(callback As EnumWindowsProc, lParam As IntPtr) As Boolean
    End Function

    ' Declarar GetWindowText
    <DllImport("user32.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
    Private Shared Function GetWindowText(hWnd As IntPtr, lpString As StringBuilder, nMaxCount As Integer) As Integer
    End Function

    ' Delegado para la función callback
    Private Delegate Function EnumWindowsProc(hWnd As IntPtr, lParam As IntPtr) As Boolean
    Private Shared windowsList As List(Of String)
    Private Function EnumWindowCallback(hWnd As IntPtr, lParam As IntPtr) As Boolean
        Dim sb As New StringBuilder(256)
        Dim length As Integer = GetWindowText(hWnd, sb, sb.Capacity)
        If length > 0 Then
            windowsList.Add($"Ventana: {sb.ToString()} (Handle: {hWnd})")
        End If
        Return True
    End Function

    ' Método para iniciar la enumeración
    Public Function EnumerarVentanas() As List(Of String)
        windowsList = New List(Of String)
        EnumWindows(AddressOf EnumWindowCallback, IntPtr.Zero)
        Return windowsList
    End Function

End Class
