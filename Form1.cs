using LibVLCSharp.Shared;
using Microsoft.VisualBasic;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Media;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Timer = System.Timers.Timer;

namespace mikey;

public partial class Form1 : Form
{
    private static string[] _cards = Directory.GetFiles("cards", "*.jpg");
    private const int SevenId = 1;
    private const int EightId = 2;
    private static readonly Timer _timer = new Timer(TimeSpan.FromSeconds(3));
    private string _currentCard = string.Empty;
    private LibVLC _libVLC;
    private MediaPlayer _mp;
    private Queue<int> _lastCards;

    private KeyHandler _globalHandler { get; }
    public Form1()
    {
        InitializeComponent();
        _globalHandler = new KeyHandler(this);
        _globalHandler.Register(SevenId, Keys.NumPad7, KeyHandler.MOD_CONTROL);
        _globalHandler.Register(EightId, Keys.NumPad8, KeyHandler.MOD_CONTROL);
        _timer.Elapsed += _timer_Elapsed;
        _libVLC = new LibVLC();
        _mp = new MediaPlayer(_libVLC);
        _mp.EndReached += MediaPlayer_EndReached;
        _lastCards = [];
    }

    private void _timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
    {
        this.Invoke(() =>
        {
            PlayCard();
            pic.Visible = false;
            video.Visible = false;
            _currentCard = string.Empty;
        });
        _timer.Stop();
    }

    private void HandleHotkey(nint id = 0)
    {
        if (id == SevenId)
        {
            if (!string.IsNullOrWhiteSpace(_currentCard))
            {
                PlayCard();
                return;
            }
            var nextIdx = Random.Shared.Next(0, _cards.Length);
            while (_lastCards.Contains(nextIdx))
            {
                nextIdx = Random.Shared.Next(0, _cards.Length);
            }

            _lastCards.Enqueue(nextIdx);

            if (_lastCards.Count == 6)
            {
                _lastCards.Dequeue();
            }

            var image = _cards[nextIdx];
            video.Visible = false;
            _currentCard = Path.GetFileName(image);
            pic.Image = Image.FromFile(image);
            pic.Visible = true;
            PlayCard();
            _timer.Start();
        }
        else if (id == EightId && !string.IsNullOrWhiteSpace(_currentCard))
        {
            if (video.Visible)
            {
                return;
            }
            pic.Visible = false;
            video.Visible = true;
            _timer.Stop();
            var media = new Media(_libVLC, $"cards\\{_currentCard.Replace(".jpg", ".mp4")}");
            _mp.Play(media);
            media.Dispose();
        }
    }

    private void MediaPlayer_EndReached(object sender, EventArgs e)
    {
        this.Invoke(() =>
        {
            _currentCard = string.Empty;
            video.Visible = false;
            pic.Visible = false;
        });
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == KeyHandler.WM_HOTKEY_MSG_ID)
            HandleHotkey(m.WParam);
        base.WndProc(ref m);
    }

    private void video_Click(object sender, EventArgs e)
    {

    }

    private void Form1_Load(object sender, EventArgs e)
    {
        video.MediaPlayer = _mp;
    }

    private void PlayCard()
    {
        var card = _currentCard;

        if (string.IsNullOrWhiteSpace(card))
        {
            return;
        }

        var file = GetFile();
        var wavePlayer = new WaveOutEvent();
        var audioFile = new AudioFileReader(file);
        wavePlayer.Init(audioFile);
        wavePlayer.Play();


        string GetFile()
        {

            var selection = Random.Shared.Next(0, 6);

            var file = Path.GetFileNameWithoutExtension(card);

            if (selection == 5)
            {
                return $"cards\\{file}.mp3";
            }

            return $"cards\\{file}.{selection}.mp3";
        }
    }
}
