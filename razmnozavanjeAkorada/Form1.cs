using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography.Xml;

namespace razmnozavanjeAkorada
{
    public partial class Form1 : Form
    {

        static void Izmesaj(bool[][] generacija, int duzina, Random generator)
        {
            // Knuth shuffle algorithm :: courtesy of Wikipedia :)
            for (int t = 0; t < duzina; t++)
            {
                bool[] tmp = generacija[t];
                int r = generator.Next(t, duzina);
                generacija[t] = generacija[r];
                generacija[r] = tmp;
            }
        }
        private static int GCD(int a, int b)
        {
            while (a != 0 && b != 0)
            {
                if (a > b)
                    a %= b;
                else
                    b %= a;
            }

            return a | b;
        }

        static int GCF(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        static int LCM(int a, int b)
        {
            return (a / GCF(a, b)) * b;
        }

        static int[] intervali = {
            15*8, 9*8, 5*3, 5*4, 3*2, 45*32, 3*2, 5*4, 5*3, 9*8, 15*8
        };

        static Random generator;

        bool[][] izlaz;
        bool flagCrtaj = false;
        private class Ton
        {
            private int imenilac = 0;
            private int brojilac = 0;
            private int stupanj = 0;
            private bool povisen = false;

            public int Imenilac { get { return this.imenilac; } }

            public int Brojilac { get { return this.brojilac; } }
            public int Stupanj { get { return this.stupanj; } }
            public bool Povisen { get { return this.povisen; } }

            public Ton(int brojilac, int imenilac)
            {
                this.brojilac = brojilac;
                this.imenilac = imenilac;
            }

            public static double Evaluacija(bool[] akord, bool konsonanca)
            {

                double c = akord.Count(x => x);
                if (c < 3) return konsonanca ? 100000 : +100000;

                double f = 1;

                for (int i = 0; i < 12; i++)
                    if (akord[i]) for (int j = i + 1; j < 12; j++)
                            if (akord[j]) f += Math.Log(intervali[j - i - 1]);

                f = Math.Pow(Math.E, f / c);

                return f; //1.0 / (1 + Math.Pow(Math.E, 1.5 * (f - 20)));

            }

        }

        private static bool[][] NovaGeneracija(bool[][] staraGeneracija, int velicina, int nMutacija, bool konsonanca)
        {
            bool[][] novaGeneracija = new bool[velicina][];
            for (int i = 0; i < velicina; i++) novaGeneracija[i] = new bool[12];
            bool[][] mutacija = new bool[4][];
            for (int i = 0; i < 4; i++) mutacija[i] = new bool[12];

            Izmesaj(staraGeneracija, velicina, generator);

            bool[][] roditelji = new bool[2][];
            for (int i = 0; i < 2; i++) roditelji[i] = new bool[12];
            for (int i = 0; i < 2; i++) for (int j = 0; j < 12; j++) roditelji[i][j] = false;

            bool[][] potomci = new bool[4][];
            for (int i = 0; i < 4; i++) potomci[i] = new bool[12];
            for (int i = 0; i < 4; i++) for (int j = 0; j < 12; j++) potomci[i][j] = false;

            for (int i = 0; i < velicina / 4; i++)
            {
                for (int j = 0; j < 4; j++) for (int k = 0; k < 12; k++) mutacija[j][k] = false;

                for (int j = 0; j < 2; j++)
                {
                    if(konsonanca)
                    Array.Copy(Ton.Evaluacija(staraGeneracija[4 * i + 2 * j], konsonanca) < Ton.Evaluacija(staraGeneracija[4 * i + 2 * j + 1], konsonanca) ? staraGeneracija[4 * i + 2 * j] : staraGeneracija[4 * i + 2 * j + 1], roditelji[j], 12);
                    else
                    Array.Copy(Ton.Evaluacija(staraGeneracija[4 * i + 2 * j], konsonanca) > Ton.Evaluacija(staraGeneracija[4 * i + 2 * j + 1], konsonanca) ? staraGeneracija[4 * i + 2 * j] : staraGeneracija[4 * i + 2 * j + 1], roditelji[j], 12);
                }

                for (int j = 0; j < 2; j++)
                {
                    for (int k = 0; k < 6; k++)
                    {
                        potomci[j][k] = roditelji[1 - j][k];
                    }
                    for (int k = 6; k < 12; k++)
                    {
                        potomci[j][k] = roditelji[j][k];
                    }

                }

                Array.Copy(roditelji[0], potomci[2], 12);
                Array.Copy(roditelji[1], potomci[3], 12);

                for (int j = 0; j < 2; j++) for (int k = 0; k < 12; k++) mutacija[j][k] = generator.Next(0, 100) < nMutacija;


                for (int j = 0; j < 4; j++)
                {
                    for (int k = 0; k < 12; k++) potomci[j][k] ^= mutacija[j][k];
                    //while (potomci[j].Count(x => x) < 3) potomci[j][generator.Next(0, 12)] = true;
                    Array.Copy(potomci[j], novaGeneracija[4 * i + j], 12);

                }




            }

            return novaGeneracija;

        }

        public static bool[][] Evolucija(bool[][] generacija, int brojGeneracija, int velicinaGeneracije, int mutacija, ProgressBar prikaz, bool konsonanca)
        {
            generacija = new bool[velicinaGeneracije][];
            for (int i = 0; i < velicinaGeneracije; i++)
            {
                generacija[i] = new bool[12];
                for (int j = 0; j < 12; j++) generacija[i][j] = generator.Next(0, 2) == 1;
                //while (generacija[i].Count(x => x) < 3) generacija[i][generator.Next(0, 12)] = true;
            }

            for (int i = 0; i < brojGeneracija; i++)
            {
                prikaz.Value = (int)Math.Round((double)i / (double)brojGeneracija * 100.0);
                generacija = NovaGeneracija(generacija, velicinaGeneracije, mutacija, konsonanca);

            }
            return generacija;
        }

        public Form1()
        {
            InitializeComponent();
            generator = new Random();
            izlaz = new bool[1][];
            izlaz[0] = new bool[12];
            //Properties.Resources.a.MakeTransparent(Color.White);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            if (flagCrtaj) e.Graphics.DrawImage(Properties.Resources.viol, new Point(0, 0));
            for (int i = 0; i < 12; i++) if (izlaz[0][i])
                {
                    switch (i)
                    {
                        case 1:
                            e.Graphics.DrawImage(Properties.Resources.cis, new Point(0, 0));
                            goto case 0;
                        case 0:
                            e.Graphics.DrawImage(Properties.Resources.c, new Point(0, 0));
                            break;
                        case 3:
                            e.Graphics.DrawImage(Properties.Resources.dis, new Point(0, 0));
                            goto case 2;
                        case 2:
                            e.Graphics.DrawImage(Properties.Resources.d, new Point(0, 0));
                            break;
                        case 4:
                            e.Graphics.DrawImage(Properties.Resources.e, new Point(0, 0));
                            break;
                        case 6:
                            e.Graphics.DrawImage(Properties.Resources.fis, new Point(0, 0));
                            goto case 5;
                        case 5:
                            e.Graphics.DrawImage(Properties.Resources.f, new Point(0, 0));
                            break;
                        case 8:
                            e.Graphics.DrawImage(Properties.Resources.gis, new Point(0, 0));
                            goto case 7;
                        case 7:
                            e.Graphics.DrawImage(Properties.Resources.g, new Point(0, 0));
                            break;
                        case 10:
                            e.Graphics.DrawImage(Properties.Resources.ais, new Point(0, 0));
                            goto case 9;
                        case 9:
                            e.Graphics.DrawImage(Properties.Resources.a, new Point(0, 0));
                            break;
                        case 11:
                            e.Graphics.DrawImage(Properties.Resources.h, new Point(0, 0));
                            break;

                    }
                }
            flagCrtaj = false;
        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            progressBar1.Enabled = true;
            button2.Enabled = false;
            radioButton1.Enabled = false;
            radioButton2.Enabled = false;
            izlaz = Evolucija(izlaz, (int)(nGen.Value), (int)(perGen.Value), (int)(nMut.Value), progressBar1, radioButton1.Checked);
            if(radioButton1.Checked)
            Array.Sort(izlaz, (t1, t2) => Ton.Evaluacija(t1, true) < Ton.Evaluacija(t2, true) ? -1 : 1);
            else
            Array.Sort(izlaz, (t1, t2) => Ton.Evaluacija(t1, false) < Ton.Evaluacija(t2, false) ? -1 : 1);
            button2.Enabled = true;
            progressBar1.Enabled = false;
            progressBar1.Value = 0;
            flagCrtaj = true;
            radioButton1.Enabled = true;
            radioButton2.Enabled = true;

            Refresh();


        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if(radioButton2.Checked) radioButton1.Checked = false;
        }
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked) radioButton2.Checked = false;
        }
    }
}
