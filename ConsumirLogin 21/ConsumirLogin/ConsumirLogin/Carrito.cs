using ConsumirLogin;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laboratorio_4_DSIV
{
    public partial class Carrito : Form
    {
        private List<ItemCarrito> carrito;
        private Cliente formFarmacia;

        // HttpClient del carrito 
        private HttpClient client = new HttpClient();

        public Carrito(List<ItemCarrito> carrito, Cliente farmacia)
        {
            InitializeComponent();
            this.carrito = carrito;
            this.formFarmacia = farmacia;

            // Configurar conexión EXACTAMENTE igual que administrar
            client.BaseAddress = new Uri("https://localhost:7201/api/");
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json")
            );

            MostrarCarrito();
            CalcularTotal();
        }

        private void MostrarCarrito()
        {
            flowLayoutPanelCarrito.Controls.Clear();

            foreach (ItemCarrito item in carrito)
            {
                Panel card = new Panel();
                card.Width = 320;
                card.Height = 160;
                card.Margin = new Padding(10);
                card.BackColor = Color.White;
                card.Padding = new Padding(10);

                card.Paint += (s, e) =>
                {
                    ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle,
                        Color.LightGray, 2, ButtonBorderStyle.Solid,
                        Color.LightGray, 2, ButtonBorderStyle.Solid,
                        Color.LightGray, 2, ButtonBorderStyle.Solid,
                        Color.LightGray, 2, ButtonBorderStyle.Solid);
                };

                Label lblNombre = new Label();
                lblNombre.Text = item.Nombre;
                lblNombre.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                lblNombre.Width = 300;
                lblNombre.Left = 10;
                lblNombre.Top = 10;

                Label lblPrecio = new Label();
                lblPrecio.Text = $"Precio unit.: ${item.PrecioUnitario:F2}";
                lblPrecio.Font = new Font("Segoe UI", 9);
                lblPrecio.ForeColor = Color.FromArgb(0, 120, 215);
                lblPrecio.Left = 10;
                lblPrecio.Top = 45;

                Label lblCantidad = new Label();
                lblCantidad.Text = $"Cantidad: {item.Cantidad}";
                lblCantidad.Font = new Font("Segoe UI", 9);
                lblCantidad.Left = 10;
                lblCantidad.Top = 70;

                Label lblSubtotal = new Label();
                lblSubtotal.Text = $"Subtotal: ${item.Subtotal:F2}";
                lblSubtotal.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                lblSubtotal.Left = 10;
                lblSubtotal.Top = 100;

                Button btnEliminar = new Button();
                btnEliminar.Text = "Eliminar";
                btnEliminar.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                btnEliminar.Size = new Size(90, 35);
                btnEliminar.Left = 210;
                btnEliminar.Top = 100;
                btnEliminar.BackColor = Color.FromArgb(220, 53, 69);
                btnEliminar.ForeColor = Color.White;
                btnEliminar.FlatStyle = FlatStyle.Flat;
                btnEliminar.FlatAppearance.BorderSize = 0;

                btnEliminar.Click += (s, e) =>
                {
                    carrito.Remove(item);
                    MostrarCarrito();
                    CalcularTotal();
                };

                card.Controls.Add(lblNombre);
                card.Controls.Add(lblPrecio);
                card.Controls.Add(lblCantidad);
                card.Controls.Add(lblSubtotal);
                card.Controls.Add(btnEliminar);

                flowLayoutPanelCarrito.Controls.Add(card);
            }
        }

        private void CalcularTotal()
        {
            decimal total = 0;

            foreach (ItemCarrito item in carrito)
                total = decimal.Parse(item.Subtotal.ToString(System.Globalization.CultureInfo.InvariantCulture));


            lblTotal.Text = "Total: $" + total.ToString("0.00");
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            formFarmacia.Show();
            this.Close();
        }

        private async void btnPagar_Click(object sender, EventArgs e)
        {
            if (carrito.Count == 0)
            {
                MessageBox.Show("El carrito está vacío.");
                return;
            }

            try
            {
                foreach (ItemCarrito item in carrito)
                {
                    HttpResponseMessage respGet = await client.GetAsync($"medicamentos/{item.Id}");
                    if (!respGet.IsSuccessStatusCode) continue;

                    string jsonMed = await respGet.Content.ReadAsStringAsync();
                    Medicamentos med = JsonConvert.DeserializeObject<Medicamentos>(jsonMed);

                    med.cantidad_disponible -= item.Cantidad;

                    var contenidoUpdate = new StringContent(
                        JsonConvert.SerializeObject(med),
                        Encoding.UTF8,
                        "application/json"
                    );
                    await client.PutAsync($"medicamentos/{item.Id}", contenidoUpdate);

                    var pedido = new
                    {
                        usuario = Sesion.UsuarioActual,
                        medicamento = item.Nombre,
                        cantidad = item.Cantidad,
                        total = item.Subtotal,
                        fecha = DateTime.UtcNow
                    };

                    var contenidoPedido = new StringContent(
                        JsonConvert.SerializeObject(pedido),
                        Encoding.UTF8,
                        "application/json"
                    );
                    await client.PostAsync("pedidos", contenidoPedido);
                }

                MessageBox.Show("Compra realizada correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al procesar la compra: " + ex.Message);
            }

            carrito.Clear();
            MostrarCarrito();
            CalcularTotal();
            formFarmacia.Show();
            formFarmacia.RefrescarCatalogo();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FrmMenu login = new FrmMenu();
            login.Show();
            this.Close();
        }
    }
}
