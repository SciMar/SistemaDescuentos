using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Productos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

            private void Form1_Load(object sender, EventArgs e)
            {
                MessageBox.Show("¡Bienvenidos a mi tienda!");
                
                productType.Items.Add("General");
            }
        private void btnCalcularDescuento_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBoxProductName.Text))
            {
                MessageBox.Show("Ingrese Nombre del Producto");
                return;
            }
            if (string.IsNullOrWhiteSpace(textBoxIngresarPrecio.Text))
            {
                MessageBox.Show("Ingrese Precio del Producto");
                return;
            }

            if (productType.SelectedIndex == -1)
            {
                MessageBox.Show("Ingrese Precio del Producto");
                return;
            }

            string ProductName = txtBoxProductName.Text;
            decimal PrecioProducto;

            if (!decimal.TryParse(textBoxIngresarPrecio.Text, out PrecioProducto))
            {
                MessageBox.Show("Ingrese un precio válido");
                return;
            }

            string pTipo = productType.SelectedItem.ToString();

            decimal descuento = 0;
            decimal porcentaje = 0;

            switch (pTipo)
            {
                case "Tecnología":
                    porcentaje = 0.10m;
                    break;

                case "Alimento":
                    porcentaje = 0.2m;
                    break;
                default:
                    porcentaje = 0.5m;
                    break;
            }

            descuento = PrecioProducto * porcentaje;
            decimal PrecioFinal = PrecioProducto - descuento;

            MessageBox.Show($"El producto {ProductName} cuyo precio es de {PrecioProducto}, tiene un descuento de: {descuento} y el valor final a pagar es de: {PrecioFinal}");

        }
        private void txtBoxProductName_TextChanged(object sender, EventArgs e)
        {

        }
       
    }
}
