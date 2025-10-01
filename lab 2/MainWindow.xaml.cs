using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Timers;
using System.Windows;
using System.Windows.Media.Animation;
using Microsoft.Win32;

namespace lab_2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Subtitle> subtitles = new List<Subtitle>();
        private Timer subtitleTimer = new Timer(200);
        public MainWindow()
        {
            InitializeComponent();
            mediaPlayer.Volume = volumeSlider.Value;

            subtitleTimer.Elapsed += SubtitleTimer_Elapsed;
        }
        private void LoadVideoButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Video files (*.mp4;*.wmv)|*.mp4;*.wmv|All files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == true)
            {
                mediaPlayer.Source = new Uri(openFileDialog.FileName);
                mediaPlayer.Play();
            }
        }

        private void PlayButton_Click(object sender, RoutedEventArgs e) => mediaPlayer.Play();
        private void PauseButton_Click(object sender, RoutedEventArgs e) => mediaPlayer.Pause();
        private void StopButton_Click(object sender, RoutedEventArgs e) => mediaPlayer.Stop();

        private void VolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            mediaPlayer.Volume = volumeSlider.Value;
        }

        private void LoadSubtitlesButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Subtitle files (*.srt)|*.srt|All files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == true)
            {
                LoadSubtitles(openFileDialog.FileName);
                subtitleTimer.Start();
            }
        }

        private void LoadSubtitles(string filePath)
        {
            subtitles.Clear();
            string[] lines = File.ReadAllLines(filePath);
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Contains("-->"))
                {
                    string[] times = lines[i].Split(new string[] { " --> " }, StringSplitOptions.None);
                    TimeSpan start = TimeSpan.Parse(times[0].Replace(',', '.'));
                    TimeSpan end = TimeSpan.Parse(times[1].Replace(',', '.'));
                    string text = lines[i + 1];
                    subtitles.Add(new Subtitle { Start = start, End = end, Text = text });
                }
            }
        }

        private void SubtitleTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                TimeSpan currentTime = mediaPlayer.Position;
                Subtitle sub = subtitles.Find(s => currentTime >= s.Start && currentTime <= s.End);
                if (sub != null)
                    ShowSubtitle(sub.Text);
                else
                    HideSubtitle();
            });
        }

        private void ShowSubtitle(string text)
        {
            subtitleTextBlock.Text = text;

            DoubleAnimation fadeIn = new DoubleAnimation(0, 1, new Duration(TimeSpan.FromSeconds(0.5)));
            subtitleTextBlock.BeginAnimation(OpacityProperty, fadeIn);
        }

        private void HideSubtitle()
        {
            DoubleAnimation fadeOut = new DoubleAnimation(1, 0, new Duration(TimeSpan.FromSeconds(0.5)));
            subtitleTextBlock.BeginAnimation(OpacityProperty, fadeOut);
        }
    }

    public class Subtitle
    {
        public TimeSpan Start { get; set; }
        public TimeSpan End { get; set; }
        public string Text { get; set; }
    }
}

