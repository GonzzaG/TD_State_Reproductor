namespace UI
{
    partial class Reproductor
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Reproductor));
            this.axWindowsMediaPlayer1 = new AxWMPLib.AxWindowsMediaPlayer();
            this.trackBarProgreso = new Guna.UI2.WinForms.Guna2TrackBar();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.reproductorForm = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.trackBarVolumen = new Guna.UI2.WinForms.Guna2TrackBar();
            this.toogleSwitchLoop = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.btnBucleActivate = new Guna.UI2.WinForms.Guna2Button();
            this.btnNext = new Guna.UI2.WinForms.Guna2Button();
            this.btnPause = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.btnPlay = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button2 = new Guna.UI2.WinForms.Guna2Button();
            this.lblNombreCancion = new Guna.UI2.WinForms.Guna2HtmlLabel();
            ((System.ComponentModel.ISupportInitialize)(this.axWindowsMediaPlayer1)).BeginInit();
            this.SuspendLayout();
            // 
            // axWindowsMediaPlayer1
            // 
            this.axWindowsMediaPlayer1.Enabled = true;
            this.axWindowsMediaPlayer1.Location = new System.Drawing.Point(100, 77);
            this.axWindowsMediaPlayer1.Name = "axWindowsMediaPlayer1";
            this.axWindowsMediaPlayer1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axWindowsMediaPlayer1.OcxState")));
            this.axWindowsMediaPlayer1.Size = new System.Drawing.Size(987, 322);
            this.axWindowsMediaPlayer1.TabIndex = 0;
            // 
            // trackBarProgreso
            // 
            this.trackBarProgreso.Location = new System.Drawing.Point(430, 592);
            this.trackBarProgreso.Maximum = 99999999;
            this.trackBarProgreso.MouseWheelBarPartitions = 2;
            this.trackBarProgreso.Name = "trackBarProgreso";
            this.trackBarProgreso.Size = new System.Drawing.Size(307, 23);
            this.trackBarProgreso.TabIndex = 5;
            this.trackBarProgreso.ThumbColor = System.Drawing.Color.LightSeaGreen;
            this.trackBarProgreso.Value = 0;
            this.trackBarProgreso.Scroll += new System.Windows.Forms.ScrollEventHandler(this.trackBarProgreso_Scroll);
            this.trackBarProgreso.MouseDown += new System.Windows.Forms.MouseEventHandler(this.trackBarProgreso_MouseDown);
            this.trackBarProgreso.MouseUp += new System.Windows.Forms.MouseEventHandler(this.trackBarProgreso_MouseUp);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // reproductorForm
            // 
            this.reproductorForm.AnimateWindow = true;
            this.reproductorForm.ContainerControl = this;
            this.reproductorForm.DockIndicatorColor = System.Drawing.Color.WhiteSmoke;
            this.reproductorForm.DockIndicatorTransparencyValue = 0.6D;
            this.reproductorForm.TransparentWhileDrag = true;
            // 
            // trackBarVolumen
            // 
            this.trackBarVolumen.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.trackBarVolumen.Location = new System.Drawing.Point(100, 421);
            this.trackBarVolumen.MouseWheelBarPartitions = 2;
            this.trackBarVolumen.Name = "trackBarVolumen";
            this.trackBarVolumen.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.trackBarVolumen.Size = new System.Drawing.Size(105, 32);
            this.trackBarVolumen.TabIndex = 6;
            this.trackBarVolumen.ThumbColor = System.Drawing.Color.LightSeaGreen;
            this.trackBarVolumen.Scroll += new System.Windows.Forms.ScrollEventHandler(this.trackBarVolumen_Scroll);
            // 
            // toogleSwitchLoop
            // 
            this.toogleSwitchLoop.Animated = true;
            this.toogleSwitchLoop.AutoRoundedCorners = true;
            this.toogleSwitchLoop.BorderStyle = System.Drawing.Drawing2D.DashStyle.Custom;
            this.toogleSwitchLoop.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.toogleSwitchLoop.CheckedState.BorderRadius = 18;
            this.toogleSwitchLoop.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.toogleSwitchLoop.CheckedState.InnerBorderColor = System.Drawing.Color.White;
            this.toogleSwitchLoop.CheckedState.InnerBorderRadius = 14;
            this.toogleSwitchLoop.CheckedState.InnerColor = System.Drawing.Color.White;
            this.toogleSwitchLoop.Location = new System.Drawing.Point(343, 474);
            this.toogleSwitchLoop.Name = "toogleSwitchLoop";
            this.toogleSwitchLoop.Size = new System.Drawing.Size(72, 38);
            this.toogleSwitchLoop.TabIndex = 11;
            this.toogleSwitchLoop.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.toogleSwitchLoop.UncheckedState.BorderRadius = 18;
            this.toogleSwitchLoop.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.toogleSwitchLoop.UncheckedState.InnerBorderColor = System.Drawing.Color.White;
            this.toogleSwitchLoop.UncheckedState.InnerBorderRadius = 14;
            this.toogleSwitchLoop.UncheckedState.InnerColor = System.Drawing.Color.White;
            this.toogleSwitchLoop.CheckedChanged += new System.EventHandler(this.toogleSwitchLoop_CheckedChanged);
            // 
            // btnBucleActivate
            // 
            this.btnBucleActivate.Animated = true;
            this.btnBucleActivate.AutoRoundedCorners = true;
            this.btnBucleActivate.BackColor = System.Drawing.Color.Transparent;
            this.btnBucleActivate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnBucleActivate.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.btnBucleActivate.BorderStyle = System.Drawing.Drawing2D.DashStyle.Custom;
            this.btnBucleActivate.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBucleActivate.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBucleActivate.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBucleActivate.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBucleActivate.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(80)))));
            this.btnBucleActivate.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.btnBucleActivate.ForeColor = System.Drawing.Color.White;
            this.btnBucleActivate.Image = global::UI.Properties.Resources.loop_icon;
            this.btnBucleActivate.ImageSize = new System.Drawing.Size(30, 30);
            this.btnBucleActivate.Location = new System.Drawing.Point(297, 477);
            this.btnBucleActivate.Name = "btnBucleActivate";
            this.btnBucleActivate.Size = new System.Drawing.Size(40, 32);
            this.btnBucleActivate.TabIndex = 10;
            this.btnBucleActivate.UseTransparentBackground = true;
            this.btnBucleActivate.Click += new System.EventHandler(this.btnBucleActivate_Click);
            // 
            // btnNext
            // 
            this.btnNext.Animated = true;
            this.btnNext.AutoRoundedCorners = true;
            this.btnNext.BackColor = System.Drawing.Color.Transparent;
            this.btnNext.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnNext.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.btnNext.BorderStyle = System.Drawing.Drawing2D.DashStyle.DashDotDot;
            this.btnNext.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnNext.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnNext.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnNext.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnNext.FillColor = System.Drawing.Color.WhiteSmoke;
            this.btnNext.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Image = ((System.Drawing.Image)(resources.GetObject("btnNext.Image")));
            this.btnNext.ImageSize = new System.Drawing.Size(70, 70);
            this.btnNext.Location = new System.Drawing.Point(659, 459);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(69, 70);
            this.btnNext.TabIndex = 7;
            this.btnNext.UseTransparentBackground = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnPause
            // 
            this.btnPause.Animated = true;
            this.btnPause.AutoRoundedCorners = true;
            this.btnPause.BackColor = System.Drawing.Color.Transparent;
            this.btnPause.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnPause.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.btnPause.BorderStyle = System.Drawing.Drawing2D.DashStyle.DashDotDot;
            this.btnPause.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPause.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPause.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPause.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPause.FillColor = System.Drawing.Color.WhiteSmoke;
            this.btnPause.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.btnPause.ForeColor = System.Drawing.Color.White;
            this.btnPause.Image = global::UI.Properties.Resources.pause_icon;
            this.btnPause.ImageSize = new System.Drawing.Size(70, 70);
            this.btnPause.Location = new System.Drawing.Point(758, 459);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(69, 70);
            this.btnPause.TabIndex = 4;
            this.btnPause.UseTransparentBackground = true;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            // 
            // guna2Button1
            // 
            this.guna2Button1.Animated = true;
            this.guna2Button1.AutoRoundedCorners = true;
            this.guna2Button1.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.guna2Button1.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.guna2Button1.BorderStyle = System.Drawing.Drawing2D.DashStyle.DashDotDot;
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button1.FillColor = System.Drawing.Color.WhiteSmoke;
            this.guna2Button1.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.guna2Button1.ForeColor = System.Drawing.Color.White;
            this.guna2Button1.Image = ((System.Drawing.Image)(resources.GetObject("guna2Button1.Image")));
            this.guna2Button1.ImageSize = new System.Drawing.Size(70, 70);
            this.guna2Button1.Location = new System.Drawing.Point(854, 459);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.Size = new System.Drawing.Size(69, 70);
            this.guna2Button1.TabIndex = 3;
            this.guna2Button1.UseTransparentBackground = true;
            this.guna2Button1.Click += new System.EventHandler(this.btnStopped_Click);
            // 
            // btnPlay
            // 
            this.btnPlay.Animated = true;
            this.btnPlay.AutoRoundedCorners = true;
            this.btnPlay.BackColor = System.Drawing.Color.Transparent;
            this.btnPlay.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnPlay.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.btnPlay.BorderStyle = System.Drawing.Drawing2D.DashStyle.DashDotDot;
            this.btnPlay.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPlay.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPlay.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPlay.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPlay.FillColor = System.Drawing.Color.WhiteSmoke;
            this.btnPlay.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.btnPlay.ForeColor = System.Drawing.Color.White;
            this.btnPlay.Image = global::UI.Properties.Resources.play_icon;
            this.btnPlay.ImageSize = new System.Drawing.Size(50, 50);
            this.btnPlay.Location = new System.Drawing.Point(531, 437);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(100, 100);
            this.btnPlay.TabIndex = 2;
            this.btnPlay.UseTransparentBackground = true;
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);
            // 
            // guna2Button2
            // 
            this.guna2Button2.Animated = true;
            this.guna2Button2.AutoRoundedCorners = true;
            this.guna2Button2.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.guna2Button2.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.guna2Button2.BorderStyle = System.Drawing.Drawing2D.DashStyle.DashDotDot;
            this.guna2Button2.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button2.FillColor = System.Drawing.Color.WhiteSmoke;
            this.guna2Button2.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.guna2Button2.ForeColor = System.Drawing.Color.White;
            this.guna2Button2.Image = global::UI.Properties.Resources.previus_icon;
            this.guna2Button2.ImageSize = new System.Drawing.Size(70, 70);
            this.guna2Button2.Location = new System.Drawing.Point(440, 459);
            this.guna2Button2.Name = "guna2Button2";
            this.guna2Button2.Size = new System.Drawing.Size(69, 70);
            this.guna2Button2.TabIndex = 12;
            this.guna2Button2.UseTransparentBackground = true;
            this.guna2Button2.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // lblNombreCancion
            // 
            this.lblNombreCancion.BackColor = System.Drawing.Color.Transparent;
            this.lblNombreCancion.Font = new System.Drawing.Font("Nirmala Text", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreCancion.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblNombreCancion.Location = new System.Drawing.Point(100, 29);
            this.lblNombreCancion.Name = "lblNombreCancion";
            this.lblNombreCancion.Size = new System.Drawing.Size(3, 2);
            this.lblNombreCancion.TabIndex = 13;
            // 
            // Reproductor
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(80)))));
            this.ClientSize = new System.Drawing.Size(1214, 646);
            this.Controls.Add(this.lblNombreCancion);
            this.Controls.Add(this.guna2Button2);
            this.Controls.Add(this.toogleSwitchLoop);
            this.Controls.Add(this.btnBucleActivate);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.trackBarVolumen);
            this.Controls.Add(this.trackBarProgreso);
            this.Controls.Add(this.btnPause);
            this.Controls.Add(this.guna2Button1);
            this.Controls.Add(this.btnPlay);
            this.Controls.Add(this.axWindowsMediaPlayer1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Reproductor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MediaMoonManager";
            this.Load += new System.EventHandler(this.Reproductor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.axWindowsMediaPlayer1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private AxWMPLib.AxWindowsMediaPlayer axWindowsMediaPlayer1;
        private Guna.UI2.WinForms.Guna2Button btnPlay;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Guna.UI2.WinForms.Guna2Button btnPause;
        private Guna.UI2.WinForms.Guna2TrackBar trackBarProgreso;
        private System.Windows.Forms.Timer timer1;
        private Guna.UI2.WinForms.Guna2BorderlessForm reproductorForm;
        private Guna.UI2.WinForms.Guna2TrackBar trackBarVolumen;
        private Guna.UI2.WinForms.Guna2Button btnBucleActivate;
        private Guna.UI2.WinForms.Guna2Button btnNext;
        private Guna.UI2.WinForms.Guna2ToggleSwitch toogleSwitchLoop;
        private Guna.UI2.WinForms.Guna2Button guna2Button2;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblNombreCancion;
    }
}

