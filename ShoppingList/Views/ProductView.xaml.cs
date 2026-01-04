using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingList.Models;

namespace ShoppingList.Views
{
    public partial class ProductView : ContentView
    {
        public Product Product { get; private set; }

        public event EventHandler? DataChanged;
        public event EventHandler<Product>? DeleteProduct;

        public ProductView(Product product)
        {
            InitializeComponent();
            Product = product;
            InitializeData();
        }

        private void InitializeData()
        {
            LabelName.Text = Product.Name;
            LabelUnit.Text = $"({Product.Unit})";
            EntryQuantity.Text = Product.Quantity.ToString();

            CheckboxBought.CheckedChanged -= CheckboxBought_CheckedChanged;
            CheckboxBought.IsChecked = Product.IsBought;
            CheckboxBought.CheckedChanged += CheckboxBought_CheckedChanged;

            EntryQuantity.TextChanged -= EntryQuantity_TextChanged;
            EntryQuantity.TextChanged += EntryQuantity_TextChanged;

            UpdateAppearance();
        }

        private void CheckboxBought_CheckedChanged(object? sender, CheckedChangedEventArgs e)
        {
            Product.IsBought = e.Value;
            UpdateAppearance();
            DataChanged?.Invoke(this, EventArgs.Empty);
        }

        private void EntryQuantity_TextChanged(object? sender, TextChangedEventArgs e)
        {
            if (double.TryParse(e.NewTextValue, out double newQuantity))
            {
                Product.Quantity = newQuantity;
                DataChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        private void Decrease_Clicked(object sender, EventArgs e)
        {
            if (Product.Quantity > 1)
            {
                Product.Quantity--;
                EntryQuantity.Text = Product.Quantity.ToString();
            }
        }

        private void Increase_Clicked(object sender, EventArgs e)
        {
            Product.Quantity++;
            EntryQuantity.Text = Product.Quantity.ToString();
        }

        private void Delete_Clicked(object sender, EventArgs e)
        {
            DeleteProduct?.Invoke(this, Product);
        }

        private void UpdateAppearance()
        {
            string state = Product.IsBought ? "Bought" : "Normal";
            VisualStateManager.GoToState(Container, state);
        }
    }
}
