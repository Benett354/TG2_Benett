using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Lab02_Ej5_Minimarket.Models;

namespace Lab02_Ej5_Minimarket
{
    public partial class FrmMinimarkett : Form
    {
        // =========================
        // Datos en memoria (estructuras dinámicas)
        // =========================
        private readonly BindingList<Cliente> _clientes = new BindingList<Cliente>();
        private readonly BindingList<Producto> _productos = new BindingList<Producto>();
        private readonly BindingList<Venta> _ventas = new BindingList<Venta>();

        // Carrito temporal (detalle de la venta en proceso)
        private readonly BindingList<DetalleVenta> _carrito = new BindingList<DetalleVenta>();

        // BindingSources para DataGridView (enlace estable)
        private readonly BindingSource _bsClientes = new BindingSource();
        private readonly BindingSource _bsProductos = new BindingSource();
        private readonly BindingSource _bsVentas = new BindingSource();
        private readonly BindingSource _bsCarrito = new BindingSource();
        private readonly BindingSource _bsDetalleSel = new BindingSource();

        private int _nextVentaNumero = 1;

        public FrmMinimarkett()
        {
            InitializeComponent();
        }

        // =========================
        // Inicialización general
        // =========================
        private void FrmMinimarket_Load(object sender, EventArgs e)
        {
            ConfigurarGrids();

            // Enlaces
            _bsClientes.DataSource = _clientes;
            _bsProductos.DataSource = _productos;
            _bsVentas.DataSource = _ventas;
            _bsCarrito.DataSource = _carrito;

            dgvClientes.DataSource = _bsClientes;
            dgvProductos.DataSource = _bsProductos;
            dgvVentas.DataSource = _bsVentas;
            dgvDetalle.DataSource = _bsCarrito;

            dgvDetalleVentaSel.DataSource = _bsDetalleSel;

            // Datos demo (puedes borrarlos si quieres)
            CargarDatosDemo();

            RefrescarCombos();
            ReiniciarVenta();

            // Filtros por defecto (últimos 30 días)
            dtpHasta.Value = DateTime.Today;
            dtpDesde.Value = DateTime.Today.AddDays(-30);

            ActualizarReportes();
        }

