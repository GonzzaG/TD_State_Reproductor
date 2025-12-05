using AxWMPLib;
using BE;
using BL;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UI
{
    public partial class Reproductor : Form
    {
        private ReproductorContext _context;
        bool usuarioMoviendoBarra = false;
        private Timer timerProgreso;

      

        public Reproductor()
        {
            InitializeComponent();
            InicializarReproductor();
        }

        private void InicializarReproductor()
        {
            var lista = CargarCanciones();
            _context = new ReproductorContext(lista);

            //axWindowsMediaPlayer1.PlayStateChange += AxWmp_PlayStateChange;

            axWindowsMediaPlayer1.PlayStateChange += axWindowsMediaPlayer1_PlayStateChange;
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {

            _context.Play();

            if (axWindowsMediaPlayer1.URL != _context.CancionActual.Archivo)
            {
                axWindowsMediaPlayer1.URL = _context.CancionActual.Archivo;
            }

            axWindowsMediaPlayer1.Ctlcontrols.play();
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            _context.Pause();
            axWindowsMediaPlayer1.Ctlcontrols.pause();
        }

        private void btnStopped_Click(object sender, EventArgs e)
        {
            _context.Stop();
            axWindowsMediaPlayer1.Ctlcontrols.stop();
        }


        private void btnNext_Click(object sender, EventArgs e)
        {
            _context.Next();

            ActualizarNombreCancion();
            axWindowsMediaPlayer1.URL = _context.CancionActual.Archivo;
            axWindowsMediaPlayer1.Ctlcontrols.play();
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            _context.Previous();

            ActualizarNombreCancion();
            axWindowsMediaPlayer1.URL = _context.CancionActual.Archivo;
            axWindowsMediaPlayer1.Ctlcontrols.play();
        }

        private void btnLoop_Click(object sender, EventArgs e)
        {
            _context.ChangeLoopState();
        }

        private List<Cancion> CargarCanciones()
        {
            var lista = new List<Cancion>();

            var archivos = Directory.GetFiles(@"C:\Users\Gonza\source\repos\TD_State\Musica", "*.m4a");

            foreach (var archivo in archivos)
            {
                lista.Add(new Cancion
                {
                    Titulo = Path.GetFileNameWithoutExtension(archivo),
                    Archivo = archivo
                });
            }

            return lista;
        }

        private void Reproductor_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = true;   // opcional
            this.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.Size = new Size(1230, 685);

            axWindowsMediaPlayer1.uiMode = "none";
            axWindowsMediaPlayer1.enableContextMenu = false;
            axWindowsMediaPlayer1.Ctlcontrols.stop();

            timer1.Interval = 500;
            timer1.Start();

            axWindowsMediaPlayer1.PlayStateChange += axWindowsMediaPlayer1_PlayStateChange;

        }

        private void trackBarProgreso_MouseUp(object sender, MouseEventArgs e)
        {
            usuarioMoviendoBarra = false;

            axWindowsMediaPlayer1.Ctlcontrols.currentPosition = trackBarProgreso.Value;
        }

        private void trackBarProgreso_MouseDown(object sender, MouseEventArgs e)
        {
            usuarioMoviendoBarra = true;

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (axWindowsMediaPlayer1.currentMedia == null) return;

            // Actualizamos la barra de progreso
            trackBarProgreso.Value = Math.Min((int)axWindowsMediaPlayer1.Ctlcontrols.currentPosition, trackBarProgreso.Maximum);

            // Revisa si la cancion terminó
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= axWindowsMediaPlayer1.currentMedia.duration)
            {
                _context.AvanzarCancion();
                ActualizarNombreCancion();
                // Reproducir la cancion siguiente
                axWindowsMediaPlayer1.URL = _context.CancionActual.Archivo;
                axWindowsMediaPlayer1.Ctlcontrols.play();
            }
        }

        private void axWindowsMediaPlayer1_PlayStateChange(object sender, _WMPOCXEvents_PlayStateChangeEvent e)
        {
            // Cuando empieza a reproducirse actualiza la duración de la barra
            if (axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying &&
                axWindowsMediaPlayer1.currentMedia != null)
            {
                trackBarProgreso.Maximum = (int)axWindowsMediaPlayer1.currentMedia.duration;
            }

            // Cuando termina la canción
            if (axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsMediaEnded)
            {
                _context.AvanzarCancion(); // Solo cambia el índice según loop
                ActualizarNombreCancion();
                axWindowsMediaPlayer1.URL = _context.CancionActual.Archivo;
                // Reproducir automatico
                axWindowsMediaPlayer1.Ctlcontrols.play(); 
            }

        }

        private void ActualizarNombreCancion()
        {
            if (_context.CancionActual != null)
            {
                lblNombreCancion.Text = Path.GetFileNameWithoutExtension(_context.CancionActual.Archivo);
            }
            else
            {
                lblNombreCancion.Text = string.Empty;
            }
        }


        private void trackBarVolumen_Scroll(object sender, ScrollEventArgs e)
        {
            axWindowsMediaPlayer1.settings.volume = trackBarVolumen.Value;
        }

        private void trackBarProgreso_Scroll(object sender, ScrollEventArgs e)
        {
            if (axWindowsMediaPlayer1.currentMedia != null)
            {
                axWindowsMediaPlayer1.Ctlcontrols.currentPosition = trackBarProgreso.Value;
            }
        }

        private void toogleSwitchLoop_CheckedChanged(object sender, EventArgs e)
        {
            _context.LoopStateActual.ChangeLoopState(_context);
        }

        private void btnBucleActivate_Click(object sender, EventArgs e)
        {
            toogleSwitchLoop.Checked = !toogleSwitchLoop.Checked;
        }
    }
}

