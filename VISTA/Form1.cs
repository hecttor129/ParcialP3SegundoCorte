using System;
using System.Drawing;
using System.Windows.Forms;
using BLL;
using ENTITY;

namespace VISTA
{
    public partial class Form1 : Form
    {
        private CategoriaService categoriaService;
        private ProveedorService proveedorService;
        private ProductoService productoService;
        private MovimientoService movimientoService;

        // UI Controls - Productos
        private DataGridView dgvProductos;
        private TextBox txtProdId, txtProdNombre, txtProdDesc, txtProdPrecio, txtProdStock, txtProdStockMin;
        private ComboBox cbProdCategoria, cbProdProveedor;
        private Button btnProdAgregar, btnProdEditar, btnProdEliminar;
        
        // UI Controls - Categorias
        private DataGridView dgvCategorias;
        private TextBox txtCatId, txtCatNombre, txtCatDesc;
        private Button btnCatAgregar, btnCatEditar, btnCatEliminar;

        // UI Controls - Proveedores
        private DataGridView dgvProveedores;
        private TextBox txtProvId, txtProvNombre, txtProvContacto, txtProvTelefono, txtProvEmail;
        private Button btnProvAgregar, btnProvEditar, btnProvEliminar;

        // UI Controls - Movimientos
        private DataGridView dgvMovimientos;
        private TextBox txtMovId, txtMovCantidad, txtMovDesc;
        private ComboBox cbMovProducto, cbMovTipo;
        private Button btnMovRegistrar;

        public Form1()
        {
            InitializeComponent();
            InitServices();
            BuildUI();
        }

