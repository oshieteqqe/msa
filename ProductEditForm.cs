using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MSA
{

    public partial class ProductEditForm : Form
    {
        public Product ResultProduct { get; set; }
        public ProductEditForm()
        {
            InitializeComponent();
            ResultProduct = new Product();

        }
        public ProductEditForm(Product product)
        {
            InitializeComponent();
            ResultProduct = product;
            textBox1.Text = ResultProduct.Name ;
            textBox2.Text = ResultProduct.Best_date.ToString();
            textBox3.Text = ResultProduct.Category ;
            textBox4.Text = ResultProduct.Price.ToString();

            

        }

        private void save_Click(object sender, EventArgs e)
        {
            ResultProduct.Name = textBox1.Text;
            ResultProduct.Best_date = int.Parse(textBox2.Text) ;
            ResultProduct.Category = textBox3.Text;
            ResultProduct.Price = int.Parse(textBox4.Text);

            DialogResult = DialogResult.OK;
        }

        private void cancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            return;
        }
    }
}
