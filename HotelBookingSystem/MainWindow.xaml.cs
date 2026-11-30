using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace HotelBookingSystem
{
    public partial class MainWindow : Window
    {
        private readonly NotificationManager _notificationManager;
        private readonly HotelManager _hotelManager;
        private readonly ObservableCollection<IRoom> _availableRooms = new();
        private readonly ObservableCollection<string> _log = new();

        private Booking? _lastBooking;

        // Русские названия типов для ComboBox
        private static readonly Dictionary<RoomType, string> RoomTypeNames = new()
        {
            [RoomType.Standard] = "Стандартный",
            [RoomType.Deluxe] = "Делюкс",
            [RoomType.Suite] = "Люкс",
            [RoomType.Family] = "Семейный"
        };

        public MainWindow()
        {
            InitializeComponent();

            _notificationManager = new NotificationManager();
            _notificationManager.AddNotification(new EmailNotification());
            _notificationManager.AddNotification(new SMSNotification());
            _notificationManager.AddNotification(new PushNotification());
            foreach (var n in _notificationManager.Notifications)
                n.Sent += OnNotificationSent;

            _hotelManager = new HotelManager(_notificationManager);

            // Factory в действии
            _hotelManager.AddRoom(RoomFactory.CreateStandardRoom("101"));
            _hotelManager.AddRoom(RoomFactory.CreateStandardRoom("102"));
            _hotelManager.AddRoom(RoomFactory.CreateDeluxeRoom("201"));
            _hotelManager.AddRoom(RoomFactory.CreateDeluxeRoom("202"));
            _hotelManager.AddRoom(RoomFactory.CreateSuite("301"));
            _hotelManager.AddRoom(RoomFactory.CreateFamilyRoom("401"));

            // ComboBox 
            RoomTypeCombo.ItemsSource = RoomTypeNames.Select(kv => new KeyValuePair<RoomType, string>(kv.Key, kv.Value)).ToList();
            RoomTypeCombo.DisplayMemberPath = "Value";
            RoomTypeCombo.SelectedValuePath = "Key";
            RoomTypeCombo.SelectedIndex = 0;
            // Strategy 
            StrategyCombo.ItemsSource = new[]
            {
                new StrategyItem("Обычный тариф", new RegularPriceStrategy()),
                new StrategyItem("С учётом выходных", new WeekendPriceStrategy()),
                new StrategyItem("Сезонный", new SeasonalPriceStrategy())
            };
            StrategyCombo.SelectedIndex = 0;
            RoomsList.ItemsSource = _availableRooms;
            NotificationList.ItemsSource = _log;
            CheckInPicker.SelectedDate = DateTime.Today.AddDays(1);
            CheckOutPicker.SelectedDate = DateTime.Today.AddDays(4);
        }

        private void OnNotificationSent(string message)
        {
            Dispatcher.Invoke(() =>
            {
                _log.Add(message);
                if (_log.Count > 200) _log.RemoveAt(0);
            });
        }

        private void OnSearchClick(object sender, RoutedEventArgs e)
        {
            try
            {
                _availableRooms.Clear();
                RoomType? filter = null;
                if (RoomTypeCombo.SelectedValue is RoomType t)
                    filter = t;

                var rooms = filter is null ? _hotelManager.FindAvailableRooms()  : _hotelManager.FindAvailableRooms(filter.Value);

                foreach (var r in rooms)
                    _availableRooms.Add(r);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}");
            }
        }

        private void OnRoomSelected(object sender, SelectionChangedEventArgs e) => UpdatePreview();

        private void OnBookingInputChanged(object sender, SelectionChangedEventArgs e) => UpdatePreview();

        private void UpdatePreview()
        {
            if (RoomsList.SelectedItem is not IRoom room ||
                CheckInPicker.SelectedDate is not DateTime checkIn ||
                CheckOutPicker.SelectedDate is not DateTime checkOut ||
                checkOut <= checkIn ||
                StrategyCombo.SelectedItem is not StrategyItem strategyItem)
            {
                PreviewPriceText.Text = "—";
                return;
            }

            var days = (checkOut - checkIn).Days;
            var price = strategyItem.Strategy.CalculatePrice(room.BasePrice, days, checkIn);
            PreviewPriceText.Text = $"{price:F2} руб. за {days} ноч.";
        }

        private void OnBookClick(object sender, RoutedEventArgs e)
        {
            if (RoomsList.SelectedItem is not IRoom room)
            { MessageBox.Show("Выберите номер."); return; }

            if (CheckInPicker.SelectedDate is not DateTime checkIn ||
                CheckOutPicker.SelectedDate is not DateTime checkOut)
            { MessageBox.Show("Укажите даты."); return; }

            if (checkOut <= checkIn)
            { MessageBox.Show("Дата выезда должна быть позже заезда."); return; }

            if (string.IsNullOrWhiteSpace(GuestNameBox.Text) ||
                string.IsNullOrWhiteSpace(GuestEmailBox.Text))
            { MessageBox.Show("Укажите имя и email гостя."); return; }

            if (StrategyCombo.SelectedItem is not StrategyItem strategyItem)
            { MessageBox.Show("Выберите стратегию."); return; }

            try
            {
                var booking = _hotelManager.CreateBooking(
                    room.RoomNumber,
                    GuestNameBox.Text,
                    GuestEmailBox.Text,
                    checkIn,
                    checkOut,
                    strategyItem.Strategy);

                booking.Confirm();
                _lastBooking = booking;

                TotalPriceText.Text =
                    $"Бронь #{booking.BookingId}: {booking.TotalPrice:F2} руб. " +
                    $"({booking.CheckIn:dd.MM}–{booking.CheckOut:dd.MM})";

                OnSearchClick(sender, e);
                UpdatePreview();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка бронирования: {ex.Message}");
            }
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            if (_lastBooking is null)
            { MessageBox.Show("Нет активной брони для отмены."); return; }

            _lastBooking.Cancel();
            TotalPriceText.Text = $"Бронь #{_lastBooking.BookingId} отменена.";
            _lastBooking = null;
            OnSearchClick(sender, e);
        }
    }
}