using System;
using System.Windows;

namespace task1
{
    public partial class MainWindow : Window
    {
        private LineSegment _segment;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void AppendLog(string message)
        {
            OutputLog.Text += message + Environment.NewLine;
        }

        private void ShowError(string message)
        {
            MessageBox.Show(
                message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void CreateSegment_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double x = double.Parse(tbX.Text);
                double y = double.Parse(tbY.Text);

                _segment = new LineSegment(x, y);
                lblSegmentState.Text = _segment.ToString();
                AppendLog($"Создан отрезок: {_segment}");

                lblLengthResult.Text = "";
                lblContainsResult.Text = "";
                lblCastResult.Text = "";
                lblCompareResult.Text = "";
            }
            catch (FormatException)
            {
                ShowError("Введите корректные числа для X и Y.");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void Contains_Click(object sender, RoutedEventArgs e)
        {
            if (_segment == null)
            {
                ShowError("Сначала создайте отрезок.");
            }
            else
            {
                try
                {
                    double num = double.Parse(tbCheckNumber.Text);
                    bool res = _segment.Contains(num);
                    lblContainsResult.Text = $"Число {num} попадает в отрезок: " +
                        $"{(res ? "Да" : "Нет")}";
                    AppendLog($"Contains({num}) = {res}");
                }
                catch (FormatException)
                {
                    ShowError("Введите число для проверки.");
                }
                catch (Exception ex)
                {
                    ShowError(ex.Message);
                }
            }
        }

        private void OperatorNot_Click(object sender, RoutedEventArgs e)
        {
            if (_segment == null)
            {
                ShowError("Сначала создайте отрезок.");
            }
            else
            {
                double length = !_segment;
                lblLengthResult.Text = $"Длина отрезка: {length}";
                AppendLog($"Длина: {length}");
            }
        }

        private void OperatorInc_Click(object sender, RoutedEventArgs e)
        {
            if (_segment == null)
            {
                ShowError("Сначала создайте отрезок.");
            }
            else
            {
                _segment = ++_segment;

                lblSegmentState.Text = _segment.ToString();
                lblLengthResult.Text = $"Отрезок сдвинут на 1. " +
                    $"Новые границы: {_segment}";
                AppendLog($"++: {_segment}");
            }
        }

        private void OperatorPlusLeft_Click(object sender, RoutedEventArgs e)
        {
            if (_segment == null)
            {
                ShowError("Сначала создайте отрезок.");
            }
            else
            {
                try
                {
                    int d = int.Parse(tbD.Text);
                    _segment = _segment + d;

                    lblSegmentState.Text = _segment.ToString();
                    lblLengthResult.Text = $"После сдвига на {d}: {_segment}";
                    AppendLog($"AB + {d} = {_segment}");
                }
                catch (FormatException)
                {
                    ShowError("Введите целое число d.");
                }
                catch (Exception ex)
                {
                    ShowError(ex.Message);
                }
            }
        }

        private void CastInt_Click(object sender, RoutedEventArgs e)
        {
            if (_segment == null)
            {
                ShowError("Сначала создайте отрезок.");
            }
            else
            {
                int intX = (int)_segment;
                lblCastResult.Text = $"Целая часть начала (X): {intX}";
                AppendLog($"(int) => {intX}");
            }
        }

        private void CastDouble_Click(object sender, RoutedEventArgs e)
        {
            if (_segment == null)
            {
                ShowError("Сначала создайте отрезок.");
            }
            else
            {
                double y = _segment;
                lblCastResult.Text = $"Координата конца (Y): {y}";
                AppendLog($"(double) => {y}");
            }
        }

        private void OperatorLess_Click(object sender, RoutedEventArgs e)
        {
            if (_segment == null)
            {
                ShowError("Сначала создайте отрезок.");
            }
            else
            {
                try
                {
                    int num = int.Parse(tbCompareInt.Text);
                    bool res = _segment < num;
                    lblCompareResult.Text = $"{num} меньше отрезка? " +
                        $"(попадает внутрь): {(res ? "Да" : "Нет")}";
                    AppendLog($"{num} < AB? {res}");
                }
                catch (FormatException)
                {
                    ShowError("Введите целое число для сравнения.");
                }
                catch (Exception ex)
                {
                    ShowError(ex.Message);
                }
            }
        }

        private void OperatorGreater_Click(object sender, RoutedEventArgs e)
        {
            if (_segment == null)
            {
                ShowError("Сначала создайте отрезок.");
            }
            else
            {
                try
                {
                    int num = int.Parse(tbCompareInt.Text);
                    bool res = _segment > num;
                    lblCompareResult.Text = $"{num} больше отрезка? " +
                        $"(не попадает): {(res ? "Да" : "Нет")}";
                    AppendLog($"{num} > AB? {res}");
                }
                catch (FormatException)
                {
                    ShowError("Введите целое число для сравнения.");
                }
                catch (Exception ex)
                {
                    ShowError(ex.Message);
                }
            }
        }
    }
}