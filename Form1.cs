using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab_6_LU
{
    public partial class Form1 : Form
    {
        // === 1. ПОЛЯ КЛАСУ (з Пункту 8) ===
        // Розмір масивів 6, щоб зручно використовувати 1-базовану індексацію (від 1 до 5)
        int N = 1; // розмірність системи
        int i = 0;
        int j = 0;
        int Change;
        double[,] A = new double[6, 6]; // матриця А
        double[] B = new double[6]; // вектор правої частини СЛАР
        double[] X = new double[6]; // вектор розв'язку СЛАР

        public Form1()
        {
            InitializeComponent();
        }

        // === 2. ОСНОВНІ МЕТОДИ РОЗВ'ЯЗАННЯ ===

        /// <summary>
        /// Метод Decomp (LU-розклад) - Пункт 9
        /// Реалізовано за методом Краута (U_ii = 1), як вимагають формули в лабі
        /// </summary>
        private void Decomp(int N, ref int Change)
        {
            int k;
            double temp;
            Change = 1; // 1-базований індекс

            // 1. Вибір максимального елемента у першому стовпці (Pivoting)
            double maxVal = Math.Abs(A[1, 1]);
            int maxIdx = 1;
            for (i = 2; i <= N; i++)
            {
                if (Math.Abs(A[i, 1]) > maxVal)
                {
                    maxVal = Math.Abs(A[i, 1]);
                    maxIdx = i;
                }
            }

            // 2. Перестановка рядків, якщо потрібно
            if (maxIdx != 1)
            {
                Change = maxIdx;
                for (j = 1; j <= N; j++)
                {
                    temp = A[1, j];
                    A[1, j] = A[maxIdx, j];
                    A[maxIdx, j] = temp;
                }
            }

            if (A[1, 1] == 0)
            {
                MessageBox.Show("Помилка: Нульовий елемент на A[1,1] після перестановки.");
                return;
            }

            // 3. Розрахунок L і U (Метод Краута: U_ii = 1)
            // A[i,j] буде зберігати L[i,j] для i >= j
            // A[i,j] буде зберігати U[i,j] для i < j

            // Перший рядок U (ділимо на L_11, тобто A[1,1])
            for (j = 2; j <= N; j++)
            {
                A[1, j] = A[1, j] / A[1, 1];
            }

            // Розрахунок решти елементів L і U
            for (i = 2; i <= N; i++)
            {
                // L[i,j] for j <= i (включно з діагоналлю)
                for (j = 2; j <= i; j++)
                {
                    double sum_L = 0;
                    for (k = 1; k < j; k++)
                    {
                        sum_L += A[i, k] * A[k, j];
                    }
                    A[i, j] = A[i, j] - sum_L;
                }

                // U[i,j] for j > i (вище діагоналі)
                for (j = i + 1; j <= N; j++)
                {
                    double sum_U = 0;
                    for (k = 1; k < i; k++)
                    {
                        sum_U += A[i, k] * A[k, j];
                    }

                    if (A[i, i] == 0)
                    {
                        MessageBox.Show("Помилка: Нульовий елемент на діагоналі A[" + i + "," + i + "]");
                        return;
                    }
                    A[i, j] = (A[i, j] - sum_U) / A[i, i];
                }
            }

            // Виведення результату LU-розкладення матриці А у таблицю С
            for (i = 0; i < N; i++)
                for (j = 0; j < N; j++)
                {
                    C_matrix_dgv.Rows[i].Cells[j].Value = Convert.ToString(A[i + 1, j + 1]);
                }
        } // завершення тіла методу Decomp

        /// <summary>
        /// Метод Solve (Розв'язок L*y=B, U*x=y) - Пункт 9
        /// </summary>
        private void Solve(int Change, int N)
        {
            int i, j;
            double temp;
            double sum;

            // 1. Перестановка елементів вектору B відповідно до 'Change'
            if (Change != 1)
            {
                temp = B[1];
                B[1] = B[Change];
                B[Change] = temp;
            }

            // 2. Прямий хід: Розв'язуємо L*y = B (Формула 3)
            // Результат 'y' тимчасово зберігаємо у векторі X
            if (A[1, 1] == 0) { MessageBox.Show("Помилка: Ділення на нуль (A[1,1])"); return; }
            X[1] = B[1] / A[1, 1]; // y_1 = b_1 / L_11

            for (i = 2; i <= N; i++)
            {
                sum = 0;
                for (j = 1; j < i; j++) // j from 1 to i-1
                {
                    sum += A[i, j] * X[j]; // A[i,j] - це L_ij, X[j] - це y_j
                }
                if (A[i, i] == 0) { MessageBox.Show("Помилка: Ділення на нуль (A[" + i + "," + i + "])"); return; }
                X[i] = (B[i] - sum) / A[i, i]; // y_i = (b_i - sum) / L_ii
            }

            // 3. Зворотний хід: Розв'язуємо U*x = y (Формула 4)
            // 'y' у нас в векторі X. Результат 'x' пишемо туди ж.
            // x_N = y_N (вже на місці)
            for (i = N - 1; i >= 1; i--)
            {
                sum = 0;
                for (j = i + 1; j <= N; j++) // j from i+1 to N
                {
                    sum += A[i, j] * X[j]; // A[i,j] - це U_ij, X[j] - це x_j
                }
                X[i] = X[i] - sum; // x_i = y_i - sum
            }
        }// Завершення тіла методу Solve

        /// <summary>
        /// Метод Гауса - Додаткове Завдання 1
        /// </summary>
        private void GaussSolve(int N)
        {
            // 1. Прямий хід (Forward Elimination)
            for (int k = 1; k <= N - 1; k++)
            {
                if (A[k, k] == 0)
                {
                    MessageBox.Show($"Помилка (Метод Гауса): Нульовий елемент на діагоналі A[{k},{k}].");
                    return;
                }
                for (int i = k + 1; i <= N; i++)
                {
                    double factor = A[i, k] / A[k, k];
                    for (int j = k; j <= N; j++)
                    {
                        A[i, j] = A[i, j] - factor * A[k, j];
                    }
                    B[i] = B[i] - factor * B[k];
                }
            }

            // 2. Зворотний хід (Backward Substitution)
            for (int i = N; i >= 1; i--)
            {
                double sum = 0;
                for (int j = i + 1; j <= N; j++)
                {
                    sum += A[i, j] * X[j];
                }

                if (A[i, i] == 0)
                {
                    MessageBox.Show($"Система не має єдиного розв'язку (A[{i},{i}] = 0).");
                    return;
                }
                X[i] = (B[i] - sum) / A[i, i];
            }

            // Виведення перетвореної (верхньо-трикутної) матриці у таблицю C
            for (int i = 0; i < N; i++)
                for (int j = 0; j < N; j++)
                {
                    C_matrix_dgv.Rows[i].Cells[j].Value = Convert.ToString(A[i + 1, j + 1]);
                }
        }

        // === 3. ОБРОБНИКИ ПОДІЙ (з Пунктів 12, 13, 14, 15) ===

        /// <summary>
        /// Завантаження форми - Пункт 12 + Додаткове завдання 2
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            X_vector_dgv.ReadOnly = true; // заборона введення даних у стовпець розв'язків
            // Заборона додавати рядки у гріди
            A_matrix_dgv.AllowUserToAddRows = false;
            B_vector_dgv.AllowUserToAddRows = false;
            X_vector_dgv.AllowUserToAddRows = false;
            C_matrix_dgv.AllowUserToAddRows = false; // Додано для C

            // Кількість стовпців і рядків матриці та векторів встановимо = 1
            A_matrix_dgv.ColumnCount = 1;
            A_matrix_dgv.RowCount = 1;
            X_vector_dgv.ColumnCount = 1;
            X_vector_dgv.RowCount = 1;
            B_vector_dgv.ColumnCount = 1;
            B_vector_dgv.RowCount = 1;
            C_matrix_dgv.ColumnCount = 1; // Додано для C
            C_matrix_dgv.RowCount = 1; // Додано для C

            // === Додаткове завдання 2: Заповнення ComboBox ===
            method_ComboBox.Items.Add("Метод LU-перетворення");
            method_ComboBox.Items.Add("Метод Гауса");
            method_ComboBox.SelectedIndex = 0; // Встановити LU як метод за замовчуванням
        }

        /// <summary>
        /// Зміна розмірності N - Пункт 13
        /// </summary>
        private void NUD_rozmir_ValueChanged(object sender, EventArgs e)
        {
            N = Convert.ToInt16(NUD_rozmir.Value);
            A_matrix_dgv.RowCount = N;
            A_matrix_dgv.ColumnCount = N;
            X_vector_dgv.RowCount = N;
            B_vector_dgv.RowCount = N;
            C_matrix_dgv.RowCount = N;
            C_matrix_dgv.ColumnCount = N;
        }

        /// <summary>
        /// Кнопка "Розв'язати" - Пункт 14 + Додаткове завдання 2
        /// </summary>
        private void BСreateGrid_Click(object sender, EventArgs e)
        {
            bool exc_A = false;
            bool exc_B = false;

            // 1. Зчитування матриці A
            for (i = 1; i <= N; i++)
                for (j = 1; j <= N; j++)
                {
                    try
                    {
                        A[i, j] = Convert.ToDouble(A_matrix_dgv[j - 1, i - 1].Value);
                        A_matrix_dgv[j - 1, i - 1].Style.ForeColor = Color.Black;
                    }
                    catch
                    {
                        A_matrix_dgv[j - 1, i - 1].Style.ForeColor = Color.Red;
                        exc_A = true;
                    }
                }

            // 2. Зчитування вектора B
            for (j = 0; j < N; j++)
            {
                try
                {
                    B[j + 1] = Convert.ToDouble(B_vector_dgv[0, j].Value);
                    B_vector_dgv[0, j].Style.ForeColor = Color.Black;
                }
                catch
                {
                    B_vector_dgv[0, j].Style.ForeColor = Color.Red;
                    exc_B = true;
                }
            }

            // 3. Перевірка на помилки вводу
            if (exc_A || exc_B)
            {
                MessageBox.Show("Помилка введення! Перевірте червоні комірки.");
                return;
            }

            // 4. === ВИБІР МЕТОДУ РОЗВ'ЯЗАННЯ (Додаткове Завдання) ===
            string selectedMethod = method_ComboBox.SelectedItem.ToString();

            if (selectedMethod == "Метод LU-перетворення")
            {
                Decomp(N, ref Change); // виклик методу Decomp
                Solve(Change, N);     // виклик методу Solve
            }
            else if (selectedMethod == "Метод Гауса")
            {
                GaussSolve(N); // Виклик методу Гауса
            }

            // 5. Виведення результату (спільне для обох методів)
            for (i = 0; i < N; i++)
            {
                X_vector_dgv[0, i].Value = X[i + 1].ToString();
            }
            MessageBox.Show("Розв'язок знайдено методом: " + selectedMethod);
        }

        /// <summary>
        /// Кнопка "Очистити" - з лаби
        /// </summary>
        private void BClear_Click(object sender, EventArgs e)
        {
            for (i = 0; i < N; i++)
                for (j = 0; j < N; j++)
                {
                    A_matrix_dgv[j, i].Value = "";
                    C_matrix_dgv[j, i].Value = "";
                }
            for (j = 0; j < N; j++)
            {
                B_vector_dgv[0, j].Value = "";
                X_vector_dgv[0, j].Value = "";
            }
        }

        /// <summary>
        /// Кнопка "Вихід" - з лаби
        /// </summary>
        private void BClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Скидання кольору при кліку на комірку A - Пункт 15
        /// </summary>
        private void A_matrix_dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            A_matrix_dgv.CurrentCell.Style.ForeColor = Color.Black;
        }

        /// <summary>
        /// Скидання кольору при кліку на комірку B - Пункт 15
        /// </summary>
        private void B_vector_dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            B_vector_dgv.CurrentCell.Style.ForeColor = Color.Black;
        }


        // === 4. ПУСТІ ОБРОБНИКИ (які згенерувала студія) ===
        // Їх можна залишити, вони не заважають
        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void C_matrix_dgv_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void X_vector_dgv_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void A_matrix_dgv_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void method_ComboBox_SelectedIndexChanged(object sender, EventArgs e) { }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}