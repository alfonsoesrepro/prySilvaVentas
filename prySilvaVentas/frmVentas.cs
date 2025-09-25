namespace prySilvaVentas
{
    public partial class frmVentas : Form
    {
        public frmVentas()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        int cantidad;
        int precio;
        int precioTotal;

        private void cmdAceptar_Click(object sender, EventArgs e)
        {
            if (lstProducto.Text == "")
            {
                MessageBox.Show("Debe seleccionar un producto", "Advertencia");
                lstProducto.Focus();
            }
            else
            {
                cantidad = (int)numCantidad.Value;
                precio = (int)numPrecio.Value;
                precioTotal = cantidad * precio;
                MessageBox.Show("Producto: " + lstProducto.Text + "\nCantidad: " + numCantidad.Value.ToString() + "\nPrecio total: $" + precioTotal + "\nFecha: " + dateFecha.Value, "Venta realizada");
            }
        }

        private void lstProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstProducto.Text == "")
            {
                numCantidad.Enabled = false;
            
            }
            else
            {
                numCantidad.Enabled = true;
                numCantidad.Focus();
            }
        }
    }
}
