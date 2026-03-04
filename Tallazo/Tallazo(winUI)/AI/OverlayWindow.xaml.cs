using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml.Media;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.UI;
using Windows.Foundation;
using System;

public sealed partial class OverlayWindow : Window
{
    private enum State { Idle, Drawing, Closing }
    private State _currentState = State.Idle;
    private readonly ObservableCollection<Point> _points = new();
    private Point _lastPoint;
    private bool _isClosed = false;

    public OverlayWindow()
    {
        this.InitializeComponent();
        // Configurar AppWindow para ser TopMost y Transparente
        var appWindow = this.AppWindow;
        appWindow.SetPresenter(AppWindowPresenterKind.FullScreen);
        // Habilitar Input
        this.Content = new Canvas() { Background = new SolidColorBrush(Colors.Transparent) };
        ((Canvas)this.Content).PointerPressed += OnPointerPressed;
        ((Canvas)this.Content).PointerMoved += OnPointerMoved;
    }

    private void InitializeComponent()
    {
        
    }

    public async Task<List<Point>> WaitForPolygonAsync()
    {
        var tcs = new TaskCompletionSource<List<Point>>();
        this.Closed += (s, e) => { if (!_isClosed) tcs.TrySetResult(_points.ToList()); };
        this.Activate(); // Correcto en WinUI 3
        return await tcs.Task;
    }

    private void OnPointerPressed(object sender, PointerRoutedEventArgs e)
    {
        var props = e.GetCurrentPoint((Canvas)this.Content).Properties;
        var pos = e.GetCurrentPoint((Canvas)this.Content).Position;

        if (props.IsLeftButtonPressed)
        {
            if (_currentState == State.Idle)
            {
                _points.Add(pos);
                _currentState = State.Drawing;
                _lastPoint = pos;
            }
            else if (_currentState == State.Drawing)
            {
                // Verificar cierre (distancia al inicio)
                if (VectorDistance(pos, _points.First()) < 10)
                {
                    _isClosed = true;
                    this.Close();
                }
                else
                {
                    _points.Add(pos);
                    _lastPoint = pos;
                }
            }
        }
        else if (props.IsRightButtonPressed)
        {
            // Undo
            if (_points.Count > 1)
            {
                _points.RemoveAt(_points.Count - 1);
                _lastPoint = _points.Last();
            }
            else if (_points.Count == 1)
            {
                _points.Clear();
                _currentState = State.Idle;
            }
        }
        // Redibujar líneas en el Canvas aquí
    }

    private void OnPointerMoved(object sender, PointerRoutedEventArgs e)
    {
        if (_currentState == State.Drawing)
        {
            // Actualizar línea temporal desde último punto hasta cursor
            _lastPoint = e.GetCurrentPoint((Canvas)this.Content).Position;
            // Redibujar
        }
    }

    private double VectorDistance(Point p1, Point p2) => Math.Sqrt(Math.Pow(p1.X - p2.X, 2) + Math.Pow(p1.Y - p2.Y, 2));
}