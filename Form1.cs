using SanchezPronto;
using System;
using System.Linq;
using System.Windows.Forms;

namespace SanchezPronto
{
    public partial class Form1 : Form
    {
        private ProductManager productManager;

        public Form1()
        {
            InitializeComponent();
            productManager = new ProductManager();
            InitializeProductData();
        }

        // Inicia com alguns produtos
        private void InitializeProductData()
        {
            productManager.AddProduct(new Product(1, "Notebook Dell", 2500.00m, "Eletrônicos", true));
            productManager.AddProduct(new Product(2, "Mouse Logitech", 80.00m, "Eletrônicos", true));
            productManager.AddProduct(new Product(3, "Cadeira Gamer", 450.00m, "Móveis", true));
            productManager.AddProduct(new Product(4, "Mesa de Escritório", 300.00m, "Móveis", false));
            productManager.AddProduct(new Product(5, "Teclado Mecânico", 200.00m, "Eletrônicos", true));
        }

        // Exibir todos os produtos com status ativo/inativo
        private void btnShowAllProducts_Click(object sender, EventArgs e)
        {
            lstProducts.Items.Clear();
            foreach (var product in productManager.GetActiveProducts())  // Exibe apenas produtos ativos
            {
                string status = product.IsActive ? "Ativo" : "Inativo";
                lstProducts.Items.Add($"{product.Name} - R${product.Price} - {product.Category} - {status}");
            }
        }

        // Adicionar um novo produto
        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            string name = txtProductName.Text;
            decimal price = Convert.ToDecimal(txtPrice.Text);
            string category = txtCategory.Text;
            bool isActive = chkIsActive.Checked;

            int id = productManager.GetAllProducts().Count + 1;
            var newProduct = new Product(id, name, price, category, isActive);

            productManager.AddProduct(newProduct);

            MessageBox.Show("Produto adicionado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtProductName.Clear();
            txtPrice.Clear();
            txtCategory.Clear();
            chkIsActive.Checked = false;
        }

        // Aplicar desconto no produto selecionado
        private void btnApplyDiscount_Click(object sender, EventArgs e)
        {
            if (lstProducts.SelectedIndex != -1)
            {
                var selectedProduct = productManager.GetAllProducts()[lstProducts.SelectedIndex];
                decimal discount = Convert.ToDecimal(txtDiscount.Text);
                var newPrice = selectedProduct.ApplyDiscount(discount);

                MessageBox.Show($"Novo preço para {selectedProduct.Name}: R${newPrice}", "Preço Atualizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Selecione um produto da lista para aplicar o desconto.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Somar o valor de todos os produtos ativos
        private void btnTotalValue_Click(object sender, EventArgs e)
        {
            decimal totalValue = productManager.CalculateTotalValue();
            MessageBox.Show($"O valor total dos produtos ativos é: R${totalValue}", "Valor Total", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Filtro de pesquisa
        private void btnSearch_Click(object sender, EventArgs e)
        {
            lstProducts.Items.Clear();
            string searchTerm = txtSearch.Text.ToLower();
            string selectedFilter = cbFilter.SelectedItem?.ToString();

            var filteredProducts = productManager.GetAllProducts();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                filteredProducts = filteredProducts.Where(p => p.Name.ToLower().Contains(searchTerm) || p.Category.ToLower().Contains(searchTerm)).ToList();
            }

            if (selectedFilter == "Preço (Maior para Menor)")
            {
                filteredProducts = filteredProducts.OrderByDescending(p => p.Price).ToList();
            }
            else if (selectedFilter == "Preço (Menor para Maior)")
            {
                filteredProducts = filteredProducts.OrderBy(p => p.Price).ToList();
            }
            else if (selectedFilter == "Ordem Alfabética")
            {
                filteredProducts = filteredProducts.OrderBy(p => p.Name).ToList();
            }
            else if (selectedFilter == "Status")
            {
                filteredProducts = filteredProducts.Where(p => p.IsActive).ToList();
            }

            foreach (var product in filteredProducts)
            {
                string status = product.IsActive ? "Ativo" : "Inativo";
                lstProducts.Items.Add($"{product.Name} - R${product.Price} - {product.Category} - {status}");
            }
        }
    }
}
