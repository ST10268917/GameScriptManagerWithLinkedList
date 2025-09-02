using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using GameScriptManager.Models;

namespace GameScriptManager
{
    public partial class MainWindow : Window
    {
        private readonly StoryLinkedList _list = new StoryLinkedList();
        private List<StoryNode> _ordered = new();
        private int _index = 0;

        public MainWindow()
        {
            InitializeComponent();

            // Run after everything is constructed
            Loaded += (_, __) =>
            {
                FullRadio.IsChecked = true;  // set default view now
                LoadAndSortSample();         // now safe to touch FullView/LineView children
            };
        }

        private void LoadAndSortSample()
        {
            _list.Clear();
            foreach (var (n, t) in GetSample())
                _list.AddLast(n, t);

            _list.InsertionSort();
            _ordered = _list.Enumerate().ToList();
            _index = 0;

            RenderFull();
            RenderLine();
            StatusText.Text = $"Loaded {_ordered.Count} lines (sorted).";
        }

        private static (int, string)[] GetSample() => new[]
        {
            (3,  "With every line of code mastered, Alex gains experience points, leveling up and unlocking new abilities like Debugging Dash and Algorithmic Aura."),
            (12, "The tale of Alex, the IT student-turned-digital-legend, is forever etched in the annals of Cybersphere, inspiring aspiring programmers to pursue their dreams."),
            (4,  "The Firewall Fortress looms ahead, its defenses formidable, but Alex's mastery of cybersecurity allows them to breach the walls with a series of perfectly timed hacks."),
            (2,  "Armed with a trusty keyboard and a digital sword, Alex enters the Coding Caverns, where bugs and glitches guard the treasures of programming wisdom."),
            (1,  "In the virtual realm of Cybersphere, our hero, Alex, a determined IT student, embarks on an epic quest for knowledge."),
            (7,  "Along the journey, Alex forges alliances with NPC coders, forming a guild known as \"Syntax Sentinels,\" united by their dedication to digital mastery."),
            (10, "Victory is hard-won, but Alex's leadership and IT prowess lead to the defeat of the Malware Marauders, restoring peace to Cybersphere."),
            (11, "Celebrated as a digital hero, Alex stands at the forefront of innovation, using the knowledge gained to create groundbreaking applications that shape the future of technology."),
            (9,  "In a climactic battle, Alex and the Syntax Sentinels engage in a virtual war, using complex algorithms and strategic thinking to outwit the Malware Marauders' schemes."),
            (5,  "Inside the fortress, a virtual reality riddle awaits – a puzzle that can only be solved by applying principles of encryption and decryption learned during countless late-night study sessions."),
            (6,  "Emerging victorious, Alex discovers the hidden Repository of the Ancients, a collection of long-lost IT texts rumored to contain the ultimate programming language."),
            (8,  "The guild faces its nemesis in the form of the Malware Marauders, a rival group aiming to spread chaos and disrupt the digital realm."),
        };

        private void RenderFull()
        {
            var lines = _ordered.Select(n => $"{n.Number} {n.Text}");
            FullScriptText.Text = string.Join(Environment.NewLine + Environment.NewLine, lines);
        }

        private void RenderLine()
        {
            if (_ordered.Count == 0)
            {
                LineText.Text = "No data.";
                LineIndicator.Text = "";
                PrevBtn.IsEnabled = NextBtn.IsEnabled = false;
                return;
            }

            LineText.Text = $"{_ordered[_index].Number} {_ordered[_index].Text}";
            LineIndicator.Text = $"Line {_index + 1} of {_ordered.Count}";
            PrevBtn.IsEnabled = _index > 0;
            NextBtn.IsEnabled = _index < _ordered.Count - 1;
        }

        private void Prev_Click(object sender, RoutedEventArgs e)
        {
            if (_index > 0)
            {
                _index--;
                RenderLine();
            }
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            if (_index < _ordered.Count - 1)
            {
                _index++;
                RenderLine();
            }
        }

        private void FullView_Checked(object sender, RoutedEventArgs e)
        {
            if (FullView == null || LineView == null) return; // safety
            FullView.Visibility = Visibility.Visible;
            LineView.Visibility = Visibility.Collapsed;
        }

        private void LineView_Checked(object sender, RoutedEventArgs e)
        {
            if (FullView == null || LineView == null) return; // safety
            FullView.Visibility = Visibility.Collapsed;
            LineView.Visibility = Visibility.Visible;
        }

        private void Reload_Click(object sender, RoutedEventArgs e) => LoadAndSortSample();
    }
}
