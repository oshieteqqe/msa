using System.ComponentModel;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace MSA
{
    public partial class Form1 : Form
    {
        private BindingList<Product> products;
        private string? _currentFilePath = null;


        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic)
        };


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            products = new BindingList<Product>();
            dataGridView1.DataSource = products;
            UpdateTitle();
        }

        //вспомог
        private void UpdateTitle()
        {
            string fileName = string.IsNullOrEmpty(_currentFilePath)
                ? "Новый список"
                : Path.GetFileName(_currentFilePath);
            this.Text = $"{fileName} - MSA";
        }

        private void SaveToFile(string filePath)
        {
            try
            {
                string jsonString = JsonSerializer.Serialize(products, _jsonOptions);
                File.WriteAllText(filePath, jsonString);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //лево меню
        private void b_add_Click(object sender, EventArgs e)
        {
            using var product_form = new ProductEditForm();

            if (product_form.ShowDialog() == DialogResult.OK)
            {

                products.Add(product_form.ResultProduct);
            }
        }

        private void b_edit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is Product selectedProduct)
            {
                using var product_form = new ProductEditForm(selectedProduct);

                if (product_form.ShowDialog() == DialogResult.OK)
                {
                    int index = products.IndexOf(selectedProduct);
                    products[index] = product_form.ResultProduct;
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для редактирования!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void b_del_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is Product selectedProduct)
            {
                var result = MessageBox.Show(
                    $"Удалить товар \"{selectedProduct.Name}\"?",
                    "Подтверждение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    products.Remove(selectedProduct);
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для удаления!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        //тулбар
        private void create_Click(object sender, EventArgs e)
        {
            if (products.Count > 0)
            {
                var res = MessageBox.Show("Очистить текущий список и создать новый?", "Создание",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (res != DialogResult.Yes) return;
            }

            products.Clear();
            Product.ResetCounter(0);
            _currentFilePath = null;
            UpdateTitle();
        }

        private void open_Click(object sender, EventArgs e)
        {
            using var openDialog = new OpenFileDialog
            {
                Filter = "JSON файлы (*.json)|*.json|Все файлы (*.*)|*.*",
                Title = "Открыть список товаров"
            };

            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string jsonString = File.ReadAllText(openDialog.FileName);
                    var loadedList = JsonSerializer.Deserialize<List<Product>>(jsonString);

                    if (loadedList != null)
                    {
                        products = new BindingList<Product>(loadedList);
                        dataGridView1.DataSource = products;

                        int maxId = loadedList.Count > 0 ? loadedList.Max(p => p.Id) : 0;
                        Product.ResetCounter(maxId);

                        _currentFilePath = openDialog.FileName;
                        UpdateTitle();
                    }
                }
                catch (JsonException)
                {
                    MessageBox.Show("Файл поврежден или имеет неверный формат JSON.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при открытии файла: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void save_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_currentFilePath))
            {
                SaveToFile(_currentFilePath);
            }
            else
            {
                save_as_Click(sender, e);
            }
        }

        private void save_as_Click(object sender, EventArgs e)
        {
            using var saveDialog = new SaveFileDialog
            {
                Filter = "JSON файлы (*.json)|*.json|Все файлы (*.*)|*.*",
                DefaultExt = "json",
                Title = "Сохранить список товаров как..."
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                SaveToFile(saveDialog.FileName);
                _currentFilePath = saveDialog.FileName;
                UpdateTitle();
            }
        }
    }


    //классы
    public class Product 
    {
        public Product()
        {
            Id += num++;
        }
        public int Id { get; set; } = 1;
        public string Name { get; set; }
        public int Best_date { get; set; }
        public string Category { get; set; }
        public int Price { get; set; }

        private static int num { get; set; }

        public static void ResetCounter(int _maxId)
        {
            num = _maxId;
        }
    }
    
    }
