using ConsumirLogin.Models;
using Laboratorio_4_DSIV;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConsumirLogin
{
    public partial class FrmPredicciones : Form
    {
        private HttpClient client = new HttpClient();

        public FrmPredicciones()
        {
            InitializeComponent();

            // Configurar API
            client.BaseAddress = new Uri("https://localhost:7201/api/");
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            CargarPredicciones();
        }

        private async void CargarPredicciones()
        {
            await ObtenerMasVendido();
            await ObtenerMenosVendido();
            await ObtenerBajoStock();
        }

        private async Task ObtenerMasVendido()
        {
            try
            {
                var resp = await client.GetAsync("pedidos/mas-vendido");

                lvMasVendido.Items.Clear();

                if (!resp.IsSuccessStatusCode)
                {
                    lvMasVendido.Items.Add("Error obteniendo información.");
                    return;
                }

                string json = await resp.Content.ReadAsStringAsync();
                List<PrediccionMedicamentoDto> data =
                    JsonConvert.DeserializeObject<List<PrediccionMedicamentoDto>>(json);

                if (data == null || data.Count == 0)
                {
                    lvMasVendido.Items.Add("No hay datos de medicamentos más vendidos.");
                    return;
                }

                foreach (var m in data)
                {
                    ListViewItem item = new ListViewItem(m.medicamento ?? "(Sin nombre)");
                    item.SubItems.Add(m.totalVendido.ToString());
                    item.SubItems.Add(m.mensaje ?? "");
                    lvMasVendido.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                lvMasVendido.Items.Clear();
                lvMasVendido.Items.Add("Error REAL: " + ex.Message);
            }
        }

       
        private async Task ObtenerMenosVendido()
        {
            try
            {
                var resp = await client.GetAsync("pedidos/menos-vendido");

                lvMenosVendido.Items.Clear();

                if (!resp.IsSuccessStatusCode)
                {
                    lvMenosVendido.Items.Add("Error obteniendo información.");
                    return;
                }

                string json = await resp.Content.ReadAsStringAsync();
                List<PrediccionMedicamentoDto> data =
                    JsonConvert.DeserializeObject<List<PrediccionMedicamentoDto>>(json);

                if (data == null || data.Count == 0)
                {
                    lvMenosVendido.Items.Add("No hay datos de medicamentos menos vendidos.");
                    return;
                }

                foreach (var m in data)
                {
                    ListViewItem item = new ListViewItem(m.medicamento ?? "(Sin nombre)");
                    item.SubItems.Add(m.totalVendido.ToString());
                    item.SubItems.Add(m.mensaje ?? "");
                    lvMenosVendido.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                lvMenosVendido.Items.Clear();
                lvMenosVendido.Items.Add("Error REAL: " + ex.Message);
            }
        }

        
        private async Task ObtenerBajoStock()
        {
            try
            {
                var resp = await client.GetAsync("pedidos/bajo-stock");

                lvStockBajo.Items.Clear();

                if (!resp.IsSuccessStatusCode)
                {
                    lvStockBajo.Items.Add("Error obteniendo información.");
                    return;
                }

                string json = await resp.Content.ReadAsStringAsync();
                List<PrediccionMedicamentoDto> data =
                    JsonConvert.DeserializeObject<List<PrediccionMedicamentoDto>>(json);

                if (data == null || data.Count == 0)
                {
                    lvStockBajo.Items.Add("Todos los medicamentos tienen stock suficiente.");
                    return;
                }

                foreach (var m in data)
                {
                    ListViewItem item = new ListViewItem(m.medicamento ?? "(sin nombre)");
                    item.SubItems.Add(m.totalVendido.ToString());
                    lvStockBajo.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                lvStockBajo.Items.Clear();
                lvStockBajo.Items.Add("Error REAL: " + ex.Message);
            }
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            CargarPredicciones();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Administrar administrar = new Administrar();
            administrar.Show();
        }
    }
}