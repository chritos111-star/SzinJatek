using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SzinJatek
{
    public partial class Form1 : Form
    {
        private static Random rnd = new Random();

        int szamlalo = 0;
        private int maradekIdo = 10;
        
        public Form1()
        {
            InitializeComponent();
            talalat.Minimum = 0;
            talalat.Maximum = 5;
            talalat.Value = 0;

            maradekIdo = 10;
            

            label1.Text = maradekIdo.ToString();
            időzitő.Interval = 1000;
            SzinTimer.Interval = 2000;
            UjSzin();

            időzitő.Start();
            SzinTimer.Start();

        }

        private static Color SzinGeneralas()
        {
            return Color.FromArgb(
                
                rnd.Next(0, 256),
                rnd.Next(0, 256),
                rnd.Next(0, 256)
                );
            
            
            
        }
        private void UjSzin()
        {
            Color[] szinek =
            {
        SzinGeneralas(),
        SzinGeneralas(),
        SzinGeneralas()
    };

            button2.BackColor = szinek[0];
            button3.BackColor = szinek[1];
            button4.BackColor = szinek[2];

            panel1.BackColor = szinek[rnd.Next(3)];
        }
        

        private void button2_Click(object sender, EventArgs e)
        {
            if (!(sender is Button))
                return;

            if (((Button)sender).BackColor == panel1.BackColor)
            {
                talalat.Value++;
                SzinTimer.Stop();
                UjSzin();
                SzinTimer.Start();
            }
            else
            {
                if (talalat.Value > talalat.Minimum)
                    talalat.Value--;
            }

            if (talalat.Value == talalat.Maximum)
            {
                időzitő.Stop();
                SzinTimer.Stop();
                MessageBox.Show("Nyertél!");
                                
                return;
            }

            
        }

        private void időzitő_Tick(object sender, EventArgs e)
        {

            maradekIdo--;

            label1.Text = maradekIdo.ToString();

            if (maradekIdo <= 0)
            {
                időzitő.Stop();
                SzinTimer.Stop();

                MessageBox.Show("Lejárt az idő! Vesztettél.");
            }
        }

        private void SzinTimer_Tick(object sender, EventArgs e)
        {
                       
            UjSzin();
        }

    }
}
