Public Class Resoluciones
    Public Shared ReadOnly Property w4096x2160 As Point
        Get
            Return New Point(4096, 2160)
        End Get
    End Property
    Public Shared ReadOnly Property w3840x2160 As Point
        Get
            Return New Point(3840, 2160)
        End Get
    End Property

    Public Shared ReadOnly Property w2560x2048 As Point
        Get
            Return New Point(2560, 2048)
        End Get
    End Property
    Public Shared ReadOnly Property w2560x1920 As Point
        Get
            Return New Point(2560, 1920)
        End Get
    End Property
    Public Shared ReadOnly Property w2560x1600 As Point
        Get
            Return New Point(2560, 1600)
        End Get
    End Property
    Public Shared ReadOnly Property w2560x1440 As Point
        Get
            Return New Point(2560, 1440)
        End Get
    End Property

    Public Shared ReadOnly Property w2048x1536 As Point
        Get
            Return New Point(2048, 1536)
        End Get
    End Property
    Public Shared ReadOnly Property w2048x1152 As Point
        Get
            Return New Point(2048, 1152)
        End Get
    End Property

    Public Shared ReadOnly Property w1920x1440 As Point
        Get
            Return New Point(1920, 1440)
        End Get
    End Property
    Public Shared ReadOnly Property w1920x1200 As Point
        Get
            Return New Point(1920, 1200)
        End Get
    End Property
    Public Shared ReadOnly Property w1920x1080 As Point
        Get
            Return New Point(1920, 1080)
        End Get
    End Property

    Public Shared ReadOnly Property w1856x1392 As Point
        Get
            Return New Point(1856, 1392)
        End Get
    End Property
    Public Shared ReadOnly Property w1792x1344 As Point
        Get
            Return New Point(1856, 1392)
        End Get
    End Property
    Public Shared ReadOnly Property w1680x1050 As Point
        Get
            Return New Point(1680, 1050)
        End Get
    End Property

    Public Shared ReadOnly Property w1600x1200 As Point
        Get
            Return New Point(1600, 1200)
        End Get
    End Property
    Public Shared ReadOnly Property w1600x900 As Point
        Get
            Return New Point(1600, 900)
        End Get
    End Property

    Public Shared ReadOnly Property w1440x900 As Point
        Get
            Return New Point(1440, 900)
        End Get
    End Property
    Public Shared ReadOnly Property w1400x1050 As Point
        Get
            Return New Point(1400, 1050)
        End Get
    End Property

    Public Shared ReadOnly Property w1366x768 As Point
        Get
            Return New Point(1366, 768)
        End Get
    End Property
    Public Shared ReadOnly Property w1360x768 As Point
        Get
            Return New Point(1360, 768)
        End Get
    End Property

    Public Shared ReadOnly Property w1280x1024 As Point
        Get
            Return New Point(1280, 1024)
        End Get
    End Property
    Public Shared ReadOnly Property w1280x960 As Point
        Get
            Return New Point(1280, 960)
        End Get
    End Property
    Public Shared ReadOnly Property w1280x800 As Point
        Get
            Return New Point(1280, 800)
        End Get
    End Property
    Public Shared ReadOnly Property w1280x768 As Point
        Get
            Return New Point(1280, 768)
        End Get
    End Property
    Public Shared ReadOnly Property w1280x720 As Point
        Get
            Return New Point(1280, 720)
        End Get
    End Property
    Public Shared ReadOnly Property w1280x600 As Point
        Get
            Return New Point(1280, 600)
        End Get
    End Property

    Public Shared ReadOnly Property w1152x864 As Point
        Get
            Return New Point(1152, 864)
        End Get
    End Property

    Public Shared ReadOnly Property w1024x768 As Point
        Get
            Return New Point(1024, 768)
        End Get
    End Property
    Public Shared ReadOnly Property w800x600 As Point
        Get
            Return New Point(800, 600)
        End Get
    End Property

    Public Shared Function All() As Point()
        Return New Point() {
            w4096x2160,
            w3840x2160,
            w2560x2048,
            w2560x1920,
            w2560x1600,
            w2560x1440,
            w2048x1536,
            w2048x1152,
            w1920x1440,
            w1920x1200,
            w1920x1080,
            w1856x1392,
            w1792x1344,
            w1680x1050,
            w1600x1200,
            w1600x900,
            w1440x900,
            w1400x1050,
            w1366x768,
            w1360x768,
            w1280x1024,
            w1280x960,
            w1280x800,
            w1280x768,
            w1280x720,
            w1280x600,
            w1152x864,
            w1024x768
        }
    End Function



    Public Shared Function GetByMaxWidth(widthMax As Integer) As Point
        Return All().Where(Function(o) o.X <= widthMax).OrderByDescending(Of Integer)(Function(k) k.X).FirstOrDefault()
    End Function

    Public Shared Function GetByMaxHeight(heightMax As Integer) As Point
        Return All().Where(Function(o) o.Y <= heightMax).OrderByDescending(Of Integer)(Function(k) k.Y).FirstOrDefault()
    End Function

    ''' <summary>
    ''' Devuelve la resolución máxima disponible
    ''' </summary>
    ''' <param name="max">el m´´aximo, se devolverá una resolución inferior o exacta lo más cercana posible</param>
    ''' <returns></returns>
    Public Shared Function GetMax(max As Point) As Point
        Return All().Where(Function(o) o.Y <= max.Y And o.X <= max.X).OrderByDescending(Of Integer)(Function(k) k.X).FirstOrDefault()
    End Function

    ''' <summary>
    ''' Devuelve la resolución más pequeña disponible
    ''' </summary>
    ''' <param name="min">el mínimo, se devolverá una resolución superior o exacta lo más cercana a éste punto</param>
    ''' <returns></returns>
    Public Shared Function GetMin(min As Point) As Point
        Return All().Where(Function(o) o.Y >= min.Y And o.X >= min.X).OrderBy(Of Integer)(Function(k) k.X).FirstOrDefault()
    End Function
End Class