using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace programa_2
{
    public partial class Form1 : Form
    {


        // Lista principal del inventario
        private List<Producto> inventario = new List<Producto>();

        // Guarda la posición del producto seleccionado
        private int indiceSeleccionado = -1;

        // Umbral para alerta de stock bajo
        private int stockMinimo = 5;
        public Form1()
        {
            InitializeComponent();




            ConfigurarComboCategoria();
            ConfigurarTabla();
            ActualizarTabla();
            ActualizarReportes();


        }

        private void ConfigurarComboCategoria()
        {
            cboCategoria.Items.Clear();
            cboCategoria.Items.Add("Motor");
            cboCategoria.Items.Add("Frenos");
            cboCategoria.Items.Add("Filtros");
            cboCategoria.Items.Add("Aceites");
            cboCategoria.Items.Add("Suspensión");
            cboCategoria.Items.Add("Eléctrico");

            if (cboCategoria.Items.Count > 0)
                cboCategoria.SelectedIndex = 0;
        }

        private void ConfigurarTabla()
        {
            dgvProductos.Columns.Clear();

            dgvProductos.Columns.Add("Codigo", "Código");
            dgvProductos.Columns.Add("Nombre", "Nombre");
            dgvProductos.Columns.Add("Precio", "Precio");
            dgvProductos.Columns.Add("Stock", "Stock");
            dgvProductos.Columns.Add("Categoria", "Categoría");
            dgvProductos.Columns.Add("ValorTotal", "Valor Total");

            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.ReadOnly = true;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.MultiSelect = false;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private Producto LeerProductoFormulario()
        {
            if (txtCodigo.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el código.");
                txtCodigo.Focus();
                return null;
            }

            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el nombre.");
                txtNombre.Focus();
                return null;
            }

            if (cboCategoria.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione una categoría.");
                return null;
            }

            Producto p = new Producto();
            p.Codigo = txtCodigo.Text.Trim();
            p.Nombre = txtNombre.Text.Trim();
            p.Precio = nudPrecio.Value;
            p.Stock = (int)nudStock.Value;
            p.Categoria = cboCategoria.Text;

            return p;
        }

        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            nudPrecio.Value = 0;
            nudStock.Value = 0;

            if (cboCategoria.Items.Count > 0)
                cboCategoria.SelectedIndex = 0;

            indiceSeleccionado = -1;
            txtCodigo.Focus();
        }

        private void ActualizarTabla()
        {
            dgvProductos.Rows.Clear();

            for (int i = 0; i < inventario.Count; i++)
            {
                Producto p = inventario[i];
                decimal valorTotal = p.Precio * p.Stock;

                int fila = dgvProductos.Rows.Add(
                    p.Codigo,
                    p.Nombre,
                    p.Precio.ToString("N2"),
                    p.Stock,
                    p.Categoria,
                    valorTotal.ToString("N2")
                );

                // Alerta visual: si el stock es bajo, pintamos la fila
                if (p.Stock <= stockMinimo)
                {
                    dgvProductos.Rows[fila].DefaultCellStyle.BackColor = Color.LightCoral;
                }
            }
        }

        private void ActualizarReportes()
        {
            if (inventario.Count == 0)
            {
                lblTotalInventario.Text = "Total inventario: Q 0.00";
                lblMasCaro.Text = "Más caro: ---";
                lblMasBarato.Text = "Más barato: ---";
                lblMayorStock.Text = "Mayor stock: ---";
                lblMenorStock.Text = "Menor stock: ---";
                lblStockBajo.Text = "Productos con stock bajo: 0";
                lblAlertaVisual.Text = "Sin alertas";
                lblAlertaVisual.BackColor = Color.LightGreen;
                lstCategorias.Items.Clear();
                return;
            }

            decimal totalInventario = 0;
            Producto masCaro = inventario[0];
            Producto masBarato = inventario[0];
            Producto mayorStock = inventario[0];
            Producto menorStock = inventario[0];
            int cantidadStockBajo = 0;

            Dictionary<string, int> conteoCategorias = new Dictionary<string, int>();

            for (int i = 0; i < inventario.Count; i++)
            {
                Producto p = inventario[i];

                totalInventario += p.Precio * p.Stock;

                if (p.Precio > masCaro.Precio)
                    masCaro = p;

                if (p.Precio < masBarato.Precio)
                    masBarato = p;

                if (p.Stock > mayorStock.Stock)
                    mayorStock = p;

                if (p.Stock < menorStock.Stock)
                    menorStock = p;

                if (p.Stock <= stockMinimo)
                    cantidadStockBajo++;

                if (conteoCategorias.ContainsKey(p.Categoria))
                    conteoCategorias[p.Categoria]++;
                else
                    conteoCategorias.Add(p.Categoria, 1);
            }

            lblTotalInventario.Text = "Total inventario: Q " + totalInventario.ToString("N2");
            lblMasCaro.Text = "Más caro: " + masCaro.Nombre + " (Q " + masCaro.Precio.ToString("N2") + ")";
            lblMasBarato.Text = "Más barato: " + masBarato.Nombre + " (Q " + masBarato.Precio.ToString("N2") + ")";
            lblMayorStock.Text = "Mayor stock: " + mayorStock.Nombre + " (" + mayorStock.Stock + " unidades)";
            lblMenorStock.Text = "Menor stock: " + menorStock.Nombre + " (" + menorStock.Stock + " unidades)";
            lblStockBajo.Text = "Productos con stock bajo: " + cantidadStockBajo;

            if (cantidadStockBajo > 0)
            {
                lblAlertaVisual.Text = "ALERTA: hay productos con stock bajo";
                lblAlertaVisual.BackColor = Color.Red;
                lblAlertaVisual.ForeColor = Color.White;
            }
            else
            {
                lblAlertaVisual.Text = "Todo el stock está bien";
                lblAlertaVisual.BackColor = Color.LightGreen;
                lblAlertaVisual.ForeColor = Color.Black;
            }

            lstCategorias.Items.Clear();
            foreach (var item in conteoCategorias)
            {
                lstCategorias.Items.Add(item.Key + ": " + item.Value);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Producto nuevo = LeerProductoFormulario();
            if (nuevo == null) return;

            // Verificamos que el código no se repita
            for (int i = 0; i < inventario.Count; i++)
            {
                if (inventario[i].Codigo.Equals(nuevo.Codigo, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Ese código ya existe.");
                    return;
                }
            }

            inventario.Add(nuevo);
            ActualizarTabla();
            ActualizarReportes();
            LimpiarCampos();

            MessageBox.Show("Producto agregado correctamente.");
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (indiceSeleccionado == -1)
            {
                MessageBox.Show("Seleccione un producto de la tabla para editar.");
                return;
            }

            Producto editado = LeerProductoFormulario();
            if (editado == null) return;

            // Validamos que el código no esté repetido en otro producto
            for (int i = 0; i < inventario.Count; i++)
            {
                if (i != indiceSeleccionado &&
                    inventario[i].Codigo.Equals(editado.Codigo, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Ya existe otro producto con ese código.");
                    return;
                }
            }

            inventario[indiceSeleccionado] = editado;

            ActualizarTabla();
            ActualizarReportes();
            LimpiarCampos();

            MessageBox.Show("Producto editado correctamente.");
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (indiceSeleccionado == -1)
            {
                MessageBox.Show("Seleccione un producto de la tabla para eliminar.");
                return;
            }

            DialogResult r = MessageBox.Show(
                "¿Está seguro de eliminar este producto?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
            {
                inventario.RemoveAt(indiceSeleccionado);
                ActualizarTabla();
                ActualizarReportes();
                LimpiarCampos();

                MessageBox.Show("Producto eliminado correctamente.");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string codigo = dgvProductos.Rows[e.RowIndex].Cells[0].Value.ToString();

            for (int i = 0; i < inventario.Count; i++)
            {
                if (inventario[i].Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase))
                {
                    indiceSeleccionado = i;

                    txtCodigo.Text = inventario[i].Codigo;
                    txtNombre.Text = inventario[i].Nombre;
                    nudPrecio.Value = inventario[i].Precio;
                    nudStock.Value = inventario[i].Stock;
                    cboCategoria.Text = inventario[i].Categoria;

                    break;
                }
            }
        }

        private void btnBuscarCodigo_Click(object sender, EventArgs e)
        {
            string codigoBuscado = txtBuscarCodigo.Text.Trim();

            if (codigoBuscado == "")
            {
                MessageBox.Show("Ingrese el código a buscar.");
                return;
            }

            dgvProductos.Rows.Clear();
            bool encontrado = false;

            // Búsqueda secuencial
            for (int i = 0; i < inventario.Count; i++)
            {
                if (inventario[i].Codigo.Equals(codigoBuscado, StringComparison.OrdinalIgnoreCase))
                {
                    Producto p = inventario[i];
                    int fila = dgvProductos.Rows.Add(
                        p.Codigo,
                        p.Nombre,
                        p.Precio.ToString("N2"),
                        p.Stock,
                        p.Categoria,
                        (p.Precio * p.Stock).ToString("N2")
                    );

                    if (p.Stock <= stockMinimo)
                        dgvProductos.Rows[fila].DefaultCellStyle.BackColor = Color.LightCoral;

                    encontrado = true;
                    break;
                }
            }

            if (!encontrado)
            {
                MessageBox.Show("No se encontró un producto con ese código.");
                ActualizarTabla();
            }
        }

        private void btnBuscarNombre_Click(object sender, EventArgs e)
        {
            string nombreBuscado = txtBuscarNombre.Text.Trim().ToLower();

            if (nombreBuscado == "")
            {
                MessageBox.Show("Ingrese el nombre a buscar.");
                return;
            }

            dgvProductos.Rows.Clear();
            bool encontrado = false;

            for (int i = 0; i < inventario.Count; i++)
            {
                if (inventario[i].Nombre.ToLower().Contains(nombreBuscado))
                {
                    Producto p = inventario[i];
                    int fila = dgvProductos.Rows.Add(
                        p.Codigo,
                        p.Nombre,
                        p.Precio.ToString("N2"),
                        p.Stock,
                        p.Categoria,
                        (p.Precio * p.Stock).ToString("N2")
                    );

                    if (p.Stock <= stockMinimo)
                        dgvProductos.Rows[fila].DefaultCellStyle.BackColor = Color.LightCoral;

                    encontrado = true;
                }
            }

            if (!encontrado)
            {
                MessageBox.Show("No se encontraron productos con ese nombre.");
                ActualizarTabla();
            }
        }

        private void btnMostrarTodo_Click(object sender, EventArgs e)
        {
            ActualizarTabla();
        }
      
    }
}
