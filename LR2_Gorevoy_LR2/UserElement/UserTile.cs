using LR2_Gorevoy_LR2.ModelData;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace LR2_Gorevoy_LR2.UserElement
{
    public partial class UserTile : UserControl
    {
        private Product _product;

        private Model1 model = new Model1();
        public UserTile(Product product)
        {
            InitializeComponent();
            Fill(product);
        }

        private void UserTile_Load(object sender, EventArgs e)
        {

        }
        public void Fill(Product product)
        {
            _product = product;
            labelName.Text = _product.Title;
            labelCost.Text = $"CTOMMOCTb: {_product.Cost} py6.";
            try
            {
                pictureBox1.Image = Image.FromFile(_product.MainImagePath);
            }
            catch
            {
                pictureBox1.Image = LR2_Gorevoy_LR2.Properties.Resources.beauty_logo;
            }
            BackColor = _product.IsActive ? Color.White : Color.LightGray;
        }

        private void UserTile_Click(object sender, MouseEventArgs e)
        {
            Clicking(e);
        }
        public void Clicking(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Form2 f = new Form2(_product);
                f.ShowDialog();
            }
            else if (e.Button == MouseButtons.Right)
            {
                Delete();
            }
        }
        private void Delete()
        {
            DialogResult result = MessageBox.Show(
            $"Вы действительно хотите удалить товар с ID {_product.ID}",
            "CoooueuMe", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                try
                {
                    model.Product.Remove(
                    model.Product.First(x => x.ID == _product.ID));
                    model.SaveChanges();
                    this.Dispose();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                }
            }
        }
}