        private void InitServices()
        {
            categoriaService = new CategoriaService();
            proveedorService = new ProveedorService();
            productoService = new ProductoService();
            movimientoService = new MovimientoService();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void BuildUI()
        {
            // ===== TAB PRODUCTOS =====
            int y = 20;
            tabProductos.Controls.Add(new Label() { Text = "ID:", Location = new Point(20, y), AutoSize = true });
            txtProdId = new TextBox() { Location = new Point(100, y), Width = 150 };
            tabProductos.Controls.Add(txtProdId);
            
            tabProductos.Controls.Add(new Label() { Text = "Nombre:", Location = new Point(280, y), AutoSize = true });
            txtProdNombre = new TextBox() { Location = new Point(360, y), Width = 150 };
            tabProductos.Controls.Add(txtProdNombre);

            y += 30;
            tabProductos.Controls.Add(new Label() { Text = "Descripción:", Location = new Point(20, y), AutoSize = true });
            txtProdDesc = new TextBox() { Location = new Point(100, y), Width = 150 };
            tabProductos.Controls.Add(txtProdDesc);

            tabProductos.Controls.Add(new Label() { Text = "Precio:", Location = new Point(280, y), AutoSize = true });
            txtProdPrecio = new TextBox() { Location = new Point(360, y), Width = 150 };
            tabProductos.Controls.Add(txtProdPrecio);

            y += 30;
            tabProductos.Controls.Add(new Label() { Text = "Stock:", Location = new Point(20, y), AutoSize = true });
            txtProdStock = new TextBox() { Location = new Point(100, y), Width = 150 };
            tabProductos.Controls.Add(txtProdStock);

            tabProductos.Controls.Add(new Label() { Text = "Stock Min:", Location = new Point(280, y), AutoSize = true });
            txtProdStockMin = new TextBox() { Location = new Point(360, y), Width = 150 };
            tabProductos.Controls.Add(txtProdStockMin);

            y += 30;
            tabProductos.Controls.Add(new Label() { Text = "Categoría:", Location = new Point(20, y), AutoSize = true });
            cbProdCategoria = new ComboBox() { Location = new Point(100, y), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            tabProductos.Controls.Add(cbProdCategoria);

            tabProductos.Controls.Add(new Label() { Text = "Proveedor:", Location = new Point(280, y), AutoSize = true });
            cbProdProveedor = new ComboBox() { Location = new Point(360, y), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            tabProductos.Controls.Add(cbProdProveedor);

            y += 40;
            btnProdAgregar = new Button() { Text = "Agregar", Location = new Point(100, y), Width = 100 };
            btnProdAgregar.Click += BtnProdAgregar_Click;
            tabProductos.Controls.Add(btnProdAgregar);

            btnProdEditar = new Button() { Text = "Editar", Location = new Point(210, y), Width = 100 };
            btnProdEditar.Click += BtnProdEditar_Click;
            tabProductos.Controls.Add(btnProdEditar);

            btnProdEliminar = new Button() { Text = "Eliminar", Location = new Point(320, y), Width = 100 };
            btnProdEliminar.Click += BtnProdEliminar_Click;
            tabProductos.Controls.Add(btnProdEliminar);

            y += 40;
            dgvProductos = new DataGridView() { Location = new Point(20, y), Width = 840, Height = 350, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AllowUserToAddRows = false };
            dgvProductos.CellClick += DgvProductos_CellClick;
            dgvProductos.CellFormatting += DgvProductos_CellFormatting;
            tabProductos.Controls.Add(dgvProductos);

            // ===== TAB CATEGORIAS =====
            y = 20;
            tabCategorias.Controls.Add(new Label() { Text = "ID:", Location = new Point(20, y), AutoSize = true });
            txtCatId = new TextBox() { Location = new Point(100, y), Width = 200 };
            tabCategorias.Controls.Add(txtCatId);
            
            y += 30;
            tabCategorias.Controls.Add(new Label() { Text = "Nombre:", Location = new Point(20, y), AutoSize = true });
            txtCatNombre = new TextBox() { Location = new Point(100, y), Width = 200 };
            tabCategorias.Controls.Add(txtCatNombre);

            y += 30;
            tabCategorias.Controls.Add(new Label() { Text = "Descripción:", Location = new Point(20, y), AutoSize = true });
            txtCatDesc = new TextBox() { Location = new Point(100, y), Width = 200 };
            tabCategorias.Controls.Add(txtCatDesc);

            y += 40;
            btnCatAgregar = new Button() { Text = "Agregar", Location = new Point(20, y), Width = 90 };
            btnCatAgregar.Click += BtnCatAgregar_Click;
            tabCategorias.Controls.Add(btnCatAgregar);

            btnCatEditar = new Button() { Text = "Editar", Location = new Point(120, y), Width = 90 };
            btnCatEditar.Click += BtnCatEditar_Click;
            tabCategorias.Controls.Add(btnCatEditar);

            btnCatEliminar = new Button() { Text = "Eliminar", Location = new Point(220, y), Width = 90 };
            btnCatEliminar.Click += BtnCatEliminar_Click;
            tabCategorias.Controls.Add(btnCatEliminar);

            y += 40;
            dgvCategorias = new DataGridView() { Location = new Point(20, y), Width = 840, Height = 350, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AllowUserToAddRows = false };
            dgvCategorias.CellClick += DgvCategorias_CellClick;
            tabCategorias.Controls.Add(dgvCategorias);

            // ===== TAB PROVEEDORES =====
            y = 20;
            tabProveedores.Controls.Add(new Label() { Text = "ID:", Location = new Point(20, y), AutoSize = true });
            txtProvId = new TextBox() { Location = new Point(100, y), Width = 200 };
            tabProveedores.Controls.Add(txtProvId);
            
            y += 30;
            tabProveedores.Controls.Add(new Label() { Text = "Nombre:", Location = new Point(20, y), AutoSize = true });
            txtProvNombre = new TextBox() { Location = new Point(100, y), Width = 200 };
            tabProveedores.Controls.Add(txtProvNombre);

            y += 30;
            tabProveedores.Controls.Add(new Label() { Text = "Contacto:", Location = new Point(20, y), AutoSize = true });
            txtProvContacto = new TextBox() { Location = new Point(100, y), Width = 200 };
            tabProveedores.Controls.Add(txtProvContacto);

            y += 30;
            tabProveedores.Controls.Add(new Label() { Text = "Teléfono:", Location = new Point(20, y), AutoSize = true });
            txtProvTelefono = new TextBox() { Location = new Point(100, y), Width = 200 };
            tabProveedores.Controls.Add(txtProvTelefono);

            y += 30;
            tabProveedores.Controls.Add(new Label() { Text = "Email:", Location = new Point(20, y), AutoSize = true });
            txtProvEmail = new TextBox() { Location = new Point(100, y), Width = 200 };
            tabProveedores.Controls.Add(txtProvEmail);

            y += 40;
            btnProvAgregar = new Button() { Text = "Agregar", Location = new Point(20, y), Width = 90 };
            btnProvAgregar.Click += BtnProvAgregar_Click;
            tabProveedores.Controls.Add(btnProvAgregar);

            btnProvEditar = new Button() { Text = "Editar", Location = new Point(120, y), Width = 90 };
            btnProvEditar.Click += BtnProvEditar_Click;
            tabProveedores.Controls.Add(btnProvEditar);

            btnProvEliminar = new Button() { Text = "Eliminar", Location = new Point(220, y), Width = 90 };
            btnProvEliminar.Click += BtnProvEliminar_Click;
            tabProveedores.Controls.Add(btnProvEliminar);

            y += 40;
            dgvProveedores = new DataGridView() { Location = new Point(20, y), Width = 840, Height = 300, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AllowUserToAddRows = false };
            dgvProveedores.CellClick += DgvProveedores_CellClick;
            tabProveedores.Controls.Add(dgvProveedores);

            // ===== TAB MOVIMIENTOS =====
            y = 20;
            tabMovimientos.Controls.Add(new Label() { Text = "ID Mov:", Location = new Point(20, y), AutoSize = true });
            txtMovId = new TextBox() { Location = new Point(100, y), Width = 200 };
            tabMovimientos.Controls.Add(txtMovId);

            y += 30;
            tabMovimientos.Controls.Add(new Label() { Text = "Producto:", Location = new Point(20, y), AutoSize = true });
            cbMovProducto = new ComboBox() { Location = new Point(100, y), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            tabMovimientos.Controls.Add(cbMovProducto);

            y += 30;
            tabMovimientos.Controls.Add(new Label() { Text = "Tipo:", Location = new Point(20, y), AutoSize = true });
            cbMovTipo = new ComboBox() { Location = new Point(100, y), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cbMovTipo.Items.AddRange(new object[] { "ENTRADA", "SALIDA" });
            cbMovTipo.SelectedIndex = 0;
            tabMovimientos.Controls.Add(cbMovTipo);

            y += 30;
            tabMovimientos.Controls.Add(new Label() { Text = "Cantidad:", Location = new Point(20, y), AutoSize = true });
            txtMovCantidad = new TextBox() { Location = new Point(100, y), Width = 200 };
            tabMovimientos.Controls.Add(txtMovCantidad);

            y += 30;
            tabMovimientos.Controls.Add(new Label() { Text = "Descripción:", Location = new Point(20, y), AutoSize = true });
            txtMovDesc = new TextBox() { Location = new Point(100, y), Width = 200 };
            tabMovimientos.Controls.Add(txtMovDesc);

            y += 40;
            btnMovRegistrar = new Button() { Text = "Registrar Movimiento", Location = new Point(20, y), Width = 150 };
            btnMovRegistrar.Click += BtnMovRegistrar_Click;
            tabMovimientos.Controls.Add(btnMovRegistrar);

            y += 40;
            dgvMovimientos = new DataGridView() { Location = new Point(20, y), Width = 840, Height = 300, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AllowUserToAddRows = false };
            tabMovimientos.Controls.Add(dgvMovimientos);
        }

        private void LoadData()
        {
            LoadCategorias();
            LoadProveedores();
            LoadProductos();
            LoadMovimientos();
        }

        private void LoadCategorias()
        {
            var categorias = categoriaService.Consultar();
            dgvCategorias.DataSource = categorias;
            
            cbProdCategoria.DataSource = categorias;
            cbProdCategoria.DisplayMember = "NombreCategoria";
            cbProdCategoria.ValueMember = "IdCategoria";
        }

        private void LoadProveedores()
        {
            var proveedores = proveedorService.Consultar();
            dgvProveedores.DataSource = proveedores;

            cbProdProveedor.DataSource = proveedores;
            cbProdProveedor.DisplayMember = "Nombre";
            cbProdProveedor.ValueMember = "IdProveedor";
        }

        private void LoadProductos()
        {
            var productos = productoService.Consultar();
            dgvProductos.DataSource = productos;

            cbMovProducto.DataSource = productos;
            cbMovProducto.DisplayMember = "Nombre";
            cbMovProducto.ValueMember = "IdProducto";
        }

        private void LoadMovimientos()
        {
            dgvMovimientos.DataSource = movimientoService.Consultar();
        }

        // ===== CATEGORIAS EVENTS =====
        private void BtnCatAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                Categoria cat = new Categoria
                {
                    IdCategoria = txtCatId.Text,
                    NombreCategoria = txtCatNombre.Text,
                    Descripcion = txtCatDesc.Text
                };

                string msg = categoriaService.Guardar(cat);
                MessageBox.Show(msg);
                LoadCategorias();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnCatEditar_Click(object sender, EventArgs e)
        {
            try
            {
                Categoria cat = new Categoria
                {
                    IdCategoria = txtCatId.Text,
                    NombreCategoria = txtCatNombre.Text,
                    Descripcion = txtCatDesc.Text
                };

                if (categoriaService.Actualizar(cat))
                {
                    MessageBox.Show("Categoría actualizada.");
                    LoadCategorias();
                }
                else
                {
                    MessageBox.Show("Error al actualizar la categoría.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnCatEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("¿Seguro que desea eliminar esta categoría?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    Categoria cat = new Categoria { IdCategoria = txtCatId.Text };
                    if (categoriaService.Eliminar(cat))
                    {
                        MessageBox.Show("Categoría eliminada.");
                        LoadCategorias();
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar la categoría.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void DgvCategorias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategorias.Rows[e.RowIndex];
                txtCatId.Text = row.Cells["IdCategoria"].Value?.ToString();
                txtCatNombre.Text = row.Cells["NombreCategoria"].Value?.ToString();
                txtCatDesc.Text = row.Cells["Descripcion"].Value?.ToString();
            }
        }

        // ===== PROVEEDORES EVENTS =====
        private void BtnProvAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                Proveedor prov = new Proveedor
                {
                    IdProveedor = txtProvId.Text,
                    Nombre = txtProvNombre.Text,
                    Contacto = txtProvContacto.Text,
                    Telefono = txtProvTelefono.Text,
                    Email = txtProvEmail.Text
                };

                string msg = proveedorService.Guardar(prov);
                MessageBox.Show(msg);
                LoadProveedores();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnProvEditar_Click(object sender, EventArgs e)
        {
            try
            {
                Proveedor prov = new Proveedor
                {
                    IdProveedor = txtProvId.Text,
                    Nombre = txtProvNombre.Text,
                    Contacto = txtProvContacto.Text,
                    Telefono = txtProvTelefono.Text,
                    Email = txtProvEmail.Text
                };

                if (proveedorService.Actualizar(prov))
                {
                    MessageBox.Show("Proveedor actualizado.");
                    LoadProveedores();
                }
                else
                {
                    MessageBox.Show("Error al actualizar el proveedor.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnProvEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("¿Seguro que desea eliminar este proveedor?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    Proveedor prov = new Proveedor { IdProveedor = txtProvId.Text };
                    if (proveedorService.Eliminar(prov))
                    {
                        MessageBox.Show("Proveedor eliminado.");
                        LoadProveedores();
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar el proveedor.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void DgvProveedores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProveedores.Rows[e.RowIndex];
                txtProvId.Text = row.Cells["IdProveedor"].Value?.ToString();
                txtProvNombre.Text = row.Cells["Nombre"].Value?.ToString();
                txtProvContacto.Text = row.Cells["Contacto"].Value?.ToString();
                txtProvTelefono.Text = row.Cells["Telefono"].Value?.ToString();
                txtProvEmail.Text = row.Cells["Email"].Value?.ToString();
            }
        }

        // ===== PRODUCTOS EVENTS =====
        private void BtnProdAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                Producto prod = new Producto
                {
                    IdProducto = txtProdId.Text,
                    Nombre = txtProdNombre.Text,
                    Descripcion = txtProdDesc.Text,
                    Precio = decimal.Parse(txtProdPrecio.Text),
                    Stock = int.Parse(txtProdStock.Text),
                    StockMinimo = int.Parse(txtProdStockMin.Text),
                    IdCategoria = cbProdCategoria.SelectedValue?.ToString(),
                    IdProveedor = cbProdProveedor.SelectedValue?.ToString()
                };

                string msg = productoService.Guardar(prod);
                MessageBox.Show(msg);
                LoadProductos();
            }
            catch (FormatException)
            {
                MessageBox.Show("Error: Verifique que Precio, Stock y Stock Mínimo sean números válidos.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnProdEditar_Click(object sender, EventArgs e)
        {
            try
            {
                Producto prod = new Producto
                {
                    IdProducto = txtProdId.Text,
                    Nombre = txtProdNombre.Text,
                    Descripcion = txtProdDesc.Text,
                    Precio = decimal.Parse(txtProdPrecio.Text),
                    Stock = int.Parse(txtProdStock.Text),
                    StockMinimo = int.Parse(txtProdStockMin.Text),
                    IdCategoria = cbProdCategoria.SelectedValue?.ToString(),
                    IdProveedor = cbProdProveedor.SelectedValue?.ToString()
                };

                if (productoService.Actualizar(prod))
                {
                    MessageBox.Show("Producto actualizado.");
                    LoadProductos();
                }
                else
                {
                    MessageBox.Show("Error al actualizar el producto.");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Error: Verifique que Precio, Stock y Stock Mínimo sean números válidos.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnProdEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("¿Seguro que desea eliminar este producto?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    Producto prod = new Producto { IdProducto = txtProdId.Text };
                    if (productoService.Eliminar(prod))
                    {
                        MessageBox.Show("Producto eliminado.");
                        LoadProductos();
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar el producto.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void DgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProductos.Rows[e.RowIndex];
                txtProdId.Text = row.Cells["IdProducto"].Value?.ToString();
                txtProdNombre.Text = row.Cells["Nombre"].Value?.ToString();
                txtProdDesc.Text = row.Cells["Descripcion"].Value?.ToString();
                txtProdPrecio.Text = row.Cells["Precio"].Value?.ToString();
                txtProdStock.Text = row.Cells["Stock"].Value?.ToString();
                txtProdStockMin.Text = row.Cells["StockMinimo"].Value?.ToString();
                cbProdCategoria.SelectedValue = row.Cells["IdCategoria"].Value?.ToString();
                cbProdProveedor.SelectedValue = row.Cells["IdProveedor"].Value?.ToString();
            }
        }

        private void DgvProductos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvProductos.Columns[e.ColumnIndex].Name == "Stock")
            {
                int stock = Convert.ToInt32(e.Value);
                int stockMin = Convert.ToInt32(dgvProductos.Rows[e.RowIndex].Cells["StockMinimo"].Value);

                if (stock <= stockMin)
                {
                    e.CellStyle.BackColor = Color.LightCoral;
                    e.CellStyle.ForeColor = Color.White;
                }
            }
        }

        // ===== MOVIMIENTOS EVENTS =====
        private void BtnMovRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                Movimiento mov = new Movimiento
                {
                    IdMovimiento = txtMovId.Text,
                    IdProducto = cbMovProducto.SelectedValue?.ToString(),
                    Tipo = cbMovTipo.SelectedItem?.ToString(),
                    Cantidad = int.Parse(txtMovCantidad.Text),
                    Fecha = DateTime.Now,
                    Descripcion = txtMovDesc.Text
                };

                string msg = movimientoService.RegistrarMovimiento(mov);
                MessageBox.Show(msg);
                LoadMovimientos();
                LoadProductos(); // Para refrescar el stock en la vista de productos
            }
            catch (FormatException)
            {
                MessageBox.Show("Error: Verifique que la Cantidad sea un número válido.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
