namespace JC_Boutique
{
    partial class Loggin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Loggin));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            splitContainer1 = new SplitContainer();
            btnsalida = new FontAwesome.Sharp.IconButton();
            btnLogin = new FontAwesome.Sharp.IconButton();
            iconPictureBox1 = new FontAwesome.Sharp.IconPictureBox();
            btnver = new FontAwesome.Sharp.IconButton();
            Contraseña = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2TBContraseña = new Guna.UI2.WinForms.Guna2TextBox();
            guna2TBUsuario = new Guna.UI2.WinForms.Guna2TextBox();
            guna2Usuario = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2Version = new Guna.UI2.WinForms.Guna2HtmlLabel();
            iconSplitButton1 = new FontAwesome.Sharp.IconSplitButton();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox1).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.BackColor = Color.Transparent;
            splitContainer1.Panel1.BackgroundImage = Properties.Resources.fondo_texturizado_horinzontal1;
            splitContainer1.Panel1.Controls.Add(btnsalida);
            splitContainer1.Panel1.Paint += splitContainer1_Panel1_Paint;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.BackgroundImage = (Image)resources.GetObject("splitContainer1.Panel2.BackgroundImage");
            splitContainer1.Panel2.BackgroundImageLayout = ImageLayout.Stretch;
            splitContainer1.Panel2.Controls.Add(btnLogin);
            splitContainer1.Panel2.Controls.Add(iconPictureBox1);
            splitContainer1.Panel2.Controls.Add(btnver);
            splitContainer1.Panel2.Controls.Add(Contraseña);
            splitContainer1.Panel2.Controls.Add(guna2TBContraseña);
            splitContainer1.Panel2.Controls.Add(guna2TBUsuario);
            splitContainer1.Panel2.Controls.Add(guna2Usuario);
            splitContainer1.Panel2.Controls.Add(guna2Version);
            splitContainer1.Panel2.Paint += splitContainer1_Panel2_Paint;
            splitContainer1.Size = new Size(1163, 723);
            splitContainer1.SplitterDistance = 102;
            splitContainer1.TabIndex = 0;
            // 
            // btnsalida
            // 
            btnsalida.BackColor = Color.Transparent;
            btnsalida.Cursor = Cursors.Hand;
            btnsalida.FlatStyle = FlatStyle.Flat;
            btnsalida.ForeColor = SystemColors.ControlDarkDark;
            btnsalida.IconChar = FontAwesome.Sharp.IconChar.SignOutAlt;
            btnsalida.IconColor = Color.SandyBrown;
            btnsalida.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnsalida.IconSize = 60;
            btnsalida.Location = new Point(3, 3);
            btnsalida.Name = "btnsalida";
            btnsalida.Size = new Size(69, 72);
            btnsalida.TabIndex = 6;
            btnsalida.UseVisualStyleBackColor = false;
            btnsalida.Click += btnsalida_Click;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.Transparent;
            btnLogin.IconChar = FontAwesome.Sharp.IconChar.LockOpen;
            btnLogin.IconColor = Color.DimGray;
            btnLogin.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnLogin.Location = new Point(201, 358);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(205, 60);
            btnLogin.TabIndex = 7;
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // iconPictureBox1
            // 
            iconPictureBox1.BackColor = Color.Transparent;
            iconPictureBox1.ForeColor = Color.DimGray;
            iconPictureBox1.IconChar = FontAwesome.Sharp.IconChar.UserLock;
            iconPictureBox1.IconColor = Color.DimGray;
            iconPictureBox1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox1.IconSize = 332;
            iconPictureBox1.Location = new Point(625, 86);
            iconPictureBox1.Name = "iconPictureBox1";
            iconPictureBox1.Size = new Size(340, 332);
            iconPictureBox1.TabIndex = 6;
            iconPictureBox1.TabStop = false;
            // 
            // btnver
            // 
            btnver.BackColor = Color.Moccasin;
            btnver.FlatStyle = FlatStyle.Flat;
            btnver.ForeColor = Color.Moccasin;
            btnver.IconChar = FontAwesome.Sharp.IconChar.Eye;
            btnver.IconColor = Color.Black;
            btnver.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnver.IconSize = 25;
            btnver.Location = new Point(473, 298);
            btnver.Name = "btnver";
            btnver.Size = new Size(20, 40);
            btnver.TabIndex = 5;
            btnver.UseVisualStyleBackColor = false;
            btnver.Click += btnver_Click;
            // 
            // Contraseña
            // 
            Contraseña.BackColor = Color.Transparent;
            Contraseña.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Contraseña.Location = new Point(133, 252);
            Contraseña.Name = "Contraseña";
            Contraseña.Size = new Size(137, 39);
            Contraseña.TabIndex = 4;
            Contraseña.Text = "Contraseña";
            // 
            // guna2TBContraseña
            // 
            guna2TBContraseña.Animated = true;
            guna2TBContraseña.AutoCompleteMode = AutoCompleteMode.Suggest;
            guna2TBContraseña.BackColor = Color.Transparent;
            guna2TBContraseña.BorderColor = Color.Moccasin;
            guna2TBContraseña.BorderRadius = 5;
            guna2TBContraseña.Cursor = Cursors.IBeam;
            guna2TBContraseña.CustomizableEdges = customizableEdges1;
            guna2TBContraseña.DefaultText = "Ingrese tu contraseña";
            guna2TBContraseña.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            guna2TBContraseña.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            guna2TBContraseña.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            guna2TBContraseña.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            guna2TBContraseña.FillColor = Color.Moccasin;
            guna2TBContraseña.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            guna2TBContraseña.Font = new Font("Segoe UI", 9F);
            guna2TBContraseña.ForeColor = Color.Gray;
            guna2TBContraseña.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            guna2TBContraseña.Location = new Point(133, 298);
            guna2TBContraseña.Margin = new Padding(3, 4, 3, 4);
            guna2TBContraseña.Multiline = true;
            guna2TBContraseña.Name = "guna2TBContraseña";
            guna2TBContraseña.PlaceholderForeColor = Color.Transparent;
            guna2TBContraseña.PlaceholderText = "";
            guna2TBContraseña.SelectedText = "";
            guna2TBContraseña.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2TBContraseña.Size = new Size(370, 40);
            guna2TBContraseña.TabIndex = 3;
            // 
            // guna2TBUsuario
            // 
            guna2TBUsuario.Animated = true;
            guna2TBUsuario.AutoCompleteMode = AutoCompleteMode.Suggest;
            guna2TBUsuario.BackColor = Color.Transparent;
            guna2TBUsuario.BorderColor = Color.Moccasin;
            guna2TBUsuario.BorderRadius = 5;
            guna2TBUsuario.Cursor = Cursors.IBeam;
            guna2TBUsuario.CustomizableEdges = customizableEdges3;
            guna2TBUsuario.DefaultText = "Ingrese tu usuario";
            guna2TBUsuario.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            guna2TBUsuario.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            guna2TBUsuario.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            guna2TBUsuario.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            guna2TBUsuario.FillColor = Color.Moccasin;
            guna2TBUsuario.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            guna2TBUsuario.Font = new Font("Segoe UI", 9F);
            guna2TBUsuario.ForeColor = Color.Gray;
            guna2TBUsuario.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            guna2TBUsuario.Location = new Point(133, 180);
            guna2TBUsuario.Margin = new Padding(3, 4, 3, 4);
            guna2TBUsuario.Multiline = true;
            guna2TBUsuario.Name = "guna2TBUsuario";
            guna2TBUsuario.PlaceholderForeColor = Color.Transparent;
            guna2TBUsuario.PlaceholderText = "";
            guna2TBUsuario.SelectedText = "";
            guna2TBUsuario.ShadowDecoration.CustomizableEdges = customizableEdges4;
            guna2TBUsuario.Size = new Size(370, 40);
            guna2TBUsuario.TabIndex = 2;
            // 
            // guna2Usuario
            // 
            guna2Usuario.BackColor = Color.Transparent;
            guna2Usuario.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guna2Usuario.Location = new Point(133, 134);
            guna2Usuario.Name = "guna2Usuario";
            guna2Usuario.Size = new Size(94, 39);
            guna2Usuario.TabIndex = 1;
            guna2Usuario.Text = "Usuario";
            // 
            // guna2Version
            // 
            guna2Version.BackColor = Color.Transparent;
            guna2Version.Font = new Font("Segoe UI", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            guna2Version.Location = new Point(12, 592);
            guna2Version.Name = "guna2Version";
            guna2Version.Size = new Size(89, 25);
            guna2Version.TabIndex = 0;
            guna2Version.Text = "Version 1.0.";
            // 
            // iconSplitButton1
            // 
            iconSplitButton1.Flip = FontAwesome.Sharp.FlipOrientation.Normal;
            iconSplitButton1.IconChar = FontAwesome.Sharp.IconChar.None;
            iconSplitButton1.IconColor = Color.Black;
            iconSplitButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconSplitButton1.IconSize = 48;
            iconSplitButton1.Name = "iconSplitButton1";
            iconSplitButton1.Rotation = 0D;
            iconSplitButton1.Size = new Size(23, 23);
            iconSplitButton1.Text = "iconSplitButton1";
            // 
            // Loggin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1163, 723);
            Controls.Add(splitContainer1);
            FormBorderStyle = FormBorderStyle.None;
            HelpButton = true;
            Name = "Loggin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Loggin";
            Load += Loggin_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)iconPictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2Version;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2Usuario;
        private Guna.UI2.WinForms.Guna2TextBox guna2TBUsuario;
        private Guna.UI2.WinForms.Guna2HtmlLabel Contraseña;
        private Guna.UI2.WinForms.Guna2TextBox guna2TBContraseña;
        private FontAwesome.Sharp.IconButton btnver;
        private FontAwesome.Sharp.IconSplitButton iconSplitButton1;
        private FontAwesome.Sharp.IconButton btnsalida;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox1;
        private FontAwesome.Sharp.IconButton btnLogin;
    }
}
