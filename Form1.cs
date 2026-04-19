namespace _30EjeciciosConWIndowsForm
{
    public class Form1 : Form
    {
        private TabControl tabControl;

        public Form1()
        {
            this.Text = "Ejercicios C# - Windows Forms | Josue Miguel Custodio Reyes, 2025-0042";
            this.Size = new Size(720, 580);
            this.MinimumSize = new Size(700, 540);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9f);

            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;
            tabControl.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);

            tabControl.TabPages.Add(CreateTab01());
            tabControl.TabPages.Add(CreateTab02());
            tabControl.TabPages.Add(CreateTab03());
            tabControl.TabPages.Add(CreateTab04());
            tabControl.TabPages.Add(CreateTab05());
            tabControl.TabPages.Add(CreateTab06());
            tabControl.TabPages.Add(CreateTab07());
            tabControl.TabPages.Add(CreateTab08());
            tabControl.TabPages.Add(CreateTab09());
            tabControl.TabPages.Add(CreateTab10());
            tabControl.TabPages.Add(CreateTab11());
            tabControl.TabPages.Add(CreateTab12());
            tabControl.TabPages.Add(CreateTab13());
            tabControl.TabPages.Add(CreateTab14());
            tabControl.TabPages.Add(CreateTab15());
            tabControl.TabPages.Add(CreateTab18());
            tabControl.TabPages.Add(CreateTab19());
            tabControl.TabPages.Add(CreateTab21());
            tabControl.TabPages.Add(CreateTab22());
            tabControl.TabPages.Add(CreateTab23());
            tabControl.TabPages.Add(CreateTab24());
            tabControl.TabPages.Add(CreateTab25());
            tabControl.TabPages.Add(CreateTab26());
            tabControl.TabPages.Add(CreateTab28());
            tabControl.TabPages.Add(CreateTab29());
            tabControl.TabPages.Add(CreateTab30());

            this.Controls.Add(tabControl);
        }

        private Label MkLabel(string text, int x, int y, int w = 165, int h = 22)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                Width = w,
                Height = h,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9f)
            };
        }

        private TextBox MkText(int x, int y, int w = 160)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Width = w,
                Font = new Font("Segoe UI", 9f)
            };
        }

        private TextBox MkMultiText(int x, int y, int w = 660, int h = 200)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Width = w,
                Height = h,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                BackColor = Color.White,
                Font = new Font("Consolas", 9f)
            };
        }

        private Button MkBtn(string text, int x, int y, EventHandler handler, int w = 110)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Width = w,
                Height = 28,
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            if (handler != null) btn.Click += handler;
            return btn;
        }

        private Button MkBtnReset(int x, int y, EventHandler handler)
        {
            var btn = new Button
            {
                Text = "Limpiar",
                Location = new Point(x, y),
                Width = 85,
                Height = 28,
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            if (handler != null) btn.Click += handler;
            return btn;
        }

        private Label MkResult(int x, int y, int w = 640)
        {
            return new Label
            {
                Text = "",
                Location = new Point(x, y),
                Width = w,
                Height = 30,
                AutoSize = false,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };
        }

        private Label MkDesc(string text, int w = 665)
        {
            return new Label
            {
                Text = text,
                Location = new Point(10, 10),
                Width = w,
                Height = 50,
                AutoSize = false,
                ForeColor = Color.DarkSlateGray,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                BackColor = Color.LightYellow,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(5, 4, 5, 4)
            };
        }

        private void SetResult(Label lbl, string msg, bool ok = true)
        {
            lbl.Text = msg;
            lbl.ForeColor = ok ? Color.DarkBlue : Color.DarkRed;
        }

        // ======================================================
        //  EJERCICIO 01 - SALARIO CON HORAS EXTRAS
        // ======================================================
        private TabPage CreateTab01()
        {
            var tab = new TabPage("01 - Salario");
            var desc = MkDesc("A un trabajador le pagan segun sus horas y tarifa. Si trabaja mas de 40 horas, la tarifa se incrementa un 50% para las horas extras. Calcular el salario.");

            var lblH = MkLabel("Horas trabajadas:", 20, 70);
            var txtH = MkText(195, 70);

            var lblT = MkLabel("Tarifa por hora:", 20, 102);
            var txtT = MkText(195, 102);

            var lblR = MkResult(20, 175);

            var btnCalc = MkBtn("Calcular", 20, 140, (s, e) =>
            {
                if (double.TryParse(txtH.Text, out double h) && double.TryParse(txtT.Text, out double t))
                {
                    if (h < 0) { SetResult(lblR, "ERROR: Las horas trabajadas no pueden ser negativas", false); return; }
                    double salario;
                    if (h <= 40)
                        salario = h * t;
                    else
                        salario = (h - 40) * (t * 1.5) + 40 * t;
                    SetResult(lblR, $"El salario es: {salario:F2}");
                }
                else SetResult(lblR, "ERROR: Ingrese valores numericos validos", false);
            });

            var btnReset = MkBtnReset(140, 140, (s, e) => { txtH.Text = ""; txtT.Text = ""; lblR.Text = ""; });

            tab.Controls.AddRange(new Control[] { desc, lblH, txtH, lblT, txtT, btnCalc, btnReset, lblR });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 02 - DESCUENTO DE SUELDO
        // ======================================================
        private TabPage CreateTab02()
        {
            var tab = new TabPage("02 - Descuento Sueldo");
            var desc = MkDesc("Descuento del 10% si sueldo <= 1000; 5% adicional de 1000 a 2000; 3% adicional por encima de 2000. Calcular descuento y sueldo neto.");

            var lblS = MkLabel("Sueldo:", 20, 70);
            var txtS = MkText(195, 70);

            var lblR = MkResult(20, 175);
            lblR.Height = 50;

            var btnCalc = MkBtn("Calcular", 20, 140, (s, e) =>
            {
                if (double.TryParse(txtS.Text, out double sueldo))
                {
                    if (sueldo < 0) { SetResult(lblR, "ERROR: El sueldo no puede ser negativo", false); return; }
                    double descuento;
                    if (sueldo <= 1000)
                        descuento = sueldo * 0.1;
                    else if (sueldo <= 2000)
                        descuento = (sueldo - 1000) * 0.05 + 1000 * 0.1;
                    else
                        descuento = (sueldo - 2000) * 0.03 + 1000 * 0.05 + 1000 * 0.10;
                    double neto = sueldo - descuento;
                    SetResult(lblR, $"Descuento: {descuento:F2}   |   Sueldo neto: {neto:F2}");
                }
                else SetResult(lblR, "ERROR: Ingrese un valor numerico valido", false);
            });

            var btnReset = MkBtnReset(140, 140, (s, e) => { txtS.Text = ""; lblR.Text = ""; });

            tab.Controls.AddRange(new Control[] { desc, lblS, txtS, btnCalc, btnReset, lblR });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 03 - DESCUENTO POR MONTO
        // ======================================================
        private TabPage CreateTab03()
        {
            var tab = new TabPage("03 - Descuento Monto");
            var desc = MkDesc("Dado un monto calcular el descuento: si monto > 100 el descuento es 10%; si monto <= 100 el descuento es 20%.");

            var lblM = MkLabel("Monto:", 20, 70);
            var txtM = MkText(195, 70);

            var lblR = MkResult(20, 175);

            var btnCalc = MkBtn("Calcular", 20, 140, (s, e) =>
            {
                if (double.TryParse(txtM.Text, out double monto))
                {
                    if (monto <= 0) { SetResult(lblR, "ERROR: El monto no puede ser negativo o cero", false); return; }
                    double desc2 = monto > 100 ? monto * 0.1 : monto * 0.2;
                    SetResult(lblR, $"El monto {monto} tiene un descuento de: {desc2:F2}");
                }
                else SetResult(lblR, "ERROR: Ingrese un valor numerico valido", false);
            });

            var btnReset = MkBtnReset(140, 140, (s, e) => { txtM.Text = ""; lblR.Text = ""; });

            tab.Controls.AddRange(new Control[] { desc, lblM, txtM, btnCalc, btnReset, lblR });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 04 - CONVERSION DE SEGUNDOS
        // ======================================================
        private TabPage CreateTab04()
        {
            var tab = new TabPage("04 - Segundos");
            var desc = MkDesc("Dado un tiempo en segundos, calcular los segundos restantes que le correspondan para convertirse exactamente en minutos.");

            var lblS = MkLabel("Tiempo en segundos:", 20, 70);
            var txtS = MkText(195, 70);

            var lblR = MkResult(20, 175);

            var btnCalc = MkBtn("Calcular", 20, 140, (s, e) =>
            {
                if (int.TryParse(txtS.Text, out int seg))
                {
                    if (seg <= 0) { SetResult(lblR, "ERROR: La cantidad de segundos debe ser positiva", false); return; }
                    if (seg < 60)
                        SetResult(lblR, $"Le faltan {60 - seg} segundos para convertirse en minuto");
                    else
                    {
                        int min = (seg - (seg % 60)) / 60;
                        int rest = seg % 60;
                        if (rest == 0)
                            SetResult(lblR, $"Equivale exactamente a {min} minutos (0 segundos restantes)");
                        else
                            SetResult(lblR, $"Equivale a {min} minutos y le faltan {60 - rest} segundos para el proximo minuto");
                    }
                }
                else SetResult(lblR, "ERROR: Ingrese un numero entero valido", false);
            });

            var btnReset = MkBtnReset(140, 140, (s, e) => { txtS.Text = ""; lblR.Text = ""; });

            tab.Controls.AddRange(new Control[] { desc, lblS, txtS, btnCalc, btnReset, lblR });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 05 - MINUTOS A DIAS/HORAS/MINUTOS
        // ======================================================
        private TabPage CreateTab05()
        {
            var tab = new TabPage("05 - Minutos");
            var desc = MkDesc("Dado un tiempo en minutos, calcular los dias, horas y minutos que le corresponden.");

            var lblT = MkLabel("Tiempo en minutos:", 20, 70);
            var txtT = MkText(195, 70);

            var lblR = MkResult(20, 175);

            var btnCalc = MkBtn("Calcular", 20, 140, (s, e) =>
            {
                if (int.TryParse(txtT.Text, out int tiempo))
                {
                    if (tiempo < 0) { SetResult(lblR, "ERROR: El tiempo no puede ser negativo", false); return; }
                    int dias = tiempo / 1440;
                    int x = tiempo % 1440;
                    int horas = x / 60;
                    int min = x % 60;
                    SetResult(lblR, $"Equivale a {dias} dias con {horas} horas y {min} minutos");
                }
                else SetResult(lblR, "ERROR: Ingrese un numero entero valido", false);
            });

            var btnReset = MkBtnReset(140, 140, (s, e) => { txtT.Text = ""; lblR.Text = ""; });

            tab.Controls.AddRange(new Control[] { desc, lblT, txtT, btnCalc, btnReset, lblR });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 06 - SUMA DE N NUMEROS NATURALES
        // ======================================================
        private TabPage CreateTab06()
        {
            var tab = new TabPage("06 - Suma Naturales");
            var desc = MkDesc("Calcular mediante un algoritmo repetitivo la suma de los N primeros numeros naturales.");

            var lblN = MkLabel("Ingrese N:", 20, 70);
            var txtN = MkText(195, 70);

            var txResult = MkMultiText(10, 140, 665, 330);

            var btnCalc = MkBtn("Calcular", 20, 103, (s, e) =>
            {
                if (int.TryParse(txtN.Text, out int n) && n > 0)
                {
                    int suma = 0;
                    txResult.Clear();
                    for (int x = 1; x <= n; x++)
                    {
                        suma += x;
                        txResult.AppendText($"n{x}: {x}{Environment.NewLine}");
                    }
                    txResult.AppendText($"{Environment.NewLine}La suma de la serie es: {suma}");
                }
                else txResult.Text = "ERROR: Ingrese un numero entero positivo";
            });

            var btnReset = MkBtnReset(140, 103, (s, e) => { txtN.Text = ""; txResult.Clear(); });

            tab.Controls.AddRange(new Control[] { desc, lblN, txtN, btnCalc, btnReset, txResult });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 07 - SUMA DE SALARIOS DE TRABAJADORES
        // ======================================================
        private TabPage CreateTab07()
        {
            var tab = new TabPage("07 - Suma Salarios");
            var desc = MkDesc("Modificar el ejercicio 1 para obtener la suma de los salarios de todos los trabajadores (sin horas extras en este ejercicio).");

            int numTrab = 0, current = 0;
            double sumaTotal = 0;

            var lblN = MkLabel("Nro de trabajadores:", 20, 70);
            var txtN = MkText(195, 70, 80);

            var btnIni = MkBtn("Iniciar", 285, 68, null, 80);
            var lblProceso = MkLabel("", 20, 100, 400);
            lblProceso.ForeColor = Color.DarkGreen;
            lblProceso.Font = new Font("Segoe UI", 9f, FontStyle.Bold);

            var lblH = MkLabel("Horas trabajadas:", 20, 122);
            var txtH = MkText(195, 122, 80);
            var lblT = MkLabel("Tarifa:", 290, 122, 60);
            var txtT = MkText(355, 122, 80);
            var btnAg = MkBtn("Agregar", 445, 120, null, 90);

            // Ocultar controles de entrada hasta iniciar
            lblH.Visible = false; txtH.Visible = false;
            lblT.Visible = false; txtT.Visible = false;
            btnAg.Visible = false;

            var txResult = MkMultiText(10, 160, 665, 305);

            btnIni.Click += (s, e) =>
            {
                if (int.TryParse(txtN.Text, out int n) && n > 0)
                {
                    numTrab = n; current = 0; sumaTotal = 0;
                    txResult.Clear();
                    current = 1;
                    lblProceso.Text = $"Ingresando trabajador {current} de {numTrab}";
                    lblH.Visible = true; txtH.Visible = true;
                    lblT.Visible = true; txtT.Visible = true;
                    btnAg.Visible = true;
                    txtH.Text = ""; txtT.Text = ""; txtH.Focus();
                }
                else txResult.Text = "ERROR: Ingrese un numero valido de trabajadores";
            };

            btnAg.Click += (s, e) =>
            {
                if (double.TryParse(txtH.Text, out double h) && double.TryParse(txtT.Text, out double t))
                {
                    double salario = h * t;
                    sumaTotal += salario;
                    txResult.AppendText($"Trabajador {current}: Horas={h}  Tarifa={t}  Salario={salario:F2}{Environment.NewLine}");
                    if (current >= numTrab)
                    {
                        txResult.AppendText($"{Environment.NewLine}La suma de los salarios es: {sumaTotal:F2}");
                        lblProceso.Text = "Proceso finalizado.";
                        lblH.Visible = false; txtH.Visible = false;
                        lblT.Visible = false; txtT.Visible = false;
                        btnAg.Visible = false;
                    }
                    else
                    {
                        current++;
                        lblProceso.Text = $"Ingresando trabajador {current} de {numTrab}";
                        txtH.Text = ""; txtT.Text = ""; txtH.Focus();
                    }
                }
                else txResult.AppendText("ERROR: Ingrese valores numericos validos" + Environment.NewLine);
            };

            var btnReset = MkBtnReset(375, 68, (s, e) =>
            {
                numTrab = 0; current = 0; sumaTotal = 0;
                txtN.Text = ""; txResult.Clear(); lblProceso.Text = "";
                lblH.Visible = false; txtH.Visible = false;
                lblT.Visible = false; txtT.Visible = false;
                btnAg.Visible = false;
            });

            tab.Controls.AddRange(new Control[] { desc, lblN, txtN, btnIni, btnReset, lblProceso, lblH, txtH, lblT, txtT, btnAg, txResult });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 08 - SALARIO SIMPLE
        // ======================================================
        private TabPage CreateTab08()
        {
            var tab = new TabPage("08 - Salario Simple");
            var desc = MkDesc("Dadas las horas trabajadas de una persona y la tarifa de pago, calcular su salario e imprimirlo.");

            var lblH = MkLabel("Horas trabajadas:", 20, 70);
            var txtH = MkText(195, 70);

            var lblT = MkLabel("Tarifa:", 20, 102);
            var txtT = MkText(195, 102);

            var lblR = MkResult(20, 175);

            var btnCalc = MkBtn("Calcular", 20, 140, (s, e) =>
            {
                if (double.TryParse(txtH.Text, out double h) && double.TryParse(txtT.Text, out double t))
                    SetResult(lblR, $"El salario del trabajador es: {h * t:F2}");
                else SetResult(lblR, "ERROR: Ingrese valores numericos validos", false);
            });

            var btnReset = MkBtnReset(140, 140, (s, e) => { txtH.Text = ""; txtT.Text = ""; lblR.Text = ""; });

            tab.Controls.AddRange(new Control[] { desc, lblH, txtH, lblT, txtT, btnCalc, btnReset, lblR });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 09 - PROMEDIO DE NOTAS
        // ======================================================
        private TabPage CreateTab09()
        {
            var tab = new TabPage("09 - Notas");
            var desc = MkDesc("Ingresar notas de alumnos una a una. Al finalizar calcula: cantidad de aprobados/desaprobados y sus promedios (aprobado >= 10.5).");

            List<double> notas = new List<double>();

            var lblN = MkLabel("Introduce la nota:", 20, 70);
            var txtN = MkText(195, 70);

            var btnAg = MkBtn("Agregar nota", 20, 103, null, 120);
            var btnCalc = MkBtn("Ver resultados", 150, 103, null, 130);
            var btnReset = MkBtnReset(290, 103, null);

            var txResult = MkMultiText(10, 145, 665, 320);

            btnAg.Click += (s, e) =>
            {
                if (double.TryParse(txtN.Text, out double nota))
                {
                    notas.Add(nota);
                    txResult.AppendText($"Nota {notas.Count} ingresada: {nota}{Environment.NewLine}");
                    txtN.Text = ""; txtN.Focus();
                }
                else txResult.AppendText("ERROR: Ingrese un valor numerico valido" + Environment.NewLine);
            };

            btnCalc.Click += (s, e) =>
            {
                if (notas.Count == 0) { txResult.AppendText("ERROR: No hay notas ingresadas" + Environment.NewLine); return; }
                int aprobadas = 0, desaprobadas = 0;
                double sumaAp = 0, sumaDes = 0, sumaTotal = 0;
                foreach (var nota in notas)
                {
                    sumaTotal += nota;
                    if (nota >= 10.5) { aprobadas++; sumaAp += nota; }
                    else { desaprobadas++; sumaDes += nota; }
                }
                txResult.AppendText($"{Environment.NewLine}===== RESULTADOS ====={Environment.NewLine}");
                txResult.AppendText($"Cantidad de notas aprobadas:    {aprobadas}{Environment.NewLine}");
                txResult.AppendText($"Cantidad de notas desaprobadas: {desaprobadas}{Environment.NewLine}");
                if (aprobadas > 0) txResult.AppendText($"Promedio de las notas aprobadas:    {sumaAp / aprobadas:F2}{Environment.NewLine}");
                if (desaprobadas > 0) txResult.AppendText($"Promedio de las notas desaprobadas: {sumaDes / desaprobadas:F2}{Environment.NewLine}");
                txResult.AppendText($"Promedio final: {sumaTotal / notas.Count:F2}{Environment.NewLine}");
            };

            btnReset.Click += (s, e) => { notas.Clear(); txResult.Clear(); txtN.Text = ""; };

            tab.Controls.AddRange(new Control[] { desc, lblN, txtN, btnAg, btnCalc, btnReset, txResult });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 10 - SUMA DE DIGITOS
        // ======================================================
        private TabPage CreateTab10()
        {
            var tab = new TabPage("10 - Suma Digitos");
            var desc = MkDesc("Dado un numero determinar la suma de sus digitos.");

            var lblN = MkLabel("Ingrese un numero:", 20, 70);
            var txtN = MkText(195, 70);

            var lblR = MkResult(20, 175);

            var btnCalc = MkBtn("Calcular", 20, 140, (s, e) =>
            {
                if (int.TryParse(txtN.Text, out int numero) && numero > 0)
                {
                    int suma = 0, n = numero;
                    do { suma += n % 10; n = (n - (n % 10)) / 10; } while (n != 0);
                    SetResult(lblR, $"La suma de los digitos de {numero} es: {suma}");
                }
                else SetResult(lblR, "ERROR: Ingrese un numero entero positivo", false);
            });

            var btnReset = MkBtnReset(140, 140, (s, e) => { txtN.Text = ""; lblR.Text = ""; });

            tab.Controls.AddRange(new Control[] { desc, lblN, txtN, btnCalc, btnReset, lblR });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 11 - FACTURA CON IVA Y DESCUENTO
        // ======================================================
        private TabPage CreateTab11()
        {
            var tab = new TabPage("11 - Factura");
            var desc = MkDesc("Emitir la factura de una compra: precio x unidades + IVA 15%. Si el precio bruto (venta + IVA) es >= 50, se aplica un 5% de descuento.");

            var lblP = MkLabel("Precio unitario:", 20, 70);
            var txtP = MkText(195, 70);

            var lblU = MkLabel("Numero de articulos:", 20, 102);
            var txtU = MkText(195, 102);

            var txResult = MkMultiText(10, 175, 665, 285);

            var btnCalc = MkBtn("Generar Factura", 20, 140, null, 145);
            btnCalc.Click += (s, e) =>
            {
                if (double.TryParse(txtP.Text, out double precio) && double.TryParse(txtU.Text, out double unidades))
                {
                    double precioVenta = precio * unidades;
                    double iva = Math.Round(precioVenta * 0.15, 2);
                    double precioBruto = precioVenta + iva;
                    double descuento = precioBruto >= 50 ? Math.Round((precioBruto * 5) / 100, 2) : 0;
                    double total = precioBruto - descuento;
                    txResult.Clear();
                    txResult.AppendText($"=============================={Environment.NewLine}");
                    txResult.AppendText($"       DATOS DE LA FACTURA    {Environment.NewLine}");
                    txResult.AppendText($"=============================={Environment.NewLine}");
                    txResult.AppendText($"Precio de venta:                {precioVenta:F2}{Environment.NewLine}");
                    txResult.AppendText($"IVA (15%):                      {iva:F2}{Environment.NewLine}");
                    txResult.AppendText($"Precio bruto:                   {precioBruto:F2}{Environment.NewLine}");
                    txResult.AppendText($"Descuento (5%):                 {descuento:F2}{Environment.NewLine}");
                    txResult.AppendText($"------------------------------{Environment.NewLine}");
                    txResult.AppendText($"Total a pagar:                  {total:F2}{Environment.NewLine}");
                }
                else txResult.Text = "ERROR: Ingrese valores numericos validos";
            };

            var btnReset = MkBtnReset(175, 140, (s, e) => { txtP.Text = ""; txtU.Text = ""; txResult.Clear(); });

            tab.Controls.AddRange(new Control[] { desc, lblP, txtP, lblU, txtU, btnCalc, btnReset, txResult });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 12 - PARES, IMPARES, POSITIVOS, NEGATIVOS
        // ======================================================
        private TabPage CreateTab12()
        {
            var tab = new TabPage("12 - Pares/Impares");
            var desc = MkDesc("Ingresar 50 numeros y contar cuantos son: pares, impares, negativos y positivos.");

            List<int> numeros = new List<int>();

            var lblN = MkLabel("Ingrese numero:", 20, 70);
            var txtN = MkText(195, 70);
            var lblCnt = MkLabel("Ingresados: 0 / 50", 370, 70, 200);
            lblCnt.ForeColor = Color.DarkGreen;
            lblCnt.Font = new Font("Segoe UI", 9f, FontStyle.Bold);

            var btnAg = MkBtn("Agregar", 20, 103, null, 100);
            var btnCalc = MkBtn("Ver resultados", 130, 103, null, 130);
            var btnReset = MkBtnReset(270, 103, null);

            var txResult = MkMultiText(10, 145, 665, 320);

            btnAg.Click += (s, e) =>
            {
                if (numeros.Count >= 50) { txResult.AppendText("Ya ingreso 50 numeros. Presione 'Ver resultados'." + Environment.NewLine); return; }
                if (int.TryParse(txtN.Text, out int n))
                {
                    numeros.Add(n);
                    lblCnt.Text = $"Ingresados: {numeros.Count} / 50";
                    txResult.AppendText($"[{numeros.Count}] Numero ingresado: {n}{Environment.NewLine}");
                    txtN.Text = ""; txtN.Focus();
                    if (numeros.Count == 50) txResult.AppendText("50 numeros completados. Presione 'Ver resultados'." + Environment.NewLine);
                }
                else txResult.AppendText("ERROR: Ingrese un valor entero" + Environment.NewLine);
            };

            btnCalc.Click += (s, e) =>
            {
                if (numeros.Count == 0) { txResult.AppendText("ERROR: No hay numeros ingresados" + Environment.NewLine); return; }
                int pares = 0, impares = 0, neg = 0, pos = 0;
                foreach (int n in numeros)
                {
                    if (n % 2 == 0) pares++; else impares++;
                    if (n < 0) neg++; else pos++;
                }
                txResult.AppendText($"{Environment.NewLine}===== RESULTADOS ({numeros.Count} numeros) ====={Environment.NewLine}");
                txResult.AppendText($"La cantidad de numeros pares es:     {pares}{Environment.NewLine}");
                txResult.AppendText($"La cantidad de numeros impares es:   {impares}{Environment.NewLine}");
                txResult.AppendText($"La cantidad de numeros negativos es: {neg}{Environment.NewLine}");
                txResult.AppendText($"La cantidad de numeros positivos es: {pos}{Environment.NewLine}");
            };

            btnReset.Click += (s, e) => { numeros.Clear(); txResult.Clear(); lblCnt.Text = "Ingresados: 0 / 50"; txtN.Text = ""; };

            tab.Controls.AddRange(new Control[] { desc, lblN, txtN, lblCnt, btnAg, btnCalc, btnReset, txResult });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 13 - FACTORIAL
        // ======================================================
        private TabPage CreateTab13()
        {
            var tab = new TabPage("13 - Factorial");
            var desc = MkDesc("Desarrollar un algoritmo para calcular e imprimir el factorial de un numero.");

            var lblN = MkLabel("Ingrese numero:", 20, 70);
            var txtN = MkText(195, 70);

            var lblR = MkResult(20, 175);

            var btnCalc = MkBtn("Calcular", 20, 140, (s, e) =>
            {
                if (int.TryParse(txtN.Text, out int n) && n >= 0 && n <= 20)
                {
                    long factorial = 1;
                    for (int i = 1; i <= n; i++) factorial *= i;
                    SetResult(lblR, $"{n}! = {factorial}");
                }
                else SetResult(lblR, "ERROR: Ingrese un entero entre 0 y 20", false);
            });

            var btnReset = MkBtnReset(140, 140, (s, e) => { txtN.Text = ""; lblR.Text = ""; });

            tab.Controls.AddRange(new Control[] { desc, lblN, txtN, btnCalc, btnReset, lblR });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 14 - MEDIA DE 100 NUMEROS
        // ======================================================
        private TabPage CreateTab14()
        {
            var tab = new TabPage("14 - Media 100 nums");
            var desc = MkDesc("Calcular la media de 100 numeros e imprimir su resultado. (Puedes calcular con menos presionando 'Calcular media')");

            List<double> nums = new List<double>();

            var lblN = MkLabel("Ingrese numero:", 20, 70);
            var txtN = MkText(195, 70);
            var lblCnt = MkLabel("Ingresados: 0 / 100", 370, 70, 200);
            lblCnt.ForeColor = Color.DarkGreen;
            lblCnt.Font = new Font("Segoe UI", 9f, FontStyle.Bold);

            var btnAg = MkBtn("Agregar", 20, 103, null, 100);
            var btnCalc = MkBtn("Calcular media", 130, 103, null, 130);
            var btnReset = MkBtnReset(270, 103, null);
            var lblR = MkResult(20, 145);

            btnAg.Click += (s, e) =>
            {
                if (nums.Count >= 100) { lblR.Text = "Ya ingreso 100 numeros."; return; }
                if (double.TryParse(txtN.Text, out double n))
                {
                    nums.Add(n);
                    lblCnt.Text = $"Ingresados: {nums.Count} / 100";
                    txtN.Text = ""; txtN.Focus();
                }
                else SetResult(lblR, "ERROR: Valor invalido", false);
            };

            btnCalc.Click += (s, e) =>
            {
                if (nums.Count == 0) { SetResult(lblR, "ERROR: No hay numeros ingresados", false); return; }
                double suma = 0;
                foreach (double n in nums) suma += n;
                SetResult(lblR, $"La media de los {nums.Count} numeros ingresados es: {Math.Round(suma / nums.Count, 2)}");
            };

            btnReset.Click += (s, e) => { nums.Clear(); lblCnt.Text = "Ingresados: 0 / 100"; lblR.Text = ""; txtN.Text = ""; };

            tab.Controls.AddRange(new Control[] { desc, lblN, txtN, lblCnt, btnAg, btnCalc, btnReset, lblR });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 15 - SUMA Y PRODUCTO PARES 20-30
        // ======================================================
        private TabPage CreateTab15()
        {
            var tab = new TabPage("15 - Pares 20-30");
            var desc = MkDesc("Calcular y visualizar la suma y el producto de los numeros pares comprendidos entre 20 y 30, ambos inclusive.");

            var txResult = MkMultiText(10, 130, 665, 335);

            var btnCalc = MkBtn("Calcular", 20, 72, (s, e) =>
            {
                int suma = 0;
                long producto = 1;
                txResult.Clear();
                txResult.AppendText($"Rango: numeros pares del 20 al 30{Environment.NewLine}");
                txResult.AppendText($"------------------------------{Environment.NewLine}");
                for (int x = 20; x <= 30; x += 2)
                {
                    suma += x;
                    producto *= x;
                    txResult.AppendText($"  {x}{Environment.NewLine}");
                }
                txResult.AppendText($"------------------------------{Environment.NewLine}");
                txResult.AppendText($"La suma es:     {suma}{Environment.NewLine}");
                txResult.AppendText($"El producto es: {producto}");
            });

            tab.Controls.AddRange(new Control[] { desc, btnCalc, txResult });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 18 - PRIMERA VOCAL
        // ======================================================
        private TabPage CreateTab18()
        {
            var tab = new TabPage("18 - Primera Vocal");
            var desc = MkDesc("Hacer un programa para escribir la primera vocal leida del teclado. Se leen caracteres uno a uno hasta encontrar una vocal.");

            bool encontrada = false;
            int intento = 0;

            var lblC = MkLabel("Ingrese un caracter:", 20, 70);
            var txtC = MkText(195, 70, 50);

            var btnAg = MkBtn("Ingresar", 255, 68, null, 95);
            var btnReset = MkBtnReset(360, 68, null);

            var txResult = MkMultiText(10, 110, 665, 355);

            btnAg.Click += (s, e) =>
            {
                if (encontrada) { txResult.AppendText("Ya se encontro la primera vocal. Presione Limpiar para reiniciar." + Environment.NewLine); return; }
                string c = txtC.Text.ToLower().Trim();
                if (c.Length == 0) { txResult.AppendText("ERROR: Ingrese un caracter" + Environment.NewLine); return; }
                intento++;
                txResult.AppendText($"Caracter {intento}: {c}{Environment.NewLine}");
                if (c == "a" || c == "e" || c == "i" || c == "o" || c == "u")
                {
                    txResult.AppendText($"{Environment.NewLine}La primera vocal ingresada fue: {c}");
                    encontrada = true;
                }
                txtC.Text = ""; txtC.Focus();
            };

            btnReset.Click += (s, e) => { encontrada = false; intento = 0; txResult.Clear(); txtC.Text = ""; };

            tab.Controls.AddRange(new Control[] { desc, lblC, txtC, btnAg, btnReset, txResult });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 19 - PARTE FRACCIONARIA
        // ======================================================
        private TabPage CreateTab19()
        {
            var tab = new TabPage("19 - Parte Fraccio.");
            var desc = MkDesc("Hacer un programa que determine si un numero tiene o no parte fraccionaria.");

            var lblN = MkLabel("Ingrese un numero:", 20, 70);
            var txtN = MkText(195, 70);

            var lblR = MkResult(20, 175);

            var btnCalc = MkBtn("Verificar", 20, 140, (s, e) =>
            {
                if (double.TryParse(txtN.Text, out double n))
                {
                    double pf = Math.Truncate(n);
                    if (n == pf) SetResult(lblR, "No tiene parte fraccionaria");
                    else SetResult(lblR, "Tiene parte fraccionaria");
                }
                else SetResult(lblR, "ERROR: Ingrese un valor numerico valido", false);
            });

            var btnReset = MkBtnReset(140, 140, (s, e) => { txtN.Text = ""; lblR.Text = ""; });

            tab.Controls.AddRange(new Control[] { desc, lblN, txtN, btnCalc, btnReset, lblR });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 21 - CALCULADORA (10 PROCESOS)
        // ======================================================
        private TabPage CreateTab21()
        {
            var tab = new TabPage("21 - Calculadora x10");
            var desc = MkDesc("Ingresar 2 numeros y calcular suma, resta, multiplicacion y division. El proceso termina al completar 10 iteraciones.");

            int proceso = 0;

            var lblN1 = MkLabel("Primer numero:", 20, 70);
            var txtN1 = MkText(195, 70);

            var lblN2 = MkLabel("Segundo numero:", 20, 102);
            var txtN2 = MkText(195, 102);

            var lblProceso = MkLabel("Proceso: 0 / 10", 380, 70, 200);
            lblProceso.ForeColor = Color.DarkGreen;
            lblProceso.Font = new Font("Segoe UI", 9f, FontStyle.Bold);

            var btnAg = MkBtn("Calcular", 20, 138, null, 100);
            var btnReset = MkBtnReset(130, 138, null);

            var txResult = MkMultiText(10, 178, 665, 285);

            btnAg.Click += (s, e) =>
            {
                if (proceso >= 10) { txResult.AppendText("Los 10 procesos han finalizado. Presione Limpiar." + Environment.NewLine); return; }
                if (double.TryParse(txtN1.Text, out double n1) && double.TryParse(txtN2.Text, out double n2))
                {
                    proceso++;
                    lblProceso.Text = $"Proceso: {proceso} / 10";
                    txResult.AppendText($"--- PROCESO N{proceso} ---{Environment.NewLine}");
                    txResult.AppendText($"Suma:           {n1 + n2}{Environment.NewLine}");
                    txResult.AppendText($"Resta:          {n1 - n2}{Environment.NewLine}");
                    txResult.AppendText($"Multiplicacion: {n1 * n2}{Environment.NewLine}");
                    txResult.AppendText(n2 != 0
                        ? $"Division:       {Math.Round(n1 / n2, 2)}{Environment.NewLine}"
                        : $"Division:       No definida (division por cero){Environment.NewLine}");
                    txResult.AppendText(Environment.NewLine);
                    txtN1.Text = ""; txtN2.Text = ""; txtN1.Focus();
                    if (proceso == 10) txResult.AppendText("FINAL DEL PROCESO" + Environment.NewLine);
                }
                else txResult.AppendText("ERROR: Ingrese valores numericos validos" + Environment.NewLine);
            };

            btnReset.Click += (s, e) => { proceso = 0; lblProceso.Text = "Proceso: 0 / 10"; txResult.Clear(); txtN1.Text = ""; txtN2.Text = ""; };

            tab.Controls.AddRange(new Control[] { desc, lblN1, txtN1, lblN2, txtN2, lblProceso, btnAg, btnReset, txResult });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 22 - CUBO Y RAIZ CUADRADA (hasta ingresar 0)
        // ======================================================
        private TabPage CreateTab22()
        {
            var tab = new TabPage("22 - Cubo y Raiz");
            var desc = MkDesc("Imprimir el cubo y la raiz cuadrada de un numero ingresado. El proceso termina cuando se ingresa el valor 0.");

            int proc = 0;
            bool terminado = false;

            var lblN = MkLabel("Ingrese numero (0=fin):", 20, 70);
            var txtN = MkText(215, 70);

            var btnAg = MkBtn("Ingresar", 20, 103, null, 100);
            var btnReset = MkBtnReset(130, 103, null);

            var txResult = MkMultiText(10, 145, 665, 320);

            btnAg.Click += (s, e) =>
            {
                if (terminado) { txResult.AppendText("Proceso terminado. Presione Limpiar." + Environment.NewLine); return; }
                if (double.TryParse(txtN.Text, out double n))
                {
                    proc++;
                    if (n == 0)
                    {
                        txResult.AppendText($"--- PROCESO N{proc} ---  Numero: 0{Environment.NewLine}");
                        txResult.AppendText("FINAL DEL PROCESO" + Environment.NewLine);
                        terminado = true;
                        return;
                    }
                    double cubo = Math.Pow(n, 3);
                    string raiz = n >= 0 ? Math.Round(Math.Pow(n, 0.5), 2).ToString() : "No existe (numero negativo)";
                    txResult.AppendText($"--- PROCESO N{proc} ---  Numero: {n}{Environment.NewLine}");
                    txResult.AppendText($"El cubo es:          {cubo}{Environment.NewLine}");
                    txResult.AppendText($"La raiz cuadrada es: {raiz}{Environment.NewLine}{Environment.NewLine}");
                    txtN.Text = ""; txtN.Focus();
                }
                else txResult.AppendText("ERROR: Ingrese un valor numerico valido" + Environment.NewLine);
            };

            btnReset.Click += (s, e) => { proc = 0; terminado = false; txResult.Clear(); txtN.Text = ""; };

            tab.Controls.AddRange(new Control[] { desc, lblN, txtN, btnAg, btnReset, txResult });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 23 - OPERACIONES (hasta ingresar 0 en num1)
        // ======================================================
        private TabPage CreateTab23()
        {
            var tab = new TabPage("23 - Ops hasta 0");
            var desc = MkDesc("Ingresar dos numeros y calcular suma, diferencia, producto y division. El proceso finaliza al ingresar el primer numero igual a 0.");

            int proc = 0;
            bool terminado = false;

            var lblN1 = MkLabel("Primer num (0=fin):", 20, 70);
            var txtN1 = MkText(195, 70);

            var lblN2 = MkLabel("Segundo numero:", 20, 102);
            var txtN2 = MkText(195, 102);

            var btnAg = MkBtn("Calcular", 20, 138, null, 100);
            var btnReset = MkBtnReset(130, 138, null);

            var txResult = MkMultiText(10, 178, 665, 285);

            btnAg.Click += (s, e) =>
            {
                if (terminado) { txResult.AppendText("Proceso terminado. Presione Limpiar." + Environment.NewLine); return; }
                if (double.TryParse(txtN1.Text, out double n1))
                {
                    proc++;
                    txResult.AppendText($"--- PROCESO N{proc} ---{Environment.NewLine}");
                    if (n1 == 0) { txResult.AppendText("FINAL DEL PROCESO" + Environment.NewLine); terminado = true; return; }
                    if (double.TryParse(txtN2.Text, out double n2))
                    {
                        txResult.AppendText($"Suma:           {n1 + n2}{Environment.NewLine}");
                        txResult.AppendText($"Resta:          {n1 - n2}{Environment.NewLine}");
                        txResult.AppendText($"Multiplicacion: {n1 * n2}{Environment.NewLine}");
                        txResult.AppendText(n2 != 0
                            ? $"Division:       {Math.Round(n1 / n2, 2)}{Environment.NewLine}{Environment.NewLine}"
                            : $"Division:       No definida{Environment.NewLine}{Environment.NewLine}");
                        txtN1.Text = ""; txtN2.Text = ""; txtN1.Focus();
                    }
                    else txResult.AppendText("ERROR: Segundo numero invalido" + Environment.NewLine);
                }
                else txResult.AppendText("ERROR: Ingrese un valor numerico valido" + Environment.NewLine);
            };

            btnReset.Click += (s, e) => { proc = 0; terminado = false; txResult.Clear(); txtN1.Text = ""; txtN2.Text = ""; };

            tab.Controls.AddRange(new Control[] { desc, lblN1, txtN1, lblN2, txtN2, btnAg, btnReset, txResult });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 24 - AREA DE TRIANGULO (Formula de Heron)
        // ======================================================
        private TabPage CreateTab24()
        {
            var tab = new TabPage("24 - Area Triangulo");
            var desc = MkDesc("Calcular el area de un triangulo cualquiera donde los valores de los lados son ingresados por teclado. Usa la formula de Heron.");

            var lblA = MkLabel("Lado A:", 20, 70);
            var txtA = MkText(195, 70);

            var lblB = MkLabel("Lado B:", 20, 102);
            var txtB = MkText(195, 102);

            var lblC = MkLabel("Lado C:", 20, 134);
            var txtC = MkText(195, 134);

            var lblR = MkResult(20, 210);

            var btnCalc = MkBtn("Calcular", 20, 173, (s, e) =>
            {
                if (double.TryParse(txtA.Text, out double a) &&
                    double.TryParse(txtB.Text, out double b) &&
                    double.TryParse(txtC.Text, out double c))
                {
                    if (a <= 0 || b <= 0 || c <= 0) { SetResult(lblR, "ERROR: Los lados deben ser positivos", false); return; }
                    if (a + b <= c || a + c <= b || b + c <= a) { SetResult(lblR, "ERROR: Los lados no forman un triangulo valido", false); return; }
                    double sm = (a + b + c) / 2.0;
                    double area = Math.Round(Math.Sqrt(sm * (sm - a) * (sm - b) * (sm - c)), 2);
                    SetResult(lblR, $"El area del triangulo es: {area}");
                }
                else SetResult(lblR, "ERROR: Ingrese valores numericos validos", false);
            });

            var btnReset = MkBtnReset(140, 173, (s, e) => { txtA.Text = ""; txtB.Text = ""; txtC.Text = ""; lblR.Text = ""; });

            tab.Controls.AddRange(new Control[] { desc, lblA, txtA, lblB, txtB, lblC, txtC, btnCalc, btnReset, lblR });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 25 - HIPOTENUSA (Teorema de Pitagoras)
        // ======================================================
        private TabPage CreateTab25()
        {
            var tab = new TabPage("25 - Hipotenusa");
            var desc = MkDesc("Calcular el valor de la hipotenusa de un triangulo rectangulo, ingresando por teclado sus catetos (Teorema de Pitagoras).");

            var lblA = MkLabel("Primer cateto:", 20, 70);
            var txtA = MkText(195, 70);

            var lblB = MkLabel("Segundo cateto:", 20, 102);
            var txtB = MkText(195, 102);

            var lblR = MkResult(20, 175);

            var btnCalc = MkBtn("Calcular", 20, 140, (s, e) =>
            {
                if (double.TryParse(txtA.Text, out double a) && double.TryParse(txtB.Text, out double b))
                {
                    if (a <= 0 || b <= 0) { SetResult(lblR, "ERROR: Los catetos deben ser positivos", false); return; }
                    double hip = Math.Round(Math.Sqrt(Math.Pow(a, 2) + Math.Pow(b, 2)), 2);
                    SetResult(lblR, $"La hipotenusa es: {hip}");
                }
                else SetResult(lblR, "ERROR: Ingrese valores numericos validos", false);
            });

            var btnReset = MkBtnReset(140, 140, (s, e) => { txtA.Text = ""; txtB.Text = ""; lblR.Text = ""; });

            tab.Controls.AddRange(new Control[] { desc, lblA, txtA, lblB, txtB, btnCalc, btnReset, lblR });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 26 - LONGITUD, AREA Y VOLUMEN (circunferencia)
        // ======================================================
        private TabPage CreateTab26()
        {
            var tab = new TabPage("26 - Circunferencia");
            var desc = MkDesc("Calcular la longitud de la circunferencia, el area del circulo y el volumen de la esfera para un radio ingresado por teclado.");

            var lblR = MkLabel("Radio:", 20, 70);
            var txtR = MkText(195, 70);

            var txResult = MkMultiText(10, 150, 665, 315);

            var btnCalc = MkBtn("Calcular", 20, 106, (s, e) =>
            {
                if (double.TryParse(txtR.Text, out double radio) && radio > 0)
                {
                    double longitud = Math.Round(2 * Math.PI * radio, 2);
                    double area = Math.Round(Math.PI * Math.Pow(radio, 2), 2);
                    double volumen = Math.Round((4.0 / 3) * Math.PI * Math.Pow(radio, 3), 2);
                    txResult.Clear();
                    txResult.AppendText($"Radio ingresado: {radio}{Environment.NewLine}");
                    txResult.AppendText($"------------------------------{Environment.NewLine}");
                    txResult.AppendText($"Longitud de la circunferencia: {longitud}{Environment.NewLine}");
                    txResult.AppendText($"Area del circulo:              {area}{Environment.NewLine}");
                    txResult.AppendText($"Volumen de la esfera:          {volumen}{Environment.NewLine}");
                }
                else txResult.Text = "ERROR: Ingrese un radio positivo valido";
            });

            var btnReset = MkBtnReset(140, 106, (s, e) => { txtR.Text = ""; txResult.Clear(); });

            tab.Controls.AddRange(new Control[] { desc, lblR, txtR, btnCalc, btnReset, txResult });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 28 - SUMA DESDE EL NUMERO 8
        // ======================================================
        private TabPage CreateTab28()
        {
            var tab = new TabPage("28 - Suma desde 8");
            var desc = MkDesc("Calcular la suma de los n primeros numeros enteros desde el numero 8: S = 8 + 9 + 10 + 11 + ... + N");

            var lblN = MkLabel("Ingrese N (debe ser >= 8):", 20, 70);
            var txtN = MkText(220, 70);

            var lblR = MkResult(20, 175);

            var btnCalc = MkBtn("Calcular", 20, 140, (s, e) =>
            {
                if (int.TryParse(txtN.Text, out int n))
                {
                    if (n < 8) { SetResult(lblR, "ERROR: El numero ingresado es menor a 8", false); return; }
                    int suma = 0;
                    for (int x = 8; x <= n; x++) suma += x;
                    SetResult(lblR, $"La suma de la serie de rango 8 hasta {n}, con incremento de 1 es: {suma}");
                }
                else SetResult(lblR, "ERROR: Ingrese un numero entero valido", false);
            });

            var btnReset = MkBtnReset(140, 140, (s, e) => { txtN.Text = ""; lblR.Text = ""; });

            tab.Controls.AddRange(new Control[] { desc, lblN, txtN, btnCalc, btnReset, lblR });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 29 - EGRESOS COMPANIA BARNER
        // ======================================================
        private TabPage CreateTab29()
        {
            var tab = new TabPage("29 - Egresos Barner");
            var desc = MkDesc("La compania Barner posee una caja con $3.71. Se registran egresos diariamente. El programa termina al ingresar un egreso de -1.");

            double caja = 3.71;
            double totalEgresos = 0;
            int cont = 0;
            bool terminado = false;

            var lblE = MkLabel("Ingrese egreso (-1=fin):", 20, 70);
            var txtE = MkText(210, 70);

            var lblInfo = MkLabel("Caja inicial: $3.71", 390, 70, 220);
            lblInfo.ForeColor = Color.DarkGreen;
            lblInfo.Font = new Font("Segoe UI", 9f, FontStyle.Bold);

            var btnAg = MkBtn("Registrar egreso", 20, 103, null, 145);
            var btnReset = MkBtnReset(175, 103, null);

            var txResult = MkMultiText(10, 145, 665, 320);

            btnAg.Click += (s, e) =>
            {
                if (terminado) { txResult.AppendText("Proceso terminado. Presione Limpiar." + Environment.NewLine); return; }
                if (double.TryParse(txtE.Text, out double egreso))
                {
                    if (egreso == -1)
                    {
                        txResult.AppendText($"{Environment.NewLine}========== RESULTADOS FINALES =========={Environment.NewLine}");
                        txResult.AppendText($"El total de egresos es: {totalEgresos:F2}{Environment.NewLine}");
                        txResult.AppendText($"Lo sobrante en caja es: {caja - totalEgresos:F2}{Environment.NewLine}");
                        terminado = true;
                    }
                    else
                    {
                        cont++;
                        totalEgresos += egreso;
                        txResult.AppendText($"Egreso {cont}: {egreso:F2}   |   Acumulado: {totalEgresos:F2}{Environment.NewLine}");
                        txtE.Text = ""; txtE.Focus();
                    }
                }
                else txResult.AppendText("ERROR: Ingrese un valor numerico valido" + Environment.NewLine);
            };

            btnReset.Click += (s, e) =>
            {
                caja = 3.71; totalEgresos = 0; cont = 0; terminado = false;
                txResult.Clear(); txtE.Text = "";
            };

            tab.Controls.AddRange(new Control[] { desc, lblE, txtE, lblInfo, btnAg, btnReset, txResult });
            return tab;
        }

        // ======================================================
        //  EJERCICIO 30 - PROMEDIO DE DOS NOTAS
        // ======================================================
        private TabPage CreateTab30()
        {
            var tab = new TabPage("30 - Promedio Notas");
            var desc = MkDesc("Disenar un formulario que permita ingresar dos notas y determine su promedio. Mostrar si esta aprobado o desaprobado (escala 0-20, aprobado >= 10.5).");

            var lblN1 = MkLabel("Primera nota (0-20):", 20, 70);
            var txtN1 = MkText(215, 70);

            var lblN2 = MkLabel("Segunda nota (0-20):", 20, 102);
            var txtN2 = MkText(215, 102);

            var lblR = MkResult(20, 175);
            lblR.Height = 50;

            var btnCalc = MkBtn("Calcular", 20, 140, (s, e) =>
            {
                if (double.TryParse(txtN1.Text, out double n1) && double.TryParse(txtN2.Text, out double n2))
                {
                    if (n1 < 0 || n1 > 20 || n2 < 0 || n2 > 20)
                    { SetResult(lblR, "ERROR: Las notas deben estar en la escala vigesimal (0-20)", false); return; }
                    double promedio = (n1 + n2) / 2.0;
                    bool aprobado = promedio >= 10.5;
                    lblR.Text = $"Promedio: {promedio:F2}   ->   {(aprobado ? "APROBADO" : "DESAPROBADO")}";
                    lblR.ForeColor = aprobado ? Color.DarkGreen : Color.DarkRed;
                }
                else SetResult(lblR, "ERROR: Ingrese valores numericos validos", false);
            });

            var btnReset = MkBtnReset(140, 140, (s, e) => { txtN1.Text = ""; txtN2.Text = ""; lblR.Text = ""; lblR.ForeColor = Color.DarkBlue; });

            tab.Controls.AddRange(new Control[] { desc, lblN1, txtN1, lblN2, txtN2, btnCalc, btnReset, lblR });
            return tab;
        }
    }
    
}
