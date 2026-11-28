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
using wpf_afea.Configuration;
using wpf_afea.Models;
using wpf_afea.Services;

namespace wpf_afea
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly UserService userService = new UserService();
        private readonly RoomService roomService = new RoomService();
        private readonly BookingService bookingService = new BookingService();
        private readonly ConfigService configService = new ConfigService();
        private AppSettings settings;

        public MainWindow()
        {
            InitializeComponent();

            settings = configService.Load();
            Title = settings.AppTitle;
            StatusTextBlock.Text = settings.StatusMessage;

            UserComboBox.ItemsSource = userService.GetUsers();
            RoomComboBox.ItemsSource = roomService.GetRooms();
            BookingDatePicker.SelectedDate = DateTime.Today;
            RefreshBookings();
        }

        private void BookButton_Click(object sender, RoutedEventArgs e)
        {
            if (!(UserComboBox.SelectedItem is User user))
            {
                StatusTextBlock.Text = "Выберите пользователя.";
                return;
            }

            if (!(RoomComboBox.SelectedItem is Room room))
            {
                StatusTextBlock.Text = "Выберите аудиторию";
                return;
            }

            if (!room.IsAvailable && !settings.AllowUnavailableRooms)
            {
                StatusTextBlock.Text = "Выбранная аудитория недоступна для бронирования.";
                return;
            }

            if (!(BookingDatePicker.SelectedDate is DateTime date))
            {
                StatusTextBlock.Text = "Выберите дату.";
                return;
            }

            if (!TimeSpan.TryParse(startTimeTextBox.Text, out var startTime) || !TimeSpan.TryParse(EndTimeTextBox.Text, out var endTime))
            {
                StatusTextBlock.Text = "Введите время в формате ЧЧ:ММ";
                return;
            }

            if (startTime >= endTime)
            {
                StatusTextBlock.Text = "Время начала должно быть раньше времени окончания.";
                return;
            }

            if (!TimeSpan.TryParse(settings.WorkDayStart, out var workStart) ||
                !TimeSpan.TryParse(settings.WorkDayEnd, out var workEnd))
            {
                StatusTextBlock.Text = "Ошибка конфигурации рабочего времени";
                return;
            }

            if (startTime < workStart || endTime > workEnd)
            {
                StatusTextBlock.Text = $"Бронирование возможно с {settings.WorkDayStart} до {settings.WorkDayEnd}.";
                return;
            }

            if ((endTime - startTime).TotalMinutes < settings.MinBookingMinutes)
            {
                StatusTextBlock.Text = $"Минимальная длительность бронирования — {settings.MinBookingMinutes} мин.";
                return;
            }

            if ((endTime - startTime).TotalHours > settings.MaxBookingHours)
            {
                StatusTextBlock.Text = $"Максимальная длительность бронирования — {settings.MaxBookingHours} ч.";
                return;
            }

            var booking = new Booking
            {
                UserId = user.Id,
                RoomId = room.Id,
                Date = date,
                StartTime = startTime,
                EndTime = endTime
            };

            if (!bookingService.AddBooking(booking))
            {
                StatusTextBlock.Text = "На это время аудитория уже забронирована.";
                return;
            }

            StatusTextBlock.Text = "Бронирование создано";
            RefreshBookings();
        }

        private void RefreshBookings()
        {
            
            var rooms = roomService.GetRooms();
            var users = userService.GetUsers();

            
            var items = bookingService.GetBookings()
                .Select(x => {
                    var user = users.FirstOrDefault(u => u.Id == x.UserId);
                    var room = rooms.FirstOrDefault(r => r.Id == x.RoomId);
                    return $"{x.Date:dd.MM.yyyy} | {x.StartTime:hh\\:mm}-{x.EndTime:hh\\:mm} | " + $"{room?.Number} | {user?.Name}";
                })
                .ToList();

            BookingsListBox.ItemsSource = items;
        }
    }
}
