using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace lab10
{
    public partial class AddEditWindow : Window
    {
        private Service _service;
        private bool _isEdit;
        
        public AddEditWindow()
        {
            InitializeComponent();
            _isEdit = false;
            Title = "Добавление товара";
        }

        public AddEditWindow(Service service)
        {
            InitializeComponent();
            _service = service;
            _isEdit = true;
            Title = "Редактирование товара";
            LoadProductData();
        }

        private void LoadProductData()
        {
            if (_service != null)
            {
                PName.Text = _service.Title;
                PDesc.Text = _service.Description;
                PPrice.Text = _service.Cost.ToString();
                PDiscount.Text = _service.Discount.ToString();
                PDur.Text = _service.DurationInSeconds.ToString();
                //PImage.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(_service.MainImagePath));
                
                PDesc.Height = PDesc.Text.Length;
                Height = 550 + (PDesc.Text.Length - 50);
            }
        }

        private void AddButton(object sender, RoutedEventArgs e)
        {
            try
            {
                var context = lang2Entities.GetContext();

                if (_isEdit)
                {
                    _service.Title = PName.Text.Trim();
                    _service.Description = PDesc.Text.Trim();
                    _service.Cost = Convert.ToDecimal(PPrice.Text);
                    _service.Discount = Convert.ToDouble(PDiscount.Text);
                    _service.DurationInSeconds = Convert.ToInt32(PDur.Text);
                }
                else
                {
                    var newService = new Service
                    {
                        Title = PName.Text.Trim(),
                        Description = PDesc.Text.Trim(),
                        Cost = Convert.ToDecimal(PPrice.Text),
                        Discount = Convert.ToDouble(PDiscount.Text),
                        DurationInSeconds = Convert.ToInt32(PDur.Text)
                    };
                    
                    context.Service.Add(newService);
                    MessageBox.Show("Курс добавлен!", "Успех!", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                
                context.SaveChanges();
                Close();
            } catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                string errors = "Ошибки валидации:\n";
                foreach (var validationErrors in ex.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        errors += $"• {validationError.PropertyName}: {validationError.ErrorMessage}\n";
                    }
                }

                MessageBox.Show(errors, "Ошибка базы данных", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadPhoto(object sender, RoutedEventArgs e)
        {
            try
            {
                var openDialog = new OpenFileDialog();
                openDialog.Filter = "Image files (*.jpg, *.jpeg, *.png) | *.jpg; *.jpeg; *.png";
                openDialog.ShowDialog();

                if (openDialog.CheckFileExists && openDialog.FileName.Length > 0)
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(openDialog.FileName);
                    bitmap.DecodePixelWidth = 250;
                    bitmap.EndInit();
                    PImage.Source = bitmap;
                    //_service.MainImagePath =
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки картинки: {ex.Message}", "Ошибка");
            }
        }

        private void AutoGrowBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var textBox = (TextBox)sender;
            textBox.Height = Double.NaN;
            textBox.UpdateLayout();
            var formatted = textBox.GetRectFromCharacterIndex(textBox.Text.Length);
            double newHeight = formatted.Bottom + 10;
            textBox.Height = Math.Min(Math.Max(newHeight, textBox.MinHeight), textBox.MaxHeight);
        }

    }
}