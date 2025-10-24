using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;

namespace CoworkingIS.Views
{
    public partial class ProfileView : Window
    {
        public ProfileView()
        {
            InitializeComponent();
        }

        // ✅ Исправлено: переименован метод
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Анимация пульсации аватара
            var scaleAnimation = new DoubleAnimation
            {
                From = 1.0,
                To = 1.05,
                Duration = TimeSpan.FromSeconds(2),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever,
                EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
            };

            AvatarBorder.RenderTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnimation);
            AvatarBorder.RenderTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnimation);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            // Плавное закрытие с анимацией
            var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(250));
            fadeOut.Completed += (s, args) => Close();
            MainCard.BeginAnimation(OpacityProperty, fadeOut);
        }

        private void NewPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is ViewModels.ProfileViewModel viewModel && sender is PasswordBox pb)
            {
                viewModel.NewPassword = pb.Password;
            }
        }

        private void ConfirmPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is ViewModels.ProfileViewModel viewModel && sender is PasswordBox pb)
            {
                viewModel.ConfirmPassword = pb.Password;
            }
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (e.ButtonState == MouseButtonState.Pressed && WindowState != WindowState.Maximized)
                {
                    DragMove();
                }
            }
            catch { /* Игнорируем исключения при драге */ }
        }

        // Анимация фокуса инпутов
        private void Input_GotFocus(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element && element.Parent is Border border)
            {
                var colorAnimation = new ColorAnimation
                {
                    To = Color.FromRgb(34, 211, 238), // Cyan
                    Duration = TimeSpan.FromMilliseconds(200)
                };
                border.BorderBrush = new SolidColorBrush(Color.FromRgb(229, 231, 235));
                ((SolidColorBrush)border.BorderBrush).BeginAnimation(SolidColorBrush.ColorProperty, colorAnimation);
            }
        }

        private void Input_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element && element.Parent is Border border)
            {
                var colorAnimation = new ColorAnimation
                {
                    To = Color.FromRgb(229, 231, 235), // Gray
                    Duration = TimeSpan.FromMilliseconds(200)
                };
                ((SolidColorBrush)border.BorderBrush).BeginAnimation(SolidColorBrush.ColorProperty, colorAnimation);
            }
        }

        // Hover-эффект карточек
        private void Card_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Border card && card.Effect is DropShadowEffect shadow)
            {
                var blurAnimation = new DoubleAnimation(shadow.BlurRadius, 32, TimeSpan.FromMilliseconds(300));
                var opacityAnimation = new DoubleAnimation(shadow.Opacity, 0.12, TimeSpan.FromMilliseconds(300));
                shadow.BeginAnimation(DropShadowEffect.BlurRadiusProperty, blurAnimation);
                shadow.BeginAnimation(DropShadowEffect.OpacityProperty, opacityAnimation);
            }
        }

        private void Card_MouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is Border card && card.Effect is DropShadowEffect shadow)
            {
                var blurAnimation = new DoubleAnimation(shadow.BlurRadius, 24, TimeSpan.FromMilliseconds(300));
                var opacityAnimation = new DoubleAnimation(shadow.Opacity, 0.06, TimeSpan.FromMilliseconds(300));
                shadow.BeginAnimation(DropShadowEffect.BlurRadiusProperty, blurAnimation);
                shadow.BeginAnimation(DropShadowEffect.OpacityProperty, opacityAnimation);
            }
        }
    }
}