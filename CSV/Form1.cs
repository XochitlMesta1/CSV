using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic.FileIO;
using CsvHelper;
using System.Globalization;

namespace CSV
{
    public partial class Form1 : Form

    {
        DataTable tabla = new DataTable();
        public Form1()
        {
            InitializeComponent();
            ConfigurarGrid();
        }
        void ConfigurarGrid()
        {
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDatos.AllowUserToAddRows = true;
            dgvDatos.AllowUserToDeleteRows = true;
        }

        void CargarCSV(string ruta)
        {
            try
            {
                tabla.Clear();
                tabla.Columns.Clear();

                using (var reader = new StreamReader(ruta))
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    using (var dr = new CsvDataReader(csv))
                    {
                        tabla.Load(dr);
                    }
                }

                dgvDatos.DataSource = tabla;

                string[] lineas = File.ReadAllLines(ruta);

                if (lineas.Length == 0)
                {
                    MessageBox.Show("El archivo está vacío");
                    return;
                }

                // Crear columnas con la primera fila
                string[] encabezados = lineas[0].Split(',');

                foreach (string col in encabezados)
                    tabla.Columns.Add(col);

                // Leer filas
                for (int i = 1; i < lineas.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lineas[i]))
                        continue; // saltar líneas vacías

                    string[] datos = lineas[i].Split(',');

                    if (datos.Length != tabla.Columns.Count)
                    {
                        MessageBox.Show($"Error en la línea {i + 1}: tiene {datos.Length} columnas y se esperaban {tabla.Columns.Count}");
                        continue; // no se cae el programa
                    }

                    tabla.Rows.Add(datos);
                }

                dgvDatos.DataSource = tabla;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer CSV: " + ex.Message);
            }
        }

        void GuardarCSV(string ruta)
        {
            try
            {
                tabla.Clear();
                tabla.Columns.Clear();

                string[] lineas = File.ReadAllLines(ruta);

                string[] encabezados = lineas[0].Split(',');

                foreach (string col in encabezados)
                    tabla.Columns.Add(col);

                for (int i = 1; i < lineas.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lineas[i])) continue;

                    string[] datos = lineas[i].Split(',');

                    // Validar columnas
                    if (datos.Length != tabla.Columns.Count)
                    {
                        MessageBox.Show($"Error en línea {i + 1}");
                        continue;
                    }

                    tabla.Rows.Add(datos);
                }

                dgvDatos.DataSource = tabla;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer CSV: " + ex.Message);
            }

            MessageBox.Show("CSV guardado correctamente");
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Archivos CSV (*.csv)|*.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                GuardarCSV(sfd.FileName);
            }
        }

        private void Abrir_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivos CSV (*.csv)|*.csv";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                CargarCSV(ofd.FileName);
            }
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivos CSV (*.csv)|*.csv";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                CargarCSV(ofd.FileName);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (tabla.Columns.Count == 0)
            {
                MessageBox.Show("Primero cargue un archivo CSV");
                return;
            }

            DataRow nuevaFila = tabla.NewRow();

            for (int i = 0; i < tabla.Columns.Count; i++)
            {
                nuevaFila[i] = "";
            }
            tabla.Rows.Add(nuevaFila);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvDatos.SelectedRows.Count > 0)
            {
                int index = dgvDatos.SelectedRows[0].Index;

                dgvDatos.EndEdit();

                if (index >= 0 && index < tabla.Rows.Count)
                {
                    tabla.Rows.RemoveAt(index);
                }
            }
            else
            {
                MessageBox.Show("Seleccione una fila");
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string texto = txtBuscar.Text.Trim();

            if (texto == "")
            {
                dgvDatos.DataSource = tabla; // mostrar todo
                return;
            }

            DataView dv = new DataView(tabla);
            dv.RowFilter = ConstruirFiltro(texto);
            dgvDatos.DataSource = dv;
        }
        string ConstruirFiltro(string texto)
        {
            string filtro = "";

            foreach (DataColumn col in tabla.Columns)
            {
                filtro += $"{col.ColumnName} LIKE '%{texto}%' OR ";
            }

            // quitar el último OR
            filtro = filtro.Substring(0, filtro.Length - 4);

            return filtro;
        }
     

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivos CSV (*.csv)|*.csv|Todos los archivos (*.*)|*.*";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                CargarCSV(ofd.FileName);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDatos.MultiSelect = false; // solo una fila
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            btnBuscar_Click(sender, e);
        }
    }
}

