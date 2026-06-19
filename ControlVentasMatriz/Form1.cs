using System;
using System.Windows.Forms;

namespace ControlVentasMatriz
{
    public partial class Form1 : Form
    {
         private int[,] matrizVentas = new int[3, 4];

        public Form1()
        {
            InitializeComponent();
        }

         private void btnCargarMatriz_Click(object sender, EventArgs e)
        {
            dgvVentas.ColumnCount = 4;
            dgvVentas.RowCount = 3;

             for (int col = 0; col < 4; col++)
            {
                dgvVentas.Columns[col].Name = $"Sucursal {col + 1}";
            }

             for (int fila = 0; fila < 3; fila++)
            {
                dgvVentas.Rows[fila].HeaderCell.Value = $"Producto {fila + 1}";
            }

             for (int f = 0; f < 3; f++)
            {
                for (int c = 0; c < 4; c++)
                {
                    dgvVentas.Rows[f].Cells[c].Value = 0;
                    matrizVentas[f, c] = 0;
                }
            }
        }

         private void btnCalcularTotales_Click(object sender, EventArgs e)
        {
            lstReporte.Items.Clear();

             for (int f = 0; f < 3; f++)
            {
                for (int c = 0; c < 4; c++)
                {
                    if (dgvVentas.Rows[f].Cells[c].Value != null &&
                        int.TryParse(dgvVentas.Rows[f].Cells[c].Value.ToString(), out int valor))
                    {
                        matrizVentas[f, c] = valor;
                    }
                }
            }

              for (int f = 0; f < matrizVentas.GetLength(0); f++)
            {
                int totalProducto = 0;
                 for (int c = 0; c < matrizVentas.GetLength(1); c++)
                {
                    totalProducto += matrizVentas[f, c];
                }
                lstReporte.Items.Add($"Total de Ventas de Producto {f + 1}: ${totalProducto}");
            }

            lstReporte.Items.Add("--------------------------------------------------");

            for (int c = 0; c < matrizVentas.GetLength(1); c++)
            {
                int totalSucursal = 0;
                for (int f = 0; f < matrizVentas.GetLength(0); f++)
                {
                    totalSucursal += matrizVentas[f, c];
                }
                lstReporte.Items.Add($"Total de Ventas en Sucursal {c + 1}: ${totalSucursal}");
            }
        }
    }
}