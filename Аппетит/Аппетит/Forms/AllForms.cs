using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Аппетит.Data;

namespace Аппетит.Forms
{
    public class LoginForm : Form
    {
        public User AuthenticatedUser { get; private set; }

        private Label lblLoginLogin;
        private TextBox txtLoginLogin;
        private Button btnLoginLogin;

        public LoginForm()
        {
            Text = "Аппетит — Авторизация";
            Width = 380;
            Height = 180;
            StartPosition = FormStartPosition.CenterScreen;

            lblLoginLogin = new Label { Left = 20, Top = 33, Text = "Логин:", AutoSize = true, Name = "lblLoginLogin" };
            txtLoginLogin = new TextBox { Left = 100, Top = 30, Width = 240, Name = "txtLoginLogin" };
            btnLoginLogin = new Button { Left = 100, Top = 70, Width = 240, Text = "Войти", Name = "btnLoginLogin" };

            Controls.Add(lblLoginLogin);
            Controls.Add(txtLoginLogin);
            Controls.Add(btnLoginLogin);

            btnLoginLogin.Click += BtnLoginLogin_Click;
            AcceptButton = btnLoginLogin;
        }

        private void BtnLoginLogin_Click(object sender, EventArgs e)
        {
            var login = txtLoginLogin.Text.Trim();
            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Введите логин.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var user = DataAccess.GetUserByLogin(login);
            if (user == null)
            {
                MessageBox.Show("Пользователь не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            AuthenticatedUser = user;
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    public class CatalogForm : Form
    {
        private readonly User _user;

        private Label lblCatalogSearch;
        private TextBox txtCatalogSearch;
        private Label lblCatalogCategory;
        private ComboBox cbCatalogCategory;
        private Label lblCatalogSubcategory;
        private ComboBox cbCatalogSubcategory;
        private Label lblCatalogSort;
        private ComboBox cbCatalogSort;
        private CheckBox chkCatalogAsc;
        private CheckBox chkCatalogLow;
        private PictureBox picCatalogImage;
        private DataGridView gridCatalog;
        private Button btnCatalogOrder;
        private Button btnCatalogOrders;

        public CatalogForm(User user)
        {
            _user = user;
            Text = "Аппетит — Каталог товаров";
            Width = 1200;
            Height = 660;
            MinimumSize = new Size(1050, 560);
            StartPosition = FormStartPosition.CenterScreen;

            picCatalogImage = new PictureBox
            {
                Dock = DockStyle.Right,
                Width = 240,
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                Name = "picCatalogImage"
            };

            gridCatalog = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Name = "gridCatalog"
            };

            var top = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                Padding = new Padding(5),
                Name = "panelCatalogTop"
            };

            lblCatalogSearch = new Label { Text = "Поиск:", AutoSize = true, Padding = new Padding(0, 8, 0, 0), Margin = new Padding(5, 0, 0, 0), Name = "lblCatalogSearch" };
            txtCatalogSearch = new TextBox { Width = 150, Margin = new Padding(5, 8, 0, 0), Name = "txtCatalogSearch" };

            lblCatalogCategory = new Label { Text = "Категория:", AutoSize = true, Padding = new Padding(10, 8, 0, 0), Margin = new Padding(5, 0, 0, 0), Name = "lblCatalogCategory" };
            cbCatalogCategory = new ComboBox { Width = 160, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(5, 8, 0, 0), Name = "cbCatalogCategory" };

            lblCatalogSubcategory = new Label { Text = "Подкатегория:", AutoSize = true, Padding = new Padding(10, 8, 0, 0), Margin = new Padding(5, 0, 0, 0), Name = "lblCatalogSubcategory" };
            cbCatalogSubcategory = new ComboBox { Width = 160, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(5, 8, 0, 0), Name = "cbCatalogSubcategory" };

            lblCatalogSort = new Label { Text = "Сортировка:", AutoSize = true, Padding = new Padding(10, 8, 0, 0), Margin = new Padding(5, 0, 0, 0), Name = "lblCatalogSort" };
            cbCatalogSort = new ComboBox { Width = 130, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(5, 8, 0, 0), Name = "cbCatalogSort" };
            cbCatalogSort.Items.AddRange(new object[] { "Наименование", "Цена", "Остаток" });
            cbCatalogSort.SelectedIndex = 0;

            chkCatalogAsc = new CheckBox
            {
                Text = "По возрастанию",
                Checked = true,
                AutoSize = false,
                Width = 140,
                Height = 26,
                Padding = new Padding(0),
                Margin = new Padding(10, 8, 0, 0),
                Name = "chkCatalogAsc"
            };

            chkCatalogLow = new CheckBox
            {
                Text = "Остаток ≤ 3",
                AutoSize = false,
                Width = 110,
                Height = 26,
                Padding = new Padding(0),
                Margin = new Padding(10, 8, 0, 0),
                Name = "chkCatalogLow"
            };

            top.Controls.AddRange(new Control[]
            {
                lblCatalogSearch, txtCatalogSearch,
                lblCatalogCategory, cbCatalogCategory,
                lblCatalogSubcategory, cbCatalogSubcategory,
                lblCatalogSort, cbCatalogSort,
                chkCatalogAsc, chkCatalogLow
            });

            var bottom = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 44,
                Padding = new Padding(5),
                Name = "panelCatalogBottom"
            };
            btnCatalogOrder = new Button { Text = "Оформить заказ", Width = 160, Enabled = _user != null, Name = "btnCatalogOrder" };
            btnCatalogOrders = new Button { Text = "Заказы", Width = 120, Enabled = _user != null && _user.RoleId >= 2, Name = "btnCatalogOrders" };
            bottom.Controls.Add(btnCatalogOrder);
            bottom.Controls.Add(btnCatalogOrders);

            Controls.Add(gridCatalog);
            Controls.Add(picCatalogImage);
            Controls.Add(top);
            Controls.Add(bottom);

            txtCatalogSearch.TextChanged += (s, e) => LoadCatalog();
            cbCatalogCategory.SelectedIndexChanged += CbCatalogCategory_Changed;
            cbCatalogSubcategory.SelectedIndexChanged += (s, e) => LoadCatalog();
            cbCatalogSort.SelectedIndexChanged += (s, e) => LoadCatalog();
            chkCatalogAsc.CheckedChanged += (s, e) => LoadCatalog();
            chkCatalogLow.CheckedChanged += (s, e) => LoadCatalog();
            gridCatalog.SelectionChanged += GridCatalog_SelectionChanged;
            btnCatalogOrder.Click += BtnCatalogOrder_Click;
            btnCatalogOrders.Click += BtnCatalogOrders_Click;

            LoadFilters();
            LoadCatalog();
        }

        private void LoadFilters()
        {
            cbCatalogCategory.DataSource = DataAccess.GetCategories();
            cbCatalogCategory.DisplayMember = "Наименование";
            cbCatalogCategory.ValueMember = "КодКатегории";
            cbCatalogCategory.SelectedIndex = -1;
        }

        private void CbCatalogCategory_Changed(object sender, EventArgs e)
        {
            if (cbCatalogCategory.SelectedValue is int catId)
            {
                cbCatalogSubcategory.DataSource = DataAccess.GetSubcategories(catId);
                cbCatalogSubcategory.DisplayMember = "Наименование";
                cbCatalogSubcategory.ValueMember = "КодПодкатегории";
                cbCatalogSubcategory.SelectedIndex = -1;
            }
            else
            {
                cbCatalogSubcategory.DataSource = null;
            }
            LoadCatalog();
        }

        private void LoadCatalog()
        {
            int? catId = cbCatalogCategory.SelectedValue is int c ? c : (int?)null;
            int? subId = cbCatalogSubcategory.SelectedValue is int s ? s : (int?)null;

            var data = DataAccess.GetCatalog(
                txtCatalogSearch.Text,
                catId,
                subId,
                chkCatalogLow.Checked,
                cbCatalogSort.SelectedItem?.ToString() ?? "Наименование",
                chkCatalogAsc.Checked);

            gridCatalog.DataSource = null;
            gridCatalog.DataSource = data;

            if (gridCatalog.Columns["ImagePath"] != null) gridCatalog.Columns["ImagePath"].Visible = false;
            if (gridCatalog.Columns["ProductId"] != null) gridCatalog.Columns["ProductId"].Visible = false;

            foreach (DataGridViewRow row in gridCatalog.Rows)
            {
                if (row.Cells["TotalStock"].Value is int st && st <= 3)
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
            }

            if (gridCatalog.Rows.Count > 0)
            {
                for (int i = 0; i < gridCatalog.Columns.Count; i++)
                {
                    if (gridCatalog.Columns[i].Visible)
                    {
                        gridCatalog.CurrentCell = gridCatalog.Rows[0].Cells[i];
                        break;
                    }
                }
            }
        }

        private void GridCatalog_SelectionChanged(object sender, EventArgs e)
        {
            if (gridCatalog.CurrentRow?.DataBoundItem is ProductView p)
            {
                string path = p.ImagePath;
                if (!string.IsNullOrEmpty(path) && System.IO.File.Exists(path))
                {
                    using (var img = Image.FromFile(path))
                        picCatalogImage.Image = new Bitmap(img);
                }
                else
                {
                    string stub = System.IO.Path.Combine(Application.StartupPath, "images", "no_image.jpg");
                    if (System.IO.File.Exists(stub))
                    {
                        using (var img = Image.FromFile(stub))
                            picCatalogImage.Image = new Bitmap(img);
                    }
                    else
                    {
                        picCatalogImage.Image = null;
                    }
                }
            }
        }

        private void BtnCatalogOrder_Click(object sender, EventArgs e)
        {
            if (gridCatalog.CurrentRow?.DataBoundItem is ProductView p)
            {
                using (var f = new OrderForm(_user, p.ProductId))
                    f.ShowDialog();
                LoadCatalog();
            }
            else
            {
                MessageBox.Show("Выберите товар.", "Внимание");
            }
        }

        private void BtnCatalogOrders_Click(object sender, EventArgs e)
        {
            using (var f = new OrdersForm(_user))
                f.ShowDialog();
            LoadCatalog();
        }
    }

