using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace InterpolationSplineGUI
{
    public class Program
    {
        private static List<PointF> originalPoints = new List<PointF>();
        private static List<PointF> uniformLagrangePoints = new List<PointF>();
        private static List<PointF> chebyshevLagrangePoints = new List<PointF>();
        private static List<PointF> splinePoints = new List<PointF>();
        private static List<PointF> uniformNodes = new List<PointF>();
        private static List<PointF> chebyshevNodes = new List<PointF>();

        // Коэффициенты сплайна
        private static double[] splineX, splineA, splineB, splineC, splineD;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Form form = new Form
            {
                Text = "1.1-1.2 Интерполяция Лагранжа и Кубические сплайны",
                Width = 1400,
                Height = 800,
                StartPosition = FormStartPosition.CenterScreen,
                BackColor = Color.White
            };

            // === ЛЕВАЯ ПАНЕЛЬ: НАСТРОЙКИ ===
            Panel leftPanel = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(450, 750),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.WhiteSmoke,
                Parent = form
            };

            // Заголовок
            new Label
            {
                Text = "НАСТРОЙКИ ИНТЕРПОЛЯЦИИ",
                Location = new Point(30, 20),
                Size = new Size(390, 35),
                Font = new Font("Arial", 16, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Parent = leftPanel
            };

            // Выбор функции
            int currentYPos = 70;
            new Label
            {
                Text = "ФУНКЦИЯ f(x):",
                Location = new Point(30, currentYPos),
                Size = new Size(150, 25),
                Font = new Font("Arial", 12, FontStyle.Bold),
                Parent = leftPanel
            };

            ComboBox functionCombo = new ComboBox
            {
                Location = new Point(180, currentYPos),
                Size = new Size(240, 30),
                Font = new Font("Arial", 11),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Parent = leftPanel
            };
            functionCombo.Items.AddRange(new string[] {
                "sin(πx) — гладкая функция",
                "|x| — функция с изломом",
                "1/(1+25x²) — функция Рунге",
                "e^(-x²) — функция Гаусса",
                "x⁵ — полиномиальная функция"
            });
            functionCombo.SelectedIndex = 0;

            // Количество узлов
            currentYPos += 50;
            new Label
            {
                Text = "КОЛИЧЕСТВО УЗЛОВ:",
                Location = new Point(30, currentYPos),
                Size = new Size(180, 25),
                Font = new Font("Arial", 12, FontStyle.Bold),
                Parent = leftPanel
            };

            NumericUpDown nodesNumeric = new NumericUpDown
            {
                Location = new Point(220, currentYPos),
                Size = new Size(100, 30),
                Minimum = 3,
                Maximum = 30,
                Value = 8,
                Font = new Font("Arial", 12),
                Parent = leftPanel
            };

            // Тип интерполяции
            currentYPos += 50;
            new Label
            {
                Text = "МЕТОДЫ ИНТЕРПОЛЯЦИИ:",
                Location = new Point(30, currentYPos),
                Size = new Size(200, 25),
                Font = new Font("Arial", 12, FontStyle.Bold),
                Parent = leftPanel
            };

            currentYPos += 30;
            CheckBox uniformCheck = new CheckBox
            {
                Text = "Лагранж (равномерные узлы)",
                Location = new Point(40, currentYPos),
                Size = new Size(250, 30),
                Font = new Font("Arial", 11),
                Checked = true,
                Parent = leftPanel
            };

            currentYPos += 30;
            CheckBox chebyshevCheck = new CheckBox
            {
                Text = "Лагранж (узлы Чебышева)",
                Location = new Point(40, currentYPos),
                Size = new Size(250, 30),
                Font = new Font("Arial", 11),
                Checked = true,
                Parent = leftPanel
            };

            currentYPos += 30;
            CheckBox splineCheck = new CheckBox
            {
                Text = "Кубический сплайн",
                Location = new Point(40, currentYPos),
                Size = new Size(200, 30),
                Font = new Font("Arial", 11),
                Checked = true,
                Parent = leftPanel
            };

            // Шаг построения
            currentYPos += 45;
            new Label
            {
                Text = "ШАГ ПОСТРОЕНИЯ:",
                Location = new Point(30, currentYPos),
                Size = new Size(150, 25),
                Font = new Font("Arial", 12, FontStyle.Bold),
                Parent = leftPanel
            };

            ComboBox stepCombo = new ComboBox
            {
                Location = new Point(190, currentYPos),
                Size = new Size(120, 30),
                Font = new Font("Arial", 11),
                Parent = leftPanel
            };
            stepCombo.Items.AddRange(new string[] { "Крупный (0.05)", "Средний (0.02)", "Мелкий (0.01)" });
            stepCombo.SelectedIndex = 2;

            // Кнопка построения
            currentYPos += 60;
            Button drawButton = new Button
            {
                Text = "▶ ПОСТРОИТЬ ГРАФИКИ",
                Location = new Point(30, currentYPos),
                Size = new Size(390, 50),
                Font = new Font("Arial", 14, FontStyle.Bold),
                BackColor = Color.DodgerBlue,
                ForeColor = Color.White,
                Parent = leftPanel
            };

            // Панель результатов
            currentYPos += 70;
            Panel resultPanel = new Panel
            {
                Location = new Point(20, currentYPos),
                Size = new Size(410, 300),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Parent = leftPanel
            };

            Label resultLabel = new Label
            {
                Location = new Point(15, 15),
                Size = new Size(380, 270),
                Font = new Font("Consolas", 9),
                Parent = resultPanel
            };

            // === ОБРАБОТКА НАЖАТИЯ КНОПКИ ===
            drawButton.Click += (s, e) =>
            {
                try
                {
                    // Получаем параметры
                    string functionName = functionCombo.Text.Split('—')[0].Trim();
                    int n = (int)nodesNumeric.Value;
                    bool showUniform = uniformCheck.Checked;
                    bool showChebyshev = chebyshevCheck.Checked;
                    bool showSpline = splineCheck.Checked;

                    double step = 0.01;
                    switch (stepCombo.SelectedIndex)
                    {
                        case 0: step = 0.05; break;
                        case 1: step = 0.02; break;
                        case 2: step = 0.01; break;
                        default: step = 0.01; break;
                    }

                    // Определяем функцию
                    Func<double, double> f = GetFunction(functionName);

                    // Очищаем списки
                    originalPoints.Clear();
                    uniformLagrangePoints.Clear();
                    chebyshevLagrangePoints.Clear();
                    splinePoints.Clear();
                    uniformNodes.Clear();
                    chebyshevNodes.Clear();

                    // Создаем узлы
                    double[] uniform = CreateUniformNodes(n);
                    double[] chebyshev = CreateChebyshevNodes(n);

                    // Значения функции в узлах
                    double[] uniformValues = new double[uniform.Length];
                    double[] chebyshevValues = new double[chebyshev.Length];

                    for (int i = 0; i < uniform.Length; i++)
                    {
                        uniformValues[i] = f(uniform[i]);
                        chebyshevValues[i] = f(chebyshev[i]);
                        uniformNodes.Add(new PointF((float)uniform[i], (float)uniformValues[i]));
                        chebyshevNodes.Add(new PointF((float)chebyshev[i], (float)chebyshevValues[i]));
                    }

                    // Строим кубический сплайн (используем равномерные узлы)
                    if (showSpline)
                    {
                        CalculateSplineCoefficients(uniform, uniformValues);
                    }

                    // Вычисляем значения
                    double maxErrorUniform = 0, maxErrorChebyshev = 0, maxErrorSpline = 0;
                    double avgErrorUniform = 0, avgErrorChebyshev = 0, avgErrorSpline = 0;
                    int pointCount = 0;

                    for (double x = -1.0; x <= 1.0; x += step)
                    {
                        double yOriginal = f(x);
                        originalPoints.Add(new PointF((float)x, (float)yOriginal));
                        pointCount++;

                        if (showUniform)
                        {
                            double yUniform = LagrangePolynomial(x, uniform, uniformValues);
                            uniformLagrangePoints.Add(new PointF((float)x, (float)yUniform));
                            double error = Math.Abs(yOriginal - yUniform);
                            maxErrorUniform = Math.Max(maxErrorUniform, error);
                            avgErrorUniform += error;
                        }

                        if (showChebyshev)
                        {
                            double yChebyshev = LagrangePolynomial(x, chebyshev, chebyshevValues);
                            chebyshevLagrangePoints.Add(new PointF((float)x, (float)yChebyshev));
                            double error = Math.Abs(yOriginal - yChebyshev);
                            maxErrorChebyshev = Math.Max(maxErrorChebyshev, error);
                            avgErrorChebyshev += error;
                        }

                        if (showSpline)
                        {
                            double ySpline = EvaluateSpline(x);
                            splinePoints.Add(new PointF((float)x, (float)ySpline));
                            double error = Math.Abs(yOriginal - ySpline);
                            maxErrorSpline = Math.Max(maxErrorSpline, error);
                            avgErrorSpline += error;
                        }
                    }

                    // Средние ошибки
                    if (pointCount > 0)
                    {
                        if (showUniform) avgErrorUniform /= pointCount;
                        if (showChebyshev) avgErrorChebyshev /= pointCount;
                        if (showSpline) avgErrorSpline /= pointCount;
                    }

                    // Обновляем результаты
                    resultLabel.Text = $"ФУНКЦИЯ: {functionName}\n";
                    resultLabel.Text += $"УЗЛОВ: {n}   ТОЧЕК: {pointCount}\n";
                    resultLabel.Text += new string('═', 45) + "\n\n";

                    if (showUniform)
                    {
                        resultLabel.Text += $"ЛАГРАНЖ (РАВНОМЕРНО):\n";
                        resultLabel.Text += $"  Макс. ошибка: {maxErrorUniform:E4}\n";
                        resultLabel.Text += $"  Сред. ошибка: {avgErrorUniform:E4}\n\n";
                    }

                    if (showChebyshev)
                    {
                        resultLabel.Text += $"ЛАГРАНЖ (ЧЕБЫШЕВ):\n";
                        resultLabel.Text += $"  Макс. ошибка: {maxErrorChebyshev:E4}\n";
                        resultLabel.Text += $"  Сред. ошибка: {avgErrorChebyshev:E4}\n\n";
                    }

                    if (showSpline)
                    {
                        resultLabel.Text += $"КУБИЧЕСКИЙ СПЛАЙН:\n";
                        resultLabel.Text += $"  Макс. ошибка: {maxErrorSpline:E4}\n";
                        resultLabel.Text += $"  Сред. ошибка: {avgErrorSpline:E4}\n\n";
                    }

                    resultLabel.Text += "ЛУЧШИЙ МЕТОД: ";
                    Dictionary<string, double> errors = new Dictionary<string, double>();
                    if (showUniform) errors["Равномерный"] = maxErrorUniform;
                    if (showChebyshev) errors["Чебышев"] = maxErrorChebyshev;
                    if (showSpline) errors["Сплайн"] = maxErrorSpline;

                    if (errors.Count > 0)
                    {
                        string bestMethod = "";
                        double minError = double.MaxValue;
                        foreach (var kvp in errors)
                        {
                            if (kvp.Value < minError)
                            {
                                minError = kvp.Value;
                                bestMethod = kvp.Key;
                            }
                        }
                        resultLabel.Text += bestMethod;
                    }

                    // Обновляем график
                    form.Invalidate();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            // === ОТРИСОВКА ГРАФИКА ===
            form.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Область графика
                int graphX = 490;
                int graphY = 40;
                int graphWidth = 870;
                int graphHeight = 700;

                // Фон
                g.FillRectangle(Brushes.White, graphX - 10, graphY - 10,
                    graphWidth + 20, graphHeight + 20);
                g.DrawRectangle(Pens.Black, graphX, graphY, graphWidth, graphHeight);

                // Заголовок
                g.DrawString("ИНТЕРПОЛЯЦИЯ: ЛАГРАНЖ vs КУБИЧЕСКИЕ СПЛАЙНЫ",
                    new Font("Arial", 16, FontStyle.Bold),
                    Brushes.Black, graphX + 200, graphY - 35);

                // Оси координат
                int centerX = graphX + graphWidth / 2;
                int centerY = graphY + graphHeight / 2;

                // Ось X
                g.DrawLine(Pens.Black, graphX, centerY, graphX + graphWidth, centerY);
                for (int i = -1; i <= 1; i++)
                {
                    int xPos = graphX + graphWidth / 2 + (int)(i * (graphWidth / 2.0));
                    g.DrawLine(Pens.Gray, xPos, centerY - 5, xPos, centerY + 5);
                    g.DrawString(i.ToString(), new Font("Arial", 10),
                        Brushes.Black, xPos - 5, centerY + 10);
                }
                g.DrawString("x", new Font("Arial", 12), Brushes.Black,
                    graphX + graphWidth - 10, centerY + 20);

                // Ось Y
                g.DrawLine(Pens.Black, centerX, graphY, centerX, graphY + graphHeight);
                for (int i = -1; i <= 1; i++)
                {
                    int yPosAxis = centerY - (int)(i * (graphHeight / 2.0));
                    g.DrawLine(Pens.Gray, centerX - 5, yPosAxis, centerX + 5, yPosAxis);
                    g.DrawString(i.ToString(), new Font("Arial", 10),
                        Brushes.Black, centerX - 25, yPosAxis - 8);
                }
                g.DrawString("y", new Font("Arial", 12), Brushes.Black,
                    centerX - 20, graphY);

                // Функция преобразования координат
                float TransformX(double x) => centerX + (float)(x * graphWidth / 2.0);
                float TransformY(double y) => centerY - (float)(y * graphHeight / 2.0);

                // Рисуем оригинальную функцию
                if (originalPoints.Count > 1)
                {
                    for (int i = 1; i < originalPoints.Count; i++)
                    {
                        PointF p1 = new PointF(
                            TransformX(originalPoints[i - 1].X),
                            TransformY(originalPoints[i - 1].Y));
                        PointF p2 = new PointF(
                            TransformX(originalPoints[i].X),
                            TransformY(originalPoints[i].Y));
                        g.DrawLine(new Pen(Color.Blue, 3), p1, p2);
                    }
                }

                // Рисуем полином Лагранжа с равноотстоящими узлами
                if (uniformLagrangePoints.Count > 1)
                {
                    for (int i = 1; i < uniformLagrangePoints.Count; i++)
                    {
                        PointF p1 = new PointF(
                            TransformX(uniformLagrangePoints[i - 1].X),
                            TransformY(uniformLagrangePoints[i - 1].Y));
                        PointF p2 = new PointF(
                            TransformX(uniformLagrangePoints[i].X),
                            TransformY(uniformLagrangePoints[i].Y));
                        g.DrawLine(new Pen(Color.Red, 1), p1, p2);
                    }
                }

                // Рисуем полином Лагранжа с узлами Чебышева
                if (chebyshevLagrangePoints.Count > 1)
                {
                    for (int i = 1; i < chebyshevLagrangePoints.Count; i++)
                    {
                        PointF p1 = new PointF(
                            TransformX(chebyshevLagrangePoints[i - 1].X),
                            TransformY(chebyshevLagrangePoints[i - 1].Y));
                        PointF p2 = new PointF(
                            TransformX(chebyshevLagrangePoints[i].X),
                            TransformY(chebyshevLagrangePoints[i].Y));
                        g.DrawLine(new Pen(Color.Green, 1), p1, p2);
                    }
                }

                // Рисуем кубический сплайн
                if (splinePoints.Count > 1)
                {
                    for (int i = 1; i < splinePoints.Count; i++)
                    {
                        PointF p1 = new PointF(
                            TransformX(splinePoints[i - 1].X),
                            TransformY(splinePoints[i - 1].Y));
                        PointF p2 = new PointF(
                            TransformX(splinePoints[i].X),
                            TransformY(splinePoints[i].Y));
                        g.DrawLine(new Pen(Color.Purple, 2), p1, p2);
                    }
                }

                // Рисуем узлы интерполяции
                foreach (var node in uniformNodes)
                {
                    float x = TransformX(node.X);
                    float y = TransformY(node.Y);
                    g.FillEllipse(Brushes.Red, x - 4, y - 4, 8, 8);
                }

                foreach (var node in chebyshevNodes)
                {
                    float x = TransformX(node.X);
                    float y = TransformY(node.Y);
                    g.FillEllipse(Brushes.Green, x - 4, y - 4, 8, 8);
                }

                // Легенда
                int legendX = graphX + 20;
                int legendY = graphY + 20;

                g.FillRectangle(Brushes.WhiteSmoke, legendX, legendY, 200, 160);
                g.DrawRectangle(Pens.Gray, legendX, legendY, 200, 160);

                g.DrawString("Легенда:", new Font("Arial", 11, FontStyle.Bold),
                    Brushes.Black, legendX + 10, legendY + 10);

                // Исходная функция
                g.DrawLine(new Pen(Color.Blue, 3), legendX + 10, legendY + 35,
                    legendX + 40, legendY + 35);
                g.DrawString("f(x)", new Font("Arial", 10),
                    Brushes.Black, legendX + 50, legendY + 31);

                // Равноотстоящие
                if (uniformCheck.Checked)
                {
                    g.DrawLine(new Pen(Color.Red, 1), legendX + 10, legendY + 55,
                        legendX + 40, legendY + 55);
                    g.DrawString("Лагранж (равномер)", new Font("Arial", 10),
                        Brushes.Black, legendX + 50, legendY + 51);
                }

                // Чебышева
                if (chebyshevCheck.Checked)
                {
                    g.DrawLine(new Pen(Color.Green, 1), legendX + 10, legendY + 75,
                        legendX + 40, legendY + 75);
                    g.DrawString("Лагранж (Чебышев)", new Font("Arial", 10),
                        Brushes.Black, legendX + 50, legendY + 71);
                }

                // Сплайн
                if (splineCheck.Checked)
                {
                    g.DrawLine(new Pen(Color.Purple, 2), legendX + 10, legendY + 95,
                        legendX + 40, legendY + 95);
                    g.DrawString("Кубический сплайн", new Font("Arial", 10),
                        Brushes.Black, legendX + 50, legendY + 91);
                }

                // Узлы
                g.FillEllipse(Brushes.Red, legendX + 10, legendY + 115, 8, 8);
                g.DrawString("Узлы (равномерные)", new Font("Arial", 10),
                    Brushes.Black, legendX + 25, legendY + 113);

                g.FillEllipse(Brushes.Green, legendX + 10, legendY + 130, 8, 8);
                g.DrawString("Узлы (Чебышева)", new Font("Arial", 10),
                    Brushes.Black, legendX + 25, legendY + 128);
            };

            Application.Run(form);
        }

        // === МЕТОДЫ ИНТЕРПОЛЯЦИИ ЛАГРАНЖА ===
        private static double[] CreateUniformNodes(int n)
        {
            double h = 2.0 / n;
            double[] nodes = new double[n + 1];
            for (int i = 0; i <= n; i++)
                nodes[i] = -1.0 + i * h;
            return nodes;
        }

        private static double[] CreateChebyshevNodes(int n)
        {
            double[] nodes = new double[n + 1];
            for (int i = 0; i <= n; i++)
                nodes[i] = Math.Cos(Math.PI * (2 * i + 1) / (2 * (n + 1)));
            return nodes;
        }

        private static double Lagrange(double x, double[] nodes, int i)
        {
            double result = 1.0;
            for (int j = 0; j < nodes.Length; j++)
                if (j != i)
                    result *= (x - nodes[j]) / (nodes[i] - nodes[j]);
            return result;
        }

        private static double LagrangePolynomial(double x, double[] nodes, double[] values)
        {
            double result = 0.0;
            for (int i = 0; i < nodes.Length; i++)
                result += values[i] * Lagrange(x, nodes, i);
            return result;
        }

        // === МЕТОДЫ КУБИЧЕСКОГО СПЛАЙНА (от одногруппника) ===
        private static void CalculateSplineCoefficients(double[] xNodes, double[] yNodes)
        {
            int n = xNodes.Length;

            splineX = new double[n];
            splineA = new double[n];
            splineB = new double[n];
            splineC = new double[n];
            splineD = new double[n];

            // Копируем узлы и значения
            for (int i = 0; i < n; i++)
            {
                splineX[i] = xNodes[i];
                splineA[i] = yNodes[i];
            }

            double[] h = new double[n - 1];
            double[] alpha = new double[n];

            for (int i = 0; i < n - 1; i++)
            {
                h[i] = splineX[i + 1] - splineX[i];
            }

            for (int i = 1; i < n - 1; i++)
            {
                double term1 = (splineA[i + 1] - splineA[i]) / h[i];
                double term2 = (splineA[i] - splineA[i - 1]) / h[i - 1];
                alpha[i] = 3.0 * (term1 - term2);
            }

            double[] l = new double[n];
            double[] mu = new double[n];
            double[] z = new double[n];

            l[0] = 1.0;
            mu[0] = 0.0;
            z[0] = 0.0;

            for (int i = 1; i < n - 1; i++)
            {
                l[i] = 2.0 * (splineX[i + 1] - splineX[i - 1]) - h[i - 1] * mu[i - 1];
                mu[i] = h[i] / l[i];
                z[i] = (alpha[i] - h[i - 1] * z[i - 1]) / l[i];
            }

            l[n - 1] = 1.0;
            z[n - 1] = 0.0;
            splineC[n - 1] = 0.0;

            for (int j = n - 2; j >= 0; j--)
            {
                splineC[j] = z[j] - mu[j] * splineC[j + 1];
                splineB[j] = (splineA[j + 1] - splineA[j]) / h[j]
                             - h[j] * (2.0 * splineC[j] + splineC[j + 1]) / 3.0;
                splineD[j] = (splineC[j + 1] - splineC[j]) / (3.0 * h[j]);
            }
        }

        // Значение кубического сплайна в точке x
        private static double EvaluateSpline(double x)
        {
            if (splineX == null || splineX.Length == 0)
                return 0;

            int n = splineX.Length;

            if (x <= splineX[0])
                return splineA[0];

            if (x >= splineX[n - 1])
            {
                int jLast = n - 2;
                double dxLast = x - splineX[jLast];
                return splineA[jLast]
                       + splineB[jLast] * dxLast
                       + splineC[jLast] * dxLast * dxLast
                       + splineD[jLast] * dxLast * dxLast * dxLast;
            }

            int j = 0;
            for (int i = 0; i < n - 1; i++)
            {
                if (x >= splineX[i] && x <= splineX[i + 1])
                {
                    j = i;
                    break;
                }
            }

            double dx = x - splineX[j];
            double result = splineA[j]
                            + splineB[j] * dx
                            + splineC[j] * dx * dx
                            + splineD[j] * dx * dx * dx;

            return result;
        }

        // === ВЫБОР ФУНКЦИИ ===
        private static Func<double, double> GetFunction(string name)
        {
            string funcName = name.Split('—')[0].Trim();

            switch (funcName)
            {
                case "sin(πx)":
                    return x => Math.Sin(Math.PI * x);
                case "|x|":
                    return x => Math.Abs(x);
                case "1/(1+25x²)":
                    return x => 1.0 / (1 + 25 * x * x);
                case "e^(-x²)":
                    return x => Math.Exp(-x * x);
                case "x⁵":
                    return x => x * x * x * x * x;
                default:
                    return x => Math.Sin(Math.PI * x);
            }
        }
    }
}
