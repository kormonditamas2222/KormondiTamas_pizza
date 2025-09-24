using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace feladatsor
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            List<string> tesztak = ["vékony", "normál", "vastag"];
            lb_teszta.ItemsSource = tesztak;
            List<string> meretek = ["24 cm", "32 cm", "50 cm"];
            cmb_meret.ItemsSource = meretek;
        }

        private void btn_rendeles_Click(object sender, RoutedEventArgs e)
        {
            string teszta = "";
            if (lb_teszta.SelectedItem == null)
            {
                teszta = "Nincs kiválasztott vastagság";
            }
            else
            {
                teszta = lb_teszta.SelectedItem.ToString() ?? "üres elem";
            }
            string meret = "";
            if (cmb_meret.SelectedItem == null)
            {
                meret = "Nincs kiválasztott elem";
            }
            else
            {
                meret = cmb_meret.SelectedItem.ToString() ?? "üres elem";
            }
                string feltet = "";
            if (cb_sajt.IsChecked == true)
            {
                feltet += "Sajt ";
            }
            if (cb_kukorica.IsChecked == true)
            {
                feltet += "Kukorica ";
            }
            if (cb_sonka.IsChecked == true)
            {
                feltet += "Sonka ";
            }
            if (cb_szalami.IsChecked == true)
            {
                feltet += "Szalámi ";
            }
            if (cb_gomba.IsChecked == true)
            {
                feltet += "Gomba ";
            }
            if (cb_lilahagyma.IsChecked == true)
            {
                feltet += "Lilahagyma ";
            }
            if (cb_tojas.IsChecked == true)
            {
                feltet += "Tojás ";
            }
            if (string.IsNullOrEmpty(feltet))
            {
                feltet = "Nincs kiválasztott feltét";
            }
            string atvetel = "";
            if (rb_hazhoz.IsChecked == true)
            {
                atvetel = "Házhozszállítás";
            }
            else if (rb_szemelyes.IsChecked == true)
            {
                atvetel = "Személyes átvétel";
            }
            else
            {
                atvetel = "Nincs kiválasztott átvételi mód";
            }
            txt_eredmeny.Text = $"Rendelés: {teszta} tészta, {meret}, feltétek: {feltet}, átvétel módja: {atvetel}";
        }
    }
}