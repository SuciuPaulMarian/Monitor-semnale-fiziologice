using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lucrare_Finala_Informatica_Aplicata
{
    public partial class Form1 : Form
    {
        System.Random n;
        System.Drawing.Font font_arial;
        System.Drawing.SolidBrush pensula_rosie;
        System.Drawing.SolidBrush pensula_alba;
        System.Drawing.SolidBrush pensula_magenta;

        GraficMed gfECG, gfSpO2, gfResp, gfABP, gfCO2;
        System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
        double timp = 0;

        Pacient[] listaPacienti;
        int idxPacCur = 0;
        Button btnSchimbaPac;

        int contorActCifre = 0;
        int afisECG, afisSpO2, afisResp, afisABP, afisCO2;

        public Form1()
        {
            InitializeComponent();

            this.Width = 950;
            this.Height = 900;
            this.BackColor = Color.Black;
            this.DoubleBuffered = true;

            this.Paint += Form1_Paint;

            n = new System.Random();
            font_arial = new System.Drawing.Font("Arial", 16, FontStyle.Bold);

            pensula_rosie = new System.Drawing.SolidBrush(System.Drawing.Color.Red);
            pensula_alba = new System.Drawing.SolidBrush(System.Drawing.Color.White);
            pensula_magenta = new System.Drawing.SolidBrush(System.Drawing.Color.Magenta);

            listaPacienti = new Pacient[4];
            listaPacienti[0] = new Pacient("Pacient 1 (Normal)", 72, 98, 16, 120, 40, 36.6);
            listaPacienti[1] = new Pacient("Pacient 2 (Tahicardie)", 135, 94, 24, 155, 35, 38.2);
            listaPacienti[2] = new Pacient("Pacient 3 (Critic)", 45, 88, 10, 85, 50, 35.1);
            listaPacienti[3] = new Pacient("Pacient 4 (Decedat)", 0, 0, 0, 0, 0, 34.0);

            btnSchimbaPac = new Button();
            btnSchimbaPac.Text = "Schimbă Pacient";
            btnSchimbaPac.Location = new Point(750, 805);
            btnSchimbaPac.Size = new Size(150, 40);
            btnSchimbaPac.BackColor = Color.FromArgb(60, 60, 60);
            btnSchimbaPac.ForeColor = Color.White;
            btnSchimbaPac.FlatStyle = FlatStyle.Flat;
            btnSchimbaPac.Click += BtnSchimbaPac_Click;
            this.Controls.Add(btnSchimbaPac);

            gfECG = new GraficMed(20, 60, 650, 130, Color.LimeGreen, "ECG", "bpm", -1.0, 2.5);
            gfSpO2 = new GraficMed(20, 210, 650, 130, Color.Cyan, "SpO2", "%", -0.2, 1.4);
            gfResp = new GraficMed(20, 360, 650, 130, Color.Yellow, "RESP", "rpm", -1.5, 1.5);
            gfABP = new GraficMed(20, 510, 650, 130, Color.Red, "ABP", "mmHg", -0.2, 1.4);
            gfCO2 = new GraficMed(20, 660, 650, 130, Color.White, "CO2", "mmHg", -0.2, 1.5);

            SetCifreIni();

            t.Interval = 20;
            t.Tick += T_Tick;
            t.Start();
        }

        private void SetCifreIni()
        {
            Pacient p = listaPacienti[idxPacCur];
            afisECG = p.BazaECG; afisSpO2 = p.BazaSpO2; afisResp = p.BazaResp;
            afisABP = p.BazaABP; afisCO2 = p.BazaCO2;
            contorActCifre = 0;
        }

        private void BtnSchimbaPac_Click(object? sender, EventArgs e)
        {
            idxPacCur++;
            if (idxPacCur >= listaPacienti.Length) idxPacCur = 0;
            SetCifreIni();
        }

        private void T_Tick(object? sender, EventArgs e)
        {
            Pacient p = listaPacienti[idxPacCur];

            contorActCifre++;
            if (contorActCifre >= 50)
            {
                if (p.BazaECG > 0)
                {
                    afisECG = p.BazaECG + n.Next(-1, 2);
                    afisSpO2 = p.BazaSpO2 + n.Next(-1, 2);
                    if (afisSpO2 > 100) afisSpO2 = 100;
                    afisResp = p.BazaResp + n.Next(-1, 2);
                    afisABP = p.BazaABP + n.Next(-2, 3);
                    afisCO2 = p.BazaCO2 + n.Next(-1, 2);
                }
                else { afisECG = 0; afisSpO2 = 0; afisResp = 0; afisABP = 0; afisCO2 = 0; }
                contorActCifre = 0;
            }

            for (int i = 0; i < 3; i++)
            {
                timp += 0.01;
                double valECG = 0, valSpO2 = 0, valResp = 0, valABP = 0, valCO2 = 0;

                if (p.BazaECG > 0)
                {
                    double vInima = p.BazaECG / 60.0;
                    double vResp = p.BazaResp / 60.0;

                    double t_ecg = (timp * vInima) % 1.0;
                    if (t_ecg > 0.05 && t_ecg < 0.15) valECG = 0.2 * Math.Sin(((t_ecg - 0.05) / 0.1) * Math.PI);
                    else if (t_ecg >= 0.23 && t_ecg < 0.28) valECG = 2.0 * Math.Sin(((t_ecg - 0.23) / 0.05) * Math.PI);
                    else if (t_ecg > 0.45 && t_ecg < 0.60) valECG = 0.35 * Math.Sin(((t_ecg - 0.45) / 0.15) * Math.PI);

                    double t_spo2 = (timp * vInima) % 1.0;
                    valSpO2 = (t_spo2 < 0.3) ? Math.Sin((t_spo2 / 0.3) * (Math.PI / 2)) : Math.Cos(((t_spo2 - 0.3) / 0.7) * (Math.PI / 2));
                    if (t_spo2 > 0.35 && t_spo2 < 0.5) valSpO2 += 0.15 * Math.Sin(((t_spo2 - 0.35) / 0.15) * Math.PI);

                    valResp = Math.Sin(timp * vResp * 2 * Math.PI);

                    double t_abp = (timp * vInima) % 1.0;
                    valABP = (t_abp < 0.15) ? Math.Sin((t_abp / 0.15) * (Math.PI / 2)) : Math.Cos(((t_abp - 0.15) / 0.85) * (Math.PI / 2));
                    if (t_abp > 0.25 && t_abp < 0.4) valABP += 0.2 * Math.Sin(((t_abp - 0.25) / 0.15) * Math.PI);

                    double t_co2 = (timp * vResp) % 1.0;
                    if (t_co2 > 0.2 && t_co2 < 0.3) valCO2 = Math.Sin(((t_co2 - 0.2) / 0.1) * (Math.PI / 2));
                    else if (t_co2 >= 0.3 && t_co2 < 0.8) valCO2 = 1.0 + (t_co2 - 0.3) * 0.2;
                    else if (t_co2 >= 0.8 && t_co2 < 0.9) valCO2 = Math.Cos(((t_co2 - 0.8) / 0.1) * (Math.PI / 2)) * 1.2;
                }

                valECG += (n.NextDouble() - 0.5) * 0.04;

                gfECG.AddVal((float)valECG, afisECG);
                gfSpO2.AddVal((float)valSpO2, afisSpO2);
                gfResp.AddVal((float)valResp, afisResp);
                gfABP.AddVal((float)valABP, afisABP);
                gfCO2.AddVal((float)valCO2, afisCO2);
            }
            this.Invalidate();
        }

        private void Form1_Paint(object? sender, PaintEventArgs e)
        {
            Pacient p = listaPacienti[idxPacCur];

            System.Drawing.SolidBrush pensula_curenta = (p.BazaECG == 0) ? pensula_rosie : pensula_magenta;

            e.Graphics.DrawString(p.Nume, font_arial, pensula_alba, 20, 20);
            e.Graphics.DrawString("Temp: " + p.Temperatura.ToString("0.0") + " °C", font_arial, pensula_curenta, 750, 20);

            gfECG.Deseneaza(e.Graphics); gfSpO2.Deseneaza(e.Graphics);
            gfResp.Deseneaza(e.Graphics); gfABP.Deseneaza(e.Graphics);
            gfCO2.Deseneaza(e.Graphics);
        }
    }

    public class Pacient
    {
        public string Nume;
        public int BazaECG, BazaSpO2, BazaResp, BazaABP, BazaCO2;
        public double Temperatura;

        public Pacient(string n, int ecg, int spo2, int resp, int abp, int co2, double t)
        {
            Nume = n; BazaECG = ecg; BazaSpO2 = spo2; BazaResp = resp;
            BazaABP = abp; BazaCO2 = co2; Temperatura = t;
        }
    }

    public class GraficMed
    {
        int x, y, w, h; Color cul; string titlu, unit; double minY, maxY;
        float[] ist; int valCur;
        Font fT = new Font("Arial", 11, FontStyle.Bold);
        Font fV = new Font("Arial", 46, FontStyle.Bold);

        System.Drawing.Pen creion_gri;
        System.Drawing.Pen creion_g;
        System.Drawing.SolidBrush pensula_g;

        public GraficMed(int px, int py, int lat, int inalt, Color c, string t, string u, double mi, double ma)
        {
            x = px; y = py; w = lat; h = inalt; cul = c; titlu = t; unit = u;
            minY = mi; maxY = ma; ist = new float[w / 2];

            creion_gri = new System.Drawing.Pen(Color.FromArgb(50, 50, 50));
            creion_g = new System.Drawing.Pen(cul, 2);
            pensula_g = new System.Drawing.SolidBrush(cul);
        }

        public void AddVal(float vG, int vN)
        {
            valCur = vN;
            for (int i = 0; i < ist.Length - 1; i++) ist[i] = ist[i + 1];
            ist[ist.Length - 1] = vG;
        }

        public void Deseneaza(Graphics g)
        {
            g.DrawLine(creion_gri, x, y + h, x + w + 240, y + h);

            g.DrawString(titlu, fT, pensula_g, x, y - 5);
            g.DrawString(valCur.ToString(), fV, pensula_g, x + w + 30, y + 20);

            int spCifre = valCur.ToString().Length * 35;
            g.DrawString(unit, fT, pensula_g, x + w + 40 + spCifre, y + 60);

            float range = (float)(maxY - minY);
            for (int i = 0; i < ist.Length - 1; i++)
            {
                float y1 = y + h - (((ist[i] - (float)minY) / range) * h);
                float y2 = y + h - (((ist[i + 1] - (float)minY) / range) * h);
                if (y1 >= y && y1 <= y + h) g.DrawLine(creion_g, x + (i * 2), y1, x + ((i + 1) * 2), y2);
            }
        }
    }
}

