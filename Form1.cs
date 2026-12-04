using System.ComponentModel;

namespace MSA
{
    public partial class Form1 : Form
    {
        private BindingList<Product> products;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            products = new BindingList<Product>();
            dataGridView1.DataSource = products;
        }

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
    }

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
    }
    
    }
