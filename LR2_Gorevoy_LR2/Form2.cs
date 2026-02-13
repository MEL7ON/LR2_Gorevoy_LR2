using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LR2_Gorevoy_LR2.ModelData;

namespace LR2_Gorevoy_LR2
{
    public partial class Form2 : Form
    {
        private Product _product;

        public Form2(Product product)
        {
            InitializeComponent();
            _product = product;
            LoadData();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void LoadData()
        { 
            textBoxName.Text = _product.Title;
            textBoxCost.Text = _product.Cost.ToString();
            textBoxManufacture.Text = _product.Manufacturer.Name;
            textBoxDescription.Text = _product.Description;
            checkBoxActive.Checked = _product.IsActive;
            try
            {
                pictureBox1.Image = Image.FromFile(_product.MainImagePath);
            }
            catch
            {
                pictureBox1.Image = LR2_Gorevoy_LR2.Properties.Resources.beauty_logo;
            }
            }
        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
