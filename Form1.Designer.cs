using System.Drawing;
using System.Windows.Forms;

namespace mikey;

partial class Form1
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
        pic = new PictureBox();
        video = new LibVLCSharp.WinForms.VideoView();
        ((System.ComponentModel.ISupportInitialize)pic).BeginInit();
        ((System.ComponentModel.ISupportInitialize)video).BeginInit();
        SuspendLayout();
        // 
        // pic
        // 
        pic.Location = new Point(-1, -1);
        pic.Name = "pic";
        pic.Size = new Size(1200, 1200);
        pic.SizeMode = PictureBoxSizeMode.StretchImage;
        pic.TabIndex = 0;
        pic.TabStop = false;
        pic.Visible = false;
        // 
        // video
        // 
        video.BackColor = Color.Black;
        video.Dock = DockStyle.Fill;
        video.Location = new Point(0, 0);
        video.MediaPlayer = null;
        video.Name = "video";
        video.Size = new Size(1184, 1161);
        video.TabIndex = 1;
        video.Text = "video";
        video.Visible = false;
        video.Click += video_Click;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.Lime;
        ClientSize = new Size(1184, 1161);
        Controls.Add(video);
        Controls.Add(pic);
        Name = "Form1";
        Text = "MikeyLand";
        TransparencyKey = Color.Lime;
        Load += Form1_Load;
        ((System.ComponentModel.ISupportInitialize)pic).EndInit();
        ((System.ComponentModel.ISupportInitialize)video).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private PictureBox pic;
    private LibVLCSharp.WinForms.VideoView video;
}