        private void ConfigurarGrids()
        {
            // Recomendación visual estable
            PrepararGrid(dgvClientes);
            PrepararGrid(dgvProductos);
            PrepararGrid(dgvVentas);
            PrepararGrid(dgvDetalle);
            PrepararGrid(dgvDetalleVentaSel);

            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalleVentaSel.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void PrepararGrid(DataGridView dgv)
        {
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoGenerateColumns = true;
        }

        private void CargarDatosDemo()
        {
            if (_clientes.Count > 0 || _productos.Count > 0) return;

            _clientes.Add(new Cliente("C001", "María López"));
            _clientes.Add(new Cliente("C002", "Pedro Pérez"));
            _clientes.Add(new Cliente("C003", "Ana Gómez"));

            _productos.Add(new Producto("P001", "Arroz 1 lb", 10.00m, 50));
            _productos.Add(new Producto("P002", "Soda 600ml", 5.00m, 80));
            _productos.Add(new Producto("P003", "Pan dulce", 2.00m, 120));
        }

        // =========================
        // Utilidades: búsqueda secuencial
        // =========================
        private Cliente BuscarCliente(string codigo)
        {
            for (int i = 0; i < _clientes.Count; i++)
                if (string.Equals(_clientes[i].Codigo, codigo, StringComparison.OrdinalIgnoreCase))
                    return _clientes[i];
            return null;
        }

        private Producto BuscarProducto(string codigo)
        {
            for (int i = 0; i < _productos.Count; i++)
                if (string.Equals(_productos[i].Codigo, codigo, StringComparison.OrdinalIgnoreCase))
                    return _productos[i];
            return null;
        }

        private Venta BuscarVentaPorNumero(int numero)
        {
            for (int i = 0; i < _ventas.Count; i++)
                if (_ventas[i].Numero == numero)
                    return _ventas[i];
            return null;
        }

        // =========================
        // Navegación (Inicio)
        // =========================
        private void btnGoCatalogos_Click(object sender, EventArgs e) => tabControl1.SelectedTab = tabCatalogos;
        private void btnGoVenta_Click(object sender, EventArgs e) => tabControl1.SelectedTab = tabVenta;
        private void btnGoHistorial_Click(object sender, EventArgs e) => tabControl1.SelectedTab = tabHistorial;

        // =========================
        // Catálogos: Clientes CRUD
        // =========================
        private void btnCliAgregar_Click(object sender, EventArgs e)
        {
            string cod = txtCliCod.Text.Trim();
            string nom = txtCliNombre.Text.Trim();

            if (cod == "" || nom == "")
            {
                MessageBox.Show("Complete código y nombre del cliente.");
                return;
            }

            if (BuscarCliente(cod) != null)
            {
                MessageBox.Show("Ya existe un cliente con ese código.");
                return;
            }

            _clientes.Add(new Cliente(cod, nom));
            LimpiarCliente();
            RefrescarCombos();
        }

        private void btnCliEditar_Click(object sender, EventArgs e)
        {
            string cod = txtCliCod.Text.Trim();
            string nom = txtCliNombre.Text.Trim();

            if (cod == "" || nom == "")
            {
                MessageBox.Show("Ingrese código y nombre para editar.");
                return;
            }

            Cliente c = BuscarCliente(cod);
            if (c == null)
            {
                MessageBox.Show("Cliente no encontrado.");
                return;
            }

            c.Nombre = nom;
            _bsClientes.ResetBindings(false);
            RefrescarCombos();
        }

        private void btnCliEliminar_Click(object sender, EventArgs e)
        {
            string cod = txtCliCod.Text.Trim();
            if (cod == "")
            {
                MessageBox.Show("Ingrese el código del cliente a eliminar.");
                return;
            }

            Cliente c = BuscarCliente(cod);
            if (c == null)
            {
                MessageBox.Show("Cliente no encontrado.");
                return;
            }

            // Validación: no eliminar cliente si tiene ventas registradas
            for (int i = 0; i < _ventas.Count; i++)
            {
                if (string.Equals(_ventas[i].CodigoCliente, cod, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("No se puede eliminar: el cliente tiene ventas registradas.");
                    return;
                }
            }

            _clientes.Remove(c);
            LimpiarCliente();
            RefrescarCombos();
        }

        private void btnCliLimpiar_Click(object sender, EventArgs e) => LimpiarCliente();

        private void LimpiarCliente()
        {
            txtCliCod.Clear();
            txtCliNombre.Clear();
            txtCliCod.Focus();
        }

        // Cargar datos al click del grid (editar rápido)
        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvClientes.Rows[e.RowIndex];
            txtCliCod.Text = row.Cells["Codigo"].Value?.ToString();
            txtCliNombre.Text = row.Cells["Nombre"].Value?.ToString();
        }

        // =========================
        // Catálogos: Productos CRUD
        // =========================
        private void btnProAgregar_Click(object sender, EventArgs e)
        {
            string cod = txtProCod.Text.Trim();
            string nom = txtProNombre.Text.Trim();

            if (!decimal.TryParse(txtProPrecio.Text.Trim(), out decimal precio) || precio < 0)
            {
                MessageBox.Show("Precio inválido. Use un número válido (ej. 10.50).");
                return;
            }

            if (!int.TryParse(txtProStock.Text.Trim(), out int stock) || stock < 0)
            {
                MessageBox.Show("Stock inválido. Use un entero >= 0.");
                return;
            }

            if (cod == "" || nom == "")
            {
                MessageBox.Show("Complete código y nombre del producto.");
                return;
            }

            if (BuscarProducto(cod) != null)
            {
                MessageBox.Show("Ya existe un producto con ese código.");
                return;
            }

            _productos.Add(new Producto(cod, nom, precio, stock));
            LimpiarProducto();
            RefrescarCombos();
        }

        private void btnProEditar_Click(object sender, EventArgs e)
        {
            string cod = txtProCod.Text.Trim();
            string nom = txtProNombre.Text.Trim();

            if (!decimal.TryParse(txtProPrecio.Text.Trim(), out decimal precio) || precio < 0)
            {
                MessageBox.Show("Precio inválido.");
                return;
            }

            if (!int.TryParse(txtProStock.Text.Trim(), out int stock) || stock < 0)
            {
                MessageBox.Show("Stock inválido.");
                return;
            }

            if (cod == "" || nom == "")
            {
                MessageBox.Show("Ingrese código y nombre para editar.");
                return;
            }

            Producto p = BuscarProducto(cod);
            if (p == null)
            {
                MessageBox.Show("Producto no encontrado.");
                return;
            }

            p.Nombre = nom;
            p.Precio = precio;
            p.Stock = stock;

            _bsProductos.ResetBindings(false);
            RefrescarCombos();
        }

        private void btnProEliminar_Click(object sender, EventArgs e)
        {
            string cod = txtProCod.Text.Trim();
            if (cod == "")
            {
                MessageBox.Show("Ingrese el código del producto a eliminar.");
                return;
            }

            Producto p = BuscarProducto(cod);
            if (p == null)
            {
                MessageBox.Show("Producto no encontrado.");
                return;
            }

            // Validación: no eliminar producto si aparece en ventas registradas
            for (int i = 0; i < _ventas.Count; i++)
            {
                var det = _ventas[i].Detalles;
                for (int j = 0; j < det.Count; j++)
                {
                    if (string.Equals(det[j].CodigoProducto, cod, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("No se puede eliminar: el producto ya fue vendido en el historial.");
                        return;
                    }
                }
            }

            _productos.Remove(p);
            LimpiarProducto();
            RefrescarCombos();
        }

        private void btnProLimpiar_Click(object sender, EventArgs e) => LimpiarProducto();

        private void LimpiarProducto()
        {
            txtProCod.Clear();
            txtProNombre.Clear();
            txtProPrecio.Clear();
            txtProStock.Clear();
            txtProCod.Focus();
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvProductos.Rows[e.RowIndex];

            txtProCod.Text = row.Cells["Codigo"].Value?.ToString();
            txtProNombre.Text = row.Cells["Nombre"].Value?.ToString();
            txtProPrecio.Text = row.Cells["Precio"].Value?.ToString();
            txtProStock.Text = row.Cells["Stock"].Value?.ToString();
        }

        // =========================
        // Nueva Venta
        // =========================
        private void RefrescarCombos()
        {
            cmbVentaCliente.DataSource = null;
            cmbVentaCliente.DataSource = _clientes;

            cmbVentaProducto.DataSource = null;
            cmbVentaProducto.DataSource = _productos;
        }

        private void ReiniciarVenta()
        {
            _carrito.Clear();
            dtpVentaFecha.Value = DateTime.Today;
            lblVentaNumero.Text = $"Venta #: {_nextVentaNumero}";
            ActualizarTotalVentaUI();
        }

        private void btnCancelarVenta_Click(object sender, EventArgs e)
        {
            ReiniciarVenta();
        }

        private void btnAgregarDetalle_Click(object sender, EventArgs e)
        {
            if (cmbVentaCliente.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un cliente.");
                return;
            }

            if (cmbVentaProducto.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un producto.");
                return;
            }

            if (!int.TryParse(txtVentaCantidad.Text.Trim(), out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Cantidad inválida. Use un entero mayor que 0.");
                return;
            }

            Producto prod = (Producto)cmbVentaProducto.SelectedItem;

            // Stock disponible considerando lo que ya está en el carrito
            int yaEnCarrito = 0;
            for (int i = 0; i < _carrito.Count; i++)
            {
                if (string.Equals(_carrito[i].CodigoProducto, prod.Codigo, StringComparison.OrdinalIgnoreCase))
                    yaEnCarrito += _carrito[i].Cantidad;
            }

            int disponibleReal = prod.Stock - yaEnCarrito;
            if (cantidad > disponibleReal)
            {
                MessageBox.Show($"Stock insuficiente. Disponible para vender: {disponibleReal}");
                return;
            }

            // Si ya existe el producto en el carrito, solo acumular cantidad
            for (int i = 0; i < _carrito.Count; i++)
            {
                if (string.Equals(_carrito[i].CodigoProducto, prod.Codigo, StringComparison.OrdinalIgnoreCase))
                {
                    _carrito[i].Cantidad += cantidad;
                    _bsCarrito.ResetBindings(false);
                    ActualizarTotalVentaUI();
                    txtVentaCantidad.Clear();
                    return;
                }
            }

            _carrito.Add(new DetalleVenta(prod.Codigo, prod.Nombre, cantidad, prod.Precio));
            ActualizarTotalVentaUI();
            txtVentaCantidad.Clear();
        }

        private void btnQuitarDetalle_Click(object sender, EventArgs e)
        {
            if (dgvDetalle.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una línea del detalle para quitar.");
                return;
            }

            var det = dgvDetalle.CurrentRow.DataBoundItem as DetalleVenta;
            if (det == null) return;

            _carrito.Remove(det);
            ActualizarTotalVentaUI();
        }

        private void btnFinalizarVenta_Click(object sender, EventArgs e)
        {
            if (cmbVentaCliente.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un cliente.");
                return;
            }

            if (_carrito.Count == 0)
            {
                MessageBox.Show("Debe agregar al menos un producto al detalle.");
                return;
            }

            Cliente cli = (Cliente)cmbVentaCliente.SelectedItem;

            // Crear venta
            Venta v = new Venta
            {
                Numero = _nextVentaNumero++,
                Fecha = dtpVentaFecha.Value.Date,
                CodigoCliente = cli.Codigo,
                NombreCliente = cli.Nombre,
                Detalles = new List<DetalleVenta>()
            };

            // Copiar carrito a venta y calcular total
            decimal total = 0m;
            for (int i = 0; i < _carrito.Count; i++)
            {
                var d = _carrito[i];
                v.Detalles.Add(new DetalleVenta(d.CodigoProducto, d.NombreProducto, d.Cantidad, d.PrecioUnitario));
                total += d.Subtotal;
            }
            v.Total = total;

            // Descontar stock
            for (int i = 0; i < v.Detalles.Count; i++)
            {
                Producto p = BuscarProducto(v.Detalles[i].CodigoProducto);
                if (p != null)
                    p.Stock -= v.Detalles[i].Cantidad;
            }

            // Registrar venta en historial
            _ventas.Add(v);

            // Refrescar UI relacionada
            _bsProductos.ResetBindings(false);
            RefrescarCombos();
            RefrescarVentasEnHistorial();

            ReiniciarVenta();
            ActualizarReportes();

            MessageBox.Show($"Venta registrada correctamente. Número: {v.Numero}\nTotal: Q{v.Total}");
        }

        private void ActualizarTotalVentaUI()
        {
            decimal total = 0m;
            for (int i = 0; i < _carrito.Count; i++)
                total += _carrito[i].Subtotal;

            lblTotalVenta.Text = $"Total: Q{total}";
        }

        // =========================
        // Historial + filtros + reportes
        // =========================
        private void RefrescarVentasEnHistorial(List<Venta> fuente = null)
        {
            // Para filtros, se usa un BindingSource temporal o se reasigna el DataSource del grid de ventas
            dgvVentas.DataSource = null;
            dgvVentas.DataSource = fuente ?? (IList<Venta>)_ventas;
        }

        private void btnFiltrarVentas_Click(object sender, EventArgs e)
        {
            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date;

            if (desde > hasta)
            {
                MessageBox.Show("Rango inválido: 'Desde' no puede ser mayor que 'Hasta'.");
                return;
            }

            string txtNum = txtBuscarNumVenta.Text.Trim();
            string txtCli = txtBuscarCliente.Text.Trim();

            List<Venta> filtradas = new List<Venta>();

            for (int i = 0; i < _ventas.Count; i++)
            {
                Venta v = _ventas[i];

                // Rango fecha
                if (v.Fecha < desde || v.Fecha > hasta) continue;

                // Filtro número
                if (txtNum != "")
                {
                    if (!int.TryParse(txtNum, out int n)) { MessageBox.Show("Número de venta inválido."); return; }
                    if (v.Numero != n) continue;
                }

                // Filtro cliente (por código o nombre)
                if (txtCli != "")
                {
                    bool ok = false;
                    if (v.CodigoCliente != null && v.CodigoCliente.IndexOf(txtCli, StringComparison.OrdinalIgnoreCase) >= 0) ok = true;
                    if (!ok && v.NombreCliente != null && v.NombreCliente.IndexOf(txtCli, StringComparison.OrdinalIgnoreCase) >= 0) ok = true;
                    if (!ok) continue;
                }

                filtradas.Add(v);
            }

            RefrescarVentasEnHistorial(filtradas);
        }

        private void btnVerTodasVentas_Click(object sender, EventArgs e)
        {
            txtBuscarNumVenta.Clear();
            txtBuscarCliente.Clear();
            RefrescarVentasEnHistorial();
        }

        private void dgvVentas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Venta v = dgvVentas.Rows[e.RowIndex].DataBoundItem as Venta;
            if (v == null) return;

            _bsDetalleSel.DataSource = null;
            _bsDetalleSel.DataSource = v.Detalles;
            dgvDetalleVentaSel.DataSource = _bsDetalleSel;
        }

        private void btnActualizarReportes_Click(object sender, EventArgs e)
        {
            ActualizarReportes();
        }

        private void ActualizarReportes()
        {
            // Reportes por rango día/mes: se calcula sobre el rango dtpDesde-dtpHasta (filtro)
            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date;

            if (desde > hasta)
            {
                // Estado seguro si el usuario pone rango inválido
                lblTotalVendido.Text = "Total vendido: Q0";
                lblTicketPromedio.Text = "Ticket promedio: Q0";
                lblVentaMayor.Text = "Venta mayor: (N/A)";
                lblVentaMenor.Text = "Venta menor: (N/A)";
                lblProductoTopUnidades.Text = "Top unidades: (N/A)";
                lblProductoTopIngresos.Text = "Top ingresos: (N/A)";
                lblClienteTop.Text = "Cliente top: (N/A)";
                return;
            }

            decimal totalVendido = 0m;
            int conteoVentas = 0;

            Venta mayor = null;
            Venta menor = null;

            // Acumuladores por producto y por cliente
            Dictionary<string, int> unidadesPorProd = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, decimal> ingresosPorProd = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, decimal> totalPorCliente = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < _ventas.Count; i++)
            {
                Venta v = _ventas[i];

                if (v.Fecha < desde || v.Fecha > hasta) continue;

                conteoVentas++;
                totalVendido += v.Total;

                if (mayor == null || v.Total > mayor.Total) mayor = v;
                if (menor == null || v.Total < menor.Total) menor = v;

                // Cliente top
                if (!totalPorCliente.ContainsKey(v.CodigoCliente))
                    totalPorCliente[v.CodigoCliente] = 0m;
                totalPorCliente[v.CodigoCliente] += v.Total;

                // Producto top (unidades e ingresos)
                for (int j = 0; j < v.Detalles.Count; j++)
                {
                    var d = v.Detalles[j];
                    if (!unidadesPorProd.ContainsKey(d.CodigoProducto))
                        unidadesPorProd[d.CodigoProducto] = 0;
                    unidadesPorProd[d.CodigoProducto] += d.Cantidad;

                    if (!ingresosPorProd.ContainsKey(d.CodigoProducto))
                        ingresosPorProd[d.CodigoProducto] = 0m;
                    ingresosPorProd[d.CodigoProducto] += d.Subtotal;
                }
            }

            decimal ticketProm = (conteoVentas == 0) ? 0m : (totalVendido / conteoVentas);

            lblTotalVendido.Text = $"Total vendido: Q{totalVendido}";
            lblTicketPromedio.Text = $"Ticket promedio: Q{ticketProm}";

            lblVentaMayor.Text = (mayor == null)
                ? "Venta mayor: (N/A)"
                : $"Venta mayor: #{mayor.Numero} Q{mayor.Total} ({mayor.NombreCliente})";

            lblVentaMenor.Text = (menor == null)
                ? "Venta menor: (N/A)"
                : $"Venta menor: #{menor.Numero} Q{menor.Total} ({menor.NombreCliente})";

            // Producto top por unidades
            string prodTopUni = null;
            int maxUni = -1;
            foreach (var kv in unidadesPorProd)
            {
                if (kv.Value > maxUni) { maxUni = kv.Value; prodTopUni = kv.Key; }
            }

            // Producto top por ingresos
            string prodTopIng = null;
            decimal maxIng = -1m;
            foreach (var kv in ingresosPorProd)
            {
                if (kv.Value > maxIng) { maxIng = kv.Value; prodTopIng = kv.Key; }
            }

            // Cliente top
            string cliTop = null;
            decimal maxCli = -1m;
            foreach (var kv in totalPorCliente)
            {
                if (kv.Value > maxCli) { maxCli = kv.Value; cliTop = kv.Key; }
            }

            lblProductoTopUnidades.Text = (prodTopUni == null)
                ? "Top unidades: (N/A)"
                : $"Top unidades: {NombreProductoPorCodigo(prodTopUni)} ({maxUni})";

            lblProductoTopIngresos.Text = (prodTopIng == null)
                ? "Top ingresos: (N/A)"
                : $"Top ingresos: {NombreProductoPorCodigo(prodTopIng)} (Q{maxIng})";

            lblClienteTop.Text = (cliTop == null)
                ? "Cliente top: (N/A)"
                : $"Cliente top: {NombreClientePorCodigo(cliTop)} (Q{maxCli})";
        }

        private string NombreProductoPorCodigo(string cod)
        {
            Producto p = BuscarProducto(cod);
            return (p == null) ? cod : $"{p.Codigo} - {p.Nombre}";
        }

        private string NombreClientePorCodigo(string cod)
        {
            Cliente c = BuscarCliente(cod);
            return (c == null) ? cod : $"{c.Codigo} - {c.Nombre}";
        }
    }
}