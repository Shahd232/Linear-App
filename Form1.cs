
using System;
using System.Windows.Forms;

namespace WindowsFormsApp2
    {
    public partial class Form1 : Form
        {
        public Form1 ( )
            {
            InitializeComponent ();

            button1.Click += BtnCreate_Click;    
            button2.Click += BtnSolve_Click;     
            button3.Click += BtnRestart_Click;   
            button4.Click += BtnInverse_Click;   
            button5.Click += BtnTranspose_Click; 
            }

       
        private void BtnCreate_Click ( object sender, EventArgs e )
            {
            if (!int.TryParse ( textBox1.Text, out int rows ) || !int.TryParse ( textBox2.Text, out int cols ))
                {
                MessageBox.Show ( "Please enter valid numbers for rows and columns." );
                return;
                }

            dataGridView1.AllowUserToAddRows = false;
            dataGridView2.AllowUserToAddRows = false;

            int totalCols = cols + 1; 

            dataGridView1.RowCount = rows;
            dataGridView1.ColumnCount = totalCols;

            for (int i = 0; i < cols; i++)
                dataGridView1.Columns[i].HeaderText = "C" + (i + 1);

            dataGridView1.Columns[totalCols - 1].HeaderText = "Result";

            dataGridView2.Rows.Clear ();
            dataGridView2.Columns.Clear ();

            label1.Text = "Solution Type:";
            }

        
        private void BtnSolve_Click ( object sender, EventArgs e )
            {
            int rows = dataGridView1.RowCount;
            int cols = dataGridView1.ColumnCount;
            double[,] matrix = new double[rows, cols];

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    {
                    var val = dataGridView1[j, i].Value;
                    if (val == null || val.ToString () == "")
                        {
                        MessageBox.Show ( $"Cell ({i + 1},{j + 1}) is empty!" );
                        return;
                        }
                    if (!double.TryParse ( val.ToString (), out matrix[i, j] ))
                        {
                        MessageBox.Show ( $"Invalid number at ({i + 1},{j + 1})!" );
                        return;
                        }
                    }

            double[,] result = Gaussian ( matrix, rows, cols, out string solutionType );

            label1.Text = "Solution Type: " + solutionType;

            dataGridView2.RowCount = rows;
            dataGridView2.ColumnCount = cols;

            for (int i = 0; i < cols - 1; i++)
                dataGridView2.Columns[i].HeaderText = "C" + (i + 1);
            dataGridView2.Columns[cols - 1].HeaderText = "Result";

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    dataGridView2[j, i].Value = Math.Round ( result[i, j], 5 );
            }

        
        private void BtnRestart_Click ( object sender, EventArgs e )
            {
            textBox1.Text = "";
            textBox2.Text = "";

            dataGridView1.Rows.Clear ();
            dataGridView1.Columns.Clear ();
            dataGridView2.Rows.Clear ();
            dataGridView2.Columns.Clear ();
            dataGridView3.Rows.Clear ();
            dataGridView3.Columns.Clear ();
            dataGridView4.Rows.Clear ();
            dataGridView4.Columns.Clear ();

            label1.Text = "Solution Type:";
            label5.Text = "determine:"; 

            dataGridView1.AllowUserToAddRows = false;
            dataGridView2.AllowUserToAddRows = false;

            textBox1.Focus ();
            }

       
        private double[,] Gaussian ( double[,] mat, int n, int m, out string solutionType )
            {
            double[,] matrix = (double[,])mat.Clone ();
            solutionType = "Unique Solution";

            for (int i = 0; i < n; i++)
                {
                int maxRow = i;
                double maxVal = 0.0;
                for (int r = i; r < n; r++)
                    {
                    if (Math.Abs ( matrix[r, i] ) > maxVal)
                        {
                        maxVal = Math.Abs ( matrix[r, i] );
                        maxRow = r;
                        }
                    }

                if (Math.Abs ( maxVal ) < 1e-10) continue;

                if (maxRow != i)
                    {
                    for (int c = 0; c < m; c++)
                        {
                        double temp = matrix[i, c];
                        matrix[i, c] = matrix[maxRow, c];
                        matrix[maxRow, c] = temp;
                        }
                    }

                double pivot = matrix[i, i];
                for (int j = 0; j < m; j++)
                    matrix[i, j] /= pivot;

                for (int k = 0; k < n; k++)
                    {
                    if (k == i) continue;
                    double factor = matrix[k, i];
                    for (int j = 0; j < m; j++)
                        matrix[k, j] -= factor * matrix[i, j];
                    }
                }

            bool inconsistent = false;
            int pivotCount = 0;

            for (int i = 0; i < n; i++)
                {
                bool allZero = true;
                for (int j = 0; j < m - 1; j++)
                    {
                    if (Math.Abs ( matrix[i, j] ) > 1e-10)
                        {
                        allZero = false;
                        break;
                        }
                    }

                if (allZero && Math.Abs ( matrix[i, m - 1] ) > 1e-10)
                    inconsistent = true;

                for (int j = 0; j < m - 1; j++)
                    {
                    if (Math.Abs ( matrix[i, j] ) > 1e-10)
                        {
                        pivotCount++;
                        break;
                        }
                    }
                }

            if (inconsistent)
                solutionType = "No Solution";
            else if (pivotCount < m - 1)
                solutionType = "Infinite Solutions";

            return matrix;
            }

       
        private void BtnInverse_Click ( object sender, EventArgs e )
            {
            int rows = dataGridView1.RowCount;
            int cols = dataGridView1.ColumnCount - 1;

            if (rows != cols)
                {
                MessageBox.Show ( "Matrix must be square to find its inverse!" );
                return;
                }

            double[,] matrix = new double[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    {
                    var val = dataGridView1[j, i].Value;
                    if (val == null || val.ToString () == "")
                        {
                        MessageBox.Show ( $"Cell ({i + 1},{j + 1}) is empty!" );
                        return;
                        }
                    if (!double.TryParse ( val.ToString (), out matrix[i, j] ))
                        {
                        MessageBox.Show ( $"Invalid number at ({i + 1},{j + 1})!" );
                        return;
                        }
                    }

            double det = Determinant ( matrix );
            label5.Text = "determine: " + Math.Round ( det, 5 ); 

            if (Math.Abs ( det ) < 1e-10)
                {
                MessageBox.Show ( "Matrix is singular, inverse does not exist!" );
                return;
                }

            double[,] inv = InverseMatrix ( matrix );

            dataGridView3.RowCount = rows;
            dataGridView3.ColumnCount = cols;
            for (int i = 0; i < cols; i++) dataGridView3.Columns[i].HeaderText = "C" + (i + 1);

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    dataGridView3[j, i].Value = Math.Round ( inv[i, j], 5 );
            }

        
        private void BtnTranspose_Click ( object sender, EventArgs e )
            {
            int rows = dataGridView1.RowCount;
            int cols = dataGridView1.ColumnCount - 1;

            double[,] matrix = new double[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    {
                    var val = dataGridView1[j, i].Value;
                    if (val == null || val.ToString () == "")
                        {
                        MessageBox.Show ( $"Cell ({i + 1},{j + 1}) is empty!" );
                        return;
                        }
                    if (!double.TryParse ( val.ToString (), out matrix[i, j] ))
                        {
                        MessageBox.Show ( $"Invalid number at ({i + 1},{j + 1})!" );
                        return;
                        }
                    }

            double[,] transpose = new double[cols, rows];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    transpose[j, i] = matrix[i, j];

            dataGridView4.RowCount = cols;
            dataGridView4.ColumnCount = rows;
            for (int i = 0; i < rows; i++) dataGridView4.Columns[i].HeaderText = "C" + (i + 1);

            for (int i = 0; i < cols; i++)
                for (int j = 0; j < rows; j++)
                    dataGridView4[j, i].Value = Math.Round ( transpose[i, j], 5 );
            }

        
        private double Determinant ( double[,] mat )
            {
            int n = mat.GetLength ( 0 );
            if (n == 1) return mat[0, 0];
            if (n == 2) return mat[0, 0] * mat[1, 1] - mat[0, 1] * mat[1, 0];

            double det = 0;
            for (int p = 0; p < n; p++)
                {
                double[,] subMat = new double[n - 1, n - 1];
                for (int i = 1; i < n; i++)
                    {
                    int colIndex = 0;
                    for (int j = 0; j < n; j++)
                        {
                        if (j == p) continue;
                        subMat[i - 1, colIndex] = mat[i, j];
                        colIndex++;
                        }
                    }
                det += mat[0, p] * Math.Pow ( -1, p ) * Determinant ( subMat );
                }
            return det;
            }

        
        private double[,] InverseMatrix ( double[,] mat )
            {
            int n = mat.GetLength ( 0 );
            double[,] adj = new double[n, n];

            for (int i = 0; i < n; i++)
                {
                for (int j = 0; j < n; j++)
                    {
                    double[,] subMat = new double[n - 1, n - 1];
                    int r = 0;
                    for (int row = 0; row < n; row++)
                        {
                        if (row == i) continue;
                        int c = 0;
                        for (int col = 0; col < n; col++)
                            {
                            if (col == j) continue;
                            subMat[r, c] = mat[row, col];
                            c++;
                            }
                        r++;
                        }
                    adj[j, i] = Math.Pow ( -1, i + j ) * Determinant ( subMat ); 
                    }
                }

            double det = Determinant ( mat );
            double[,] inv = new double[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    inv[i, j] = adj[i, j] / det;

            return inv;
            }

        private void Form1_Load ( object sender, EventArgs e )
            {

            }
        }
    }

