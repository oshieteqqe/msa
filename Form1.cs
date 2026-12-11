using System.ComponentModel;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace MSA
{
    public partial class Form1 : Form
    {
        private BindingList<Product> products;
        private BindingSource bindingSource = new BindingSource();
        private string _sort = ""; 
        private string _filter = "";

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
            RefreshView();
            dataGridView1.DataSource = bindingSource;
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

        private void RefreshView()
        {
            IEnumerable<Product> view = products;

            if (!string.IsNullOrWhiteSpace(_filter))
            {
                string f = _filter.Trim();
                view = view.Where(p =>
                    (p.Name ?? "").IndexOf(f, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (p.Category ?? "").IndexOf(f, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            view = _sort switch
            {
                "Price ASC" => view.OrderBy(p => p.Price),
                "Price DESC" => view.OrderByDescending(p => p.Price),
                "Name ASC" => view.OrderBy(p => p.Name),
                _ => view
            };

            bindingSource.DataSource = new BindingList<Product>(view.ToList());
        }

        //лево меню
        private void b_add_Click(object sender, EventArgs e)
        {
            using var product_form = new ProductEditForm();

            if (product_form.ShowDialog() == DialogResult.OK)
            {

                products.Add(product_form.ResultProduct);
                RefreshView();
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
                    RefreshView();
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
                    RefreshView();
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
            _sort = ""; _filter = ""; txtFilter.Text = ""; 
            RefreshView();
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
                        _sort = ""; _filter = ""; txtFilter.Text = "";  
                        RefreshView();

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

        //filter and sort
        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            _filter = txtFilter.Text;
            RefreshView();
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            txtFilter.Text = string.Empty;
            _filter = string.Empty;
            RefreshView();
        }

        private void btnSortPriceAsc_Click(object sender, EventArgs e) { _sort = "Price ASC"; RefreshView(); }
        private void btnSortPriceDesc_Click(object sender, EventArgs e) { _sort = "Price DESC"; RefreshView(); }
        private void btnSortName_Click(object sender, EventArgs e) { _sort = "Name ASC"; RefreshView(); }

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
