using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace LagrangeInterpolationGUI
{
    public class Program
    {
        private static List<PointF> originalPoints = new List<PointF>();
        private static List<PointF> lagrangePoints = new List<PointF>();
        private static List<PointF> chebyshevPoints = new List<PointF>();
        private static List<PointF> uniformNodes = new List<PointF>();
        private static List<PointF> chebyshevNodes = new List<PointF>();

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Form form = new Form
            {
                Text = "1.1 Интерполяция полиномом Лагранжа",
                Width = 1200,
                Height = 700,
                StartPosition = FormStartPosition.CenterScreen,
                BackColor = Color.White
            };

            // ВЫБОР ФУНКЦИИ
            Label functionLabel = new Label
            {
                Text = "Функция f(x):",
                Location = new Point(40, 40),
                Size = new Size(100, 25),
                Font = new Font("Arial", 11),
                Parent = form
            };

            ComboBox functionCombo = new ComboBox
            {
                Location = new Point(150, 40),
                Size = new Size(200, 25),
                Font = new Font("Arial", 11),
                Parent = form
            };
            functionCombo.Items.AddRange(new string[] { "sin(πx)", "|x|", "1/(1+25x²)", "e^(-x²)", "cos(πx)" });
            functionCombo.SelectedIndex = 0;

            // КОЛИЧЕСТВО УЗЛОВ
            Label nodesLabel = new Label
            {
                Text = "Количество узлов (n):",
                Location = new Point(40, 80),
                Size = new Size(150, 25),
                Font = new Font("Arial", 11),
                Parent = form
            };

            TextBox nodesField = new TextBox
            {
                Text = "5",
                Location = new Point(200, 80),
                Size = new Size(60, 25),
                Font = new Font("Arial", 11),
                TextAlign = HorizontalAlignment.Center,
                Parent = form
            };

            // ВЫБОР ТИПА УЗЛОВ
            CheckBox uniformCheck = new CheckBox
            {
                Text = "Равноотстоящие узлы",
                Location = new Point(40, 120),
                Size = new Size(180, 25),
                Font = new Font("Arial", 11),
                Checked = true,
                Parent = form
            };

            CheckBox chebyshevCheck = new CheckBox
            {
                Text = "Узлы Чебышева",
                Location = new Point(230, 120),
                Size = new Size(150, 25),
                Font = new Font("Arial", 11),
                Checked = true,
                Parent = form
            };

            // КНОПКА ПОСТРОЕНИЯ
            Button drawButton = new Button
            {
                Text = "Построить графики",
                Location = new Point(40, 160),
                Size = new Size(180, 40),
                Font = new Font("Arial", 12, FontStyle.Bold),
                BackColor = Color.LightSkyBlue,
                Parent = form
            };

            // ОКНО ВЫВОДА РЕЗУЛЬТАТОВ
            Label resultLabel = new Label
            {
                Location = new Point(40, 220),
                Size = new Size(350, 200),
                Font = new Font("Consolas", 10),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Parent = form
            };

            // ОБРАБОТКА НАЖАТИЯ КНОПКИ
            drawButton.Click += (s, e) =>
            {
                try
                {
                    // Получаем параметры
                    string functionName = functionCombo.Text;
                    int n = int.Parse(nodesField.Text);
                    bool showUniform = uniformCheck.Checked;
                    bool showChebyshev = chebyshevCheck.Checked;

                    // Определяем функцию
                    Func<double, double> f = GetFunction(functionName);

                    // Очищаем списки точек
                    originalPoints.Clear();
                    lagrangePoints.Clear();
                    chebyshevPoints.Clear();
                    uniformNodes.Clear();
                    chebyshevNodes.Clear();

                    // Генерируем точки для графиков
                    for (double x = -1.0; x <= 1.0; x += 0.01)
                    {
                        originalPoints.Add(new PointF((float)x, (float)f(x)));
                    }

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

                    // Строим полиномы Лагранжа
                    for (double x = -1.0; x <= 1.0; x += 0.01)
                    {
                        if (showUniform)
                        {
                            double y = LagrangePolynomial(x, uniform, uniformValues);
                            lagrangePoints.Add(new PointF((float)x, (float)y));
                        }
                        if (showChebyshev)
                        {
                            double y = LagrangePolynomial(x, chebyshev, chebyshevValues);
                            chebyshevPoints.Add(new PointF((float)x, (float)y));
                        }
                    }

                    // Вычисляем максимальные ошибки
                    double maxErrorUniform = 0;
                    double maxErrorChebyshev = 0;

                    for (double x = -1.0; x <= 1.0; x += 0.01)
                    {
                        double original = f(x);
                        if (showUniform)
                        {
                            double approx = LagrangePolynomial(x, uniform, uniformValues);
                            maxErrorUniform = Math.Max(maxErrorUniform, Math.Abs(original - approx));
                        }
                        if (showChebyshev)
                        {
                            double approx = LagrangePolynomial(x, chebyshev, chebyshevValues);
                            maxErrorChebyshev = Math.Max(maxErrorChebyshev, Math.Abs(original - approx));
                        }
                    }

                    // Обновляем текст результатов
                    resultLabel.Text = $"Функция: {functionName}\n";
                    resultLabel.Text += $"Количество узлов: {n}\n";
                    resultLabel.Text += $"Равноотстоящие узлы: {(showUniform ? "ДА" : "НЕТ")}\n";
                    resultLabel.Text += $"Узлы Чебышева: {(showChebyshev ? "ДА" : "НЕТ")}\n\n";

                    if (showUniform)
                        resultLabel.Text += $"Макс. ошибка (равномерные): {maxErrorUniform:E4}\n";
                    if (showChebyshev)
                        resultLabel.Text += $"Макс. ошибка (Чебышев): {maxErrorChebyshev:E4}\n\n";

                    resultLabel.Text += $"Узлы интерполяции:\n";
                    for (int i = 0; i < Math.Min(5, uniform.Length); i++)
                    {
                        resultLabel.Text += $"x{i + 1}: {uniform[i]:F3} → f={uniformValues[i]:F3}\n";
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

            // ОТРИСОВКА ГРАФИКА
            form.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Область графика
                int graphX = 420;
                int graphY = 40;
                int graphWidth = 720;
                int graphHeight = 600;

                // Очищаем область
                g.FillRectangle(Brushes.White, graphX - 10, graphY - 10,
                    graphWidth + 20, graphHeight + 20);
                g.DrawRectangle(Pens.Black, graphX, graphY, graphWidth, graphHeight);

                // Заголовок
                g.DrawString("Интерполяция полиномом Лагранжа",
                    new Font("Arial", 16, FontStyle.Bold),
                    Brushes.Black, graphX + 200, graphY - 30);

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
                    int yPos = centerY - (int)(i * (graphHeight / 2.0));
                    g.DrawLine(Pens.Gray, centerX - 5, yPos, centerX + 5, yPos);
                    g.DrawString(i.ToString(), new Font("Arial", 10),
                        Brushes.Black, centerX - 25, yPos - 8);
                }
                g.DrawString("y", new Font("Arial", 12), Brushes.Black,
                    centerX - 20, graphY);

                // Функция преобразования координат
                float TransformX(double x) => centerX + (float)(x * graphWidth / 2.0);
                float TransformY(double y) => centerY - (float)(y * graphHeight / 2.0);

                // Рисуем оригинальную функцию (синяя линия)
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
                        g.DrawLine(new Pen(Color.Blue, 2), p1, p2);
                    }
                }

                // Рисуем полином Лагранжа с равноотстоящими узлами (красная линия)
                if (lagrangePoints.Count > 1)
                {
                    for (int i = 1; i < lagrangePoints.Count; i++)
                    {
                        PointF p1 = new PointF(
                            TransformX(lagrangePoints[i - 1].X),
                            TransformY(lagrangePoints[i - 1].Y));
                        PointF p2 = new PointF(
                            TransformX(lagrangePoints[i].X),
                            TransformY(lagrangePoints[i].Y));
                        g.DrawLine(new Pen(Color.Red, 2), p1, p2);
                    }
                }

                // Рисуем полином Лагранжа с узлами Чебышева (зеленая линия)
                if (chebyshevPoints.Count > 1)
                {
                    for (int i = 1; i < chebyshevPoints.Count; i++)
                    {
                        PointF p1 = new PointF(
                            TransformX(chebyshevPoints[i - 1].X),
                            TransformY(chebyshevPoints[i - 1].Y));
                        PointF p2 = new PointF(
                            TransformX(chebyshevPoints[i].X),
                            TransformY(chebyshevPoints[i].Y));
                        g.DrawLine(new Pen(Color.Green, 2), p1, p2);
                    }
                }

                // Рисуем узлы интерполяции
                foreach (var node in uniformNodes)
                {
                    float x = TransformX(node.X);
                    float y = TransformY(node.Y);
                    g.FillEllipse(Brushes.Red, x - 5, y - 5, 10, 10);
                }

                foreach (var node in chebyshevNodes)
                {
                    float x = TransformX(node.X);
                    float y = TransformY(node.Y);
                    g.FillEllipse(Brushes.Green, x - 5, y - 5, 10, 10);
                }

                // Легенда
                int legendX = graphX + 20;
                int legendY = graphY + 20;

                g.FillRectangle(Brushes.WhiteSmoke, legendX, legendY, 200, 140);
                g.DrawRectangle(Pens.Gray, legendX, legendY, 200, 140);

                g.DrawString("Легенда:", new Font("Arial", 11, FontStyle.Bold),
                    Brushes.Black, legendX + 10, legendY + 10);

                g.DrawLine(new Pen(Color.Blue, 2), legendX + 10, legendY + 40,
                    legendX + 60, legendY + 40);
                g.DrawString("Исходная функция", new Font("Arial", 10),
                    Brushes.Black, legendX + 70, legendY + 35);

                g.DrawLine(new Pen(Color.Red, 2), legendX + 10, legendY + 65,
                    legendX + 60, legendY + 65);
                g.DrawString("Полином (равномерно)", new Font("Arial", 10),
                    Brushes.Black, legendX + 70, legendY + 60);

                g.DrawLine(new Pen(Color.Green, 2), legendX + 10, legendY + 90,
                    legendX + 60, legendY + 90);
                g.DrawString("Полином (Чебышев)", new Font("Arial", 10),
                    Brushes.Black, legendX + 70, legendY + 85);

                g.FillEllipse(Brushes.Red, legendX + 10, legendY + 110, 10, 10);
                g.DrawString("Узлы (равномерные)", new Font("Arial", 10),
                    Brushes.Black, legendX + 25, legendY + 108);

                g.FillEllipse(Brushes.Green, legendX + 10, legendY + 125, 10, 10);
                g.DrawString("Узлы (Чебышева)", new Font("Arial", 10),
                    Brushes.Black, legendX + 25, legendY + 123);
            };

            Application.Run(form);
        }

        // ФУНКЦИИ ИНТЕРПОЛЯЦИИ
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

        // ВЫБОР ФУНКЦИИ (версия для старых C#)
        private static Func<double, double> GetFunction(string name)
        {
            switch (name)
            {
                case "sin(πx)":
                    return x => Math.Sin(Math.PI * x);
                case "|x|":
                    return x => Math.Abs(x);
                case "1/(1+25x²)":
                    return x => 1.0 / (1 + 25 * x * x);
                case "e^(-x²)":
                    return x => Math.Exp(-x * x);
                case "cos(πx)":
                    return x => Math.Cos(Math.PI * x);
                default:
                    return x => Math.Sin(Math.PI * x);
            }
        }
    }
}