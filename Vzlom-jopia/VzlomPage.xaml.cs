using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Media.Animation;
using Windows.UI.Xaml.Media;

namespace Vzlom_jopia
{
    public sealed partial class VzlomPage : Page
    {
        private Random rand = new Random();

        public VzlomPage()
        {
            this.InitializeComponent();
            this.Loaded += VzlomPage_Loaded;
        }

        private async void VzlomPage_Loaded(object sender, RoutedEventArgs e)
        {
            List<TextBlock> lines = new List<TextBlock>
            {
                Line1, Line2, Line3, Line4, Line5, Line6, Line7, Line8, Line9,
                Line10, Line11, Line12, Line13, Line14, Line15, Line16, Line17
            };

            foreach (var line in lines)
            {
                AnimateTextBlock(line);
                await Task.Delay(rand.Next(100, 501)); // 0.1–0.5 сек
            }

            YesButton.Visibility = Visibility.Visible;
            NoButton.Visibility = Visibility.Visible;
        }

        private void AnimateTextBlock(TextBlock textBlock)
        {
            var storyboard = new Storyboard();

            var moveAnimation = new DoubleAnimation
            {
                From = -100,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(500),
                EasingFunction = new QuinticEase { EasingMode = EasingMode.EaseOut } // << Плавное замедление
            };
            Storyboard.SetTarget(moveAnimation, textBlock);
            Storyboard.SetTargetProperty(moveAnimation, "(UIElement.RenderTransform).(TranslateTransform.X)");

            var fadeAnimation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(500)
            };
            Storyboard.SetTarget(fadeAnimation, textBlock);
            Storyboard.SetTargetProperty(fadeAnimation, "Opacity");

            storyboard.Children.Add(moveAnimation);
            storyboard.Children.Add(fadeAnimation);

            storyboard.Begin();
        }
        private void YesButton_Click(object sender, RoutedEventArgs e)
        {
            this.Frame.Navigate(typeof(CompleteVzlomJopa));
        }


    }

}
