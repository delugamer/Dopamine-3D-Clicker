using System;
using System.Media;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;

namespace Dopamine3D
{
    public partial class MainWindow : Window
    {
        private double puntos = 0;
        private double poderClic = 1;
        private double autoPorSegundo = 0;
        private int nivelHype = 1;

        private double costoClic = 10;
        private double costoVel = 25;
        private double costoAuto = 50;

        private double pulsoEscala = 0;
        private double sacudidaCamara = 0;
        private double acumuladorAuto = 0;

        public MainWindow()
        {
            InitializeComponent();
            ConstruirCubo3D();

            DispatcherTimer loop = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            loop.Tick += LoopFrame;
            loop.Start();
        }

        private void EmpezarJuego_Click(object sender, RoutedEventArgs e)
        {
            MenuPrincipal.Visibility = Visibility.Collapsed;
            EscenaJuego.Visibility = Visibility.Visible;
        }

        private void VolverMenu_Click(object sender, RoutedEventArgs e)
        {
            EscenaJuego.Visibility = Visibility.Collapsed;
            MenuPrincipal.Visibility = Visibility.Visible;
        }

        private void Salir_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();

        private void Viewport_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            RegistrarGolpe(poderClic);
        }

        private void RegistrarGolpe(double ganancia)
        {
            puntos += ganancia;

            double intensidad = Math.Min(1.0, 0.12 + nivelHype * 0.08);
            pulsoEscala = 0.25 + intensidad * 0.35;
            sacudidaCamara = 0.03 + intensidad * 0.14;

            try { SystemSounds.Asterisk.Play(); } catch { }
            ActualizarHUD();
        }

        private void ComprarClic_Click(object sender, RoutedEventArgs e)
        {
            if (puntos >= costoClic)
            {
                puntos -= costoClic;
                poderClic = Math.Round(poderClic * 1.65 + 1, 1);
                costoClic = Math.Round(costoClic * 1.85);
                ActualizarHUD();
            }
        }

        private void ComprarVelocidad_Click(object sender, RoutedEventArgs e)
        {
            if (puntos >= costoVel)
            {
                puntos -= costoVel;
                nivelHype++;
                costoVel = Math.Round(costoVel * 2.0);
                ActualizarColoresHype();
                ActualizarHUD();
            }
        }

        private void ComprarAuto_Click(object sender, RoutedEventArgs e)
        {
            if (puntos >= costoAuto)
            {
                puntos -= costoAuto;
                autoPorSegundo = Math.Round(autoPorSegundo * 1.5 + 2, 1);
                costoAuto = Math.Round(costoAuto * 1.9);
                ActualizarHUD();
            }
        }

        private void LoopFrame(object? sender, EventArgs e)
        {
            if (EscenaJuego.Visibility != Visibility.Visible) return;

            double velocidadGiro = 0.4 + Math.Pow(nivelHype, 1.45) * 1.3;
            RotacionNucleo.Angle = (RotacionNucleo.Angle + velocidadGiro) % 360;

            if (autoPorSegundo > 0)
            {
                acumuladorAuto += autoPorSegundo * 0.016;
                if (acumuladorAuto >= 1)
                {
                    double entregado = Math.Floor(acumuladorAuto);
                    acumuladorAuto -= entregado;
                    puntos += entregado;
                    pulsoEscala = Math.Max(pulsoEscala, Math.Min(0.45, 0.08 + nivelHype * 0.03));
                    ActualizarHUD();
                }
            }

            pulsoEscala *= 0.84;
            double escalaActual = 1.0 + pulsoEscala;
            EscalaNucleo.ScaleX = escalaActual;
            EscalaNucleo.ScaleY = escalaActual;
            EscalaNucleo.ScaleZ = escalaActual;

            double fovObjetivo = Math.Min(105, 60 + (nivelHype - 1) * 6.5);
            CamaraFP.FieldOfView += (fovObjetivo - CamaraFP.FieldOfView) * 0.15;

            if (sacudidaCamara > 0.001)
            {
                double dx = (Random.Shared.NextDouble() - 0.5) * 2 * sacudidaCamara;
                double dy = (Random.Shared.NextDouble() - 0.5) * 2 * sacudidaCamara;
                CamaraFP.Position = new Point3D(dx, 0.4 + dy, 5.5);
                sacudidaCamara *= 0.78;
            }
            else
            {
                CamaraFP.Position = new Point3D(0, 0.4, 5.5);
            }
        }

        private void ActualizarColoresHype()
        {
            Color objetivo = nivelHype switch
            {
                1 => Color.FromRgb(100, 116, 139),
                2 => Color.FromRgb(56, 189, 248),
                3 => Color.FromRgb(168, 85, 247),
                4 => Color.FromRgb(244, 63, 94),
                _ => Color.FromRgb(250, 204, 21)
            };
            ColorNucleo.Color = objetivo;
        }

        private void ActualizarHUD()
        {
            TxtPuntos.Text = $"DOPAMINA: {Math.Floor(puntos):N0}";
            string ritmoTexto = nivelHype == 1 ? "Lento" : nivelHype < 4 ? "Rápido" : "HIPER DOPAMINA";
            TxtStats.Text = $"Por clic: +{poderClic} | Auto: +{autoPorSegundo}/s | Nivel Hype: {nivelHype} ({ritmoTexto})";

            TxtBtnClic.Text = $"+ Poder de Clic (Costo: {costoClic:N0})";
            TxtBtnVel.Text = $"⚡ Giro y Ritmo (Costo: {costoVel:N0})";
            TxtBtnAuto.Text = $"🔥 Auto-Pulso /s (Costo: {costoAuto:N0})";
        }

        private void ConstruirCubo3D()
        {
            Point3DCollection pts = new Point3DCollection
            {
                new Point3D(-1,-1, 1), new Point3D( 1,-1, 1), new Point3D( 1, 1, 1), new Point3D(-1, 1, 1),
                new Point3D(-1,-1,-1), new Point3D(-1, 1,-1), new Point3D( 1, 1,-1), new Point3D( 1,-1,-1)
            };

            int[] tris =
            {
                0,1,2, 0,2,3, // frente
                7,6,5, 7,5,4, // atrás
                3,2,6, 3,6,5, // arriba
                4,0,3, 4,3,5, // izquierda
                1,7,6, 1,6,2, // derecha
                4,7,1, 4,1,0  // abajo
            };

            MallaNucleo.Positions = pts;
            MallaNucleo.TriangleIndices = new Int32Collection(tris);
        }
    }
}