    public class OrderForm : Form
    {
        private readonly User _user;
        private readonly int? _presetProductId;

        private Label lblOrderCustomer;
        private ComboBox cbOrderCustomer;
        private Label lblOrderDate;
        private DateTimePicker dtpOrderDate;
        private DataGridView gridOrderItems;
        private Button btnOrderAdd;
        private Button btnOrderSave;
        private Label lblOrderTotal;

        public OrderForm(User user, int? presetProductId = null)
        {
            _user = user;
            _presetProductId = presetProductId;

            Text = "Аппетит — Оформление заказа";
            Width = 950;
            Height = 580;
            MinimumSize = new Size(800, 500);
            StartPosition = FormStartPosition.CenterParent;

            gridOrderItems = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Name = "gridOrderItems"
            };
            gridOrderItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "ItemId", HeaderText = "Id", Visible = false });
            gridOrderItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductName", HeaderText = "Товар", ReadOnly = true });
            gridOrderItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "SizeValue", HeaderText = "Фасовка", ReadOnly = true });
            gridOrderItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "Stock", HeaderText = "Остаток", ReadOnly = true });
            gridOrderItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "Price", HeaderText = "Цена со скидкой", ReadOnly = true });
            gridOrderItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "Quantity", HeaderText = "Количество" });
            gridOrderItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "LineSum", HeaderText = "Сумма", ReadOnly = true });

            var top = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                Padding = new Padding(5),
                Name = "panelOrderTop"
            };

            lblOrderCustomer = new Label { Text = "Клиент:", AutoSize = true, Padding = new Padding(0, 8, 0, 0), Margin = new Padding(5, 0, 0, 0), Name = "lblOrderCustomer" };
            cbOrderCustomer = new ComboBox { Width = 300, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(5, 8, 0, 0), Name = "cbOrderCustomer" };

            lblOrderDate = new Label { Text = "Дата:", AutoSize = true, Padding = new Padding(10, 8, 0, 0), Margin = new Padding(5, 0, 0, 0), Name = "lblOrderDate" };
            dtpOrderDate = new DateTimePicker { Width = 120, Format = DateTimePickerFormat.Short, Margin = new Padding(5, 8, 0, 0), Name = "dtpOrderDate" };

            top.Controls.AddRange(new Control[]
            {
                lblOrderCustomer, cbOrderCustomer, lblOrderDate, dtpOrderDate
            });

            var bottom = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 44,
                Padding = new Padding(5),
                Name = "panelOrderBottom"
            };
            btnOrderAdd = new Button { Text = "Добавить товар", Width = 150, Name = "btnOrderAdd" };
            btnOrderSave = new Button { Text = "Сохранить заказ", Width = 150, Name = "btnOrderSave" };
            lblOrderTotal = new Label { AutoSize = true, Padding = new Padding(20, 10, 0, 0), Font = new Font("Segoe UI", 10, FontStyle.Bold), Name = "lblOrderTotal" };
            bottom.Controls.AddRange(new Control[] { btnOrderAdd, btnOrderSave, lblOrderTotal });

            Controls.Add(gridOrderItems);
            Controls.Add(top);
            Controls.Add(bottom);

            btnOrderAdd.Click += BtnOrderAdd_Click;
            btnOrderSave.Click += BtnOrderSave_Click;
            gridOrderItems.CellValueChanged += (s, e) => RecalcTotal();

            cbOrderCustomer.DataSource = DataAccess.GetCustomers();
            cbOrderCustomer.DisplayMember = "ФИО";
            cbOrderCustomer.ValueMember = "КодКлиента";

            if (_presetProductId.HasValue)
                AddProductItems(_presetProductId.Value);

            RecalcTotal();
        }

        private void AddProductItems(int productId)
        {
            var items = DataAccess.GetProductItems(productId);
            foreach (var it in items)
            {
                gridOrderItems.Rows.Add(
                    it.ProductItemId,
                    it.ProductName,
                    it.SizeValue,
                    it.StockQuantity,
                    it.PriceWithDiscount,
                    0,
                    0m);
            }
        }

        private void BtnOrderAdd_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Выберите товар в каталоге и снова нажмите «Оформить заказ».", "Подсказка");
        }

        private void RecalcTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in gridOrderItems.Rows)
            {
                int qty = 0;
                if (row.Cells["Quantity"].Value != null)
                    int.TryParse(row.Cells["Quantity"].Value.ToString(), out qty);

                decimal price = row.Cells["Price"].Value is decimal d ? d : 0m;
                row.Cells["LineSum"].Value = qty * price;
                total += qty * price;
            }
            lblOrderTotal.Text = $"Итого: {total:N2} ₽";
        }

        private void BtnOrderSave_Click(object sender, EventArgs e)
        {
            if (cbOrderCustomer.SelectedValue == null)
            {
                MessageBox.Show("Выберите клиента.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var lines = new List<Tuple<int, int, decimal>>();
            foreach (DataGridViewRow row in gridOrderItems.Rows)
            {
                int qty = 0;
                if (row.Cells["Quantity"].Value != null)
                    int.TryParse(row.Cells["Quantity"].Value.ToString(), out qty);
                if (qty <= 0) continue;

                int itemId = Convert.ToInt32(row.Cells["ItemId"].Value);
                decimal price = Convert.ToDecimal(row.Cells["Price"].Value);
                lines.Add(Tuple.Create(itemId, qty, price));
            }

            if (lines.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одну позицию с количеством > 0.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int orderId = DataAccess.CreateOrder(
                    Convert.ToInt32(cbOrderCustomer.SelectedValue),
                    dtpOrderDate.Value.Date,
                    lines);

                MessageBox.Show($"Заказ №{orderId} сохранён.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class OrdersForm : Form
    {
        private readonly User _user;

        private Label lblOrdersSearch;
        private TextBox txtOrdersSearch;
        private DataGridView gridOrdersList;
        private DataGridView gridOrdersItems;
        private Button btnOrdersDelete;
        private Button btnOrdersEditDate;
        private Button btnOrdersDeleteItem;
        private Label lblOrdersTotal;

        public OrdersForm(User user)
        {
            _user = user;
            Text = "Аппетит — Заказы";
            Width = 1150;
            Height = 660;
            MinimumSize = new Size(1000, 560);
            StartPosition = FormStartPosition.CenterParent;

            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                Name = "splitOrders"
            };

            gridOrdersList = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Name = "gridOrdersList"
            };
            gridOrdersItems = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Name = "gridOrdersItems"
            };
            split.Panel1.Controls.Add(gridOrdersList);
            split.Panel2.Controls.Add(gridOrdersItems);

            var top = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(5),
                Name = "panelOrdersTop"
            };
            lblOrdersSearch = new Label { Text = "Поиск:", AutoSize = true, Padding = new Padding(0, 8, 0, 0), Margin = new Padding(5, 0, 0, 0), Name = "lblOrdersSearch" };
            txtOrdersSearch = new TextBox { Width = 250, Margin = new Padding(5, 8, 0, 0), Name = "txtOrdersSearch" };
            top.Controls.AddRange(new Control[] { lblOrdersSearch, txtOrdersSearch });

            var bottom = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 44,
                Padding = new Padding(5),
                Name = "panelOrdersBottom"
            };
            btnOrdersDelete = new Button { Text = "Удалить заказ", Width = 140, Enabled = _user.RoleId >= 2, Name = "btnOrdersDelete" };
            btnOrdersEditDate = new Button { Text = "Изменить дату", Width = 140, Enabled = _user.RoleId == 3, Name = "btnOrdersEditDate" };
            btnOrdersDeleteItem = new Button { Text = "Удалить позицию", Width = 140, Enabled = _user.RoleId == 3, Name = "btnOrdersDeleteItem" };
            lblOrdersTotal = new Label { AutoSize = true, Padding = new Padding(20, 10, 0, 0), Font = new Font("Segoe UI", 10, FontStyle.Bold), Name = "lblOrdersTotal" };
            bottom.Controls.AddRange(new Control[] { btnOrdersDelete, btnOrdersEditDate, btnOrdersDeleteItem, lblOrdersTotal });

            Controls.Add(split);
            Controls.Add(top);
            Controls.Add(bottom);

            txtOrdersSearch.TextChanged += (s, e) => LoadOrders();
            gridOrdersList.SelectionChanged += GridOrdersList_SelectionChanged;
            btnOrdersDelete.Click += BtnOrdersDelete_Click;
            btnOrdersEditDate.Click += BtnOrdersEditDate_Click;
            btnOrdersDeleteItem.Click += BtnOrdersDeleteItem_Click;

            LoadOrders();
        }

        private void LoadOrders()
        {
            gridOrdersList.DataSource = null;
            gridOrdersList.DataSource = DataAccess.GetOrders(txtOrdersSearch.Text);
            if (gridOrdersList.Columns["OrderId"] != null) gridOrdersList.Columns["OrderId"].Visible = false;
        }

        private void GridOrdersList_SelectionChanged(object sender, EventArgs e)
        {
            if (gridOrdersList.CurrentRow?.DataBoundItem is OrderView o)
            {
                gridOrdersItems.DataSource = null;
                gridOrdersItems.DataSource = DataAccess.GetOrderItems(o.OrderId);
                if (gridOrdersItems.Columns["OrderItemId"] != null) gridOrdersItems.Columns["OrderItemId"].Visible = false;
                if (gridOrdersItems.Columns["ProductItemId"] != null) gridOrdersItems.Columns["ProductItemId"].Visible = false;
                lblOrdersTotal.Text = $"Сумма заказа: {o.TotalSum:N2} ₽";
            }
        }

        private void BtnOrdersDelete_Click(object sender, EventArgs e)
        {
            if (gridOrdersList.CurrentRow?.DataBoundItem is OrderView o)
            {
                if (MessageBox.Show($"Удалить заказ {o.OrderNumber}?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        DataAccess.DeleteOrder(o.OrderId);
                        LoadOrders();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Ошибка");
                    }
                }
            }
        }

        private void BtnOrdersEditDate_Click(object sender, EventArgs e)
        {
            if (gridOrdersList.CurrentRow?.DataBoundItem is OrderView o)
            {
                using (var dlg = new Form
                {
                    Text = "Новая дата",
                    Width = 300,
                    Height = 160,
                    StartPosition = FormStartPosition.CenterParent
                })
                {
                    var dtp = new DateTimePicker { Left = 20, Top = 20, Width = 240, Value = o.OrderDate };
                    var ok = new Button { Left = 20, Top = 60, Width = 100, Text = "OK", DialogResult = DialogResult.OK };
                    dlg.Controls.Add(dtp);
                    dlg.Controls.Add(ok);
                    dlg.AcceptButton = ok;

                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        DataAccess.UpdateOrderDate(o.OrderId, dtp.Value.Date);
                        LoadOrders();
                    }
                }
            }
        }

        private void BtnOrdersDeleteItem_Click(object sender, EventArgs e)
        {
            if (gridOrdersItems.CurrentRow?.DataBoundItem is OrderItemView it)
            {
                if (MessageBox.Show("Удалить позицию из заказа?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        DataAccess.DeleteOrderItem(it.OrderItemId);
                        GridOrdersList_SelectionChanged(null, null);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Ошибка");
                    }
                }
            }
        }
    }
}