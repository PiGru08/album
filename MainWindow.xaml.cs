using System.IO;
using System.Net;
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

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Utwor> utwory{ get; set; } = new List<Utwor>();
        public int liczba { get; set; } = 0;
        public MainWindow()
        {
            InitializeComponent();
            String[] linieZpliku = File.ReadAllLines("Data.txt");
       
            for (int i = 0; i < linieZpliku.Length; i+=6)
            {
                string wykonawca = linieZpliku[i];
                string tytul = linieZpliku[i + 1];
                int liczbaUtowrow = int.Parse(linieZpliku[i + 2]);
                int rok = int.Parse(linieZpliku[i + 3]);
               int liczbaPobarn = int.Parse(linieZpliku[i + 4]);

                utwory.Add(new Utwor(tytul, wykonawca, liczbaUtowrow, rok,liczbaPobarn));
            }
        }
       
       
        private void wypiszAlbum(int i)
        {
            TextBlock_nazwaWyonawcy.Text = utwory[i].nazwaWykonwacy;
            TextBlock_TutulAlbumu.Text = utwory[i].tytyl;
            TextBlock_LiczbaUtworow.Text = utwory[i].liczbaUtowrow.ToString();
            TextBloc_rokWydania.Text = utwory[i].rokWydania.ToString();
            TextBlock_liczbaPobran.Text = utwory[i].liczbaPobarn.ToString();
        }
        private void Button_Click_lewo(object sender, RoutedEventArgs e)
        {
            liczba--;
            if (liczba <= 0)
            {
                liczba = utwory.Count - 1;
                wypiszAlbum(liczba);
            }
            wypiszAlbum(liczba);
        }

        private void Button_Click_pobierz(object sender, RoutedEventArgs e)
        {
            utwory[liczba].liczbaPobarn++;
            wypiszAlbum(liczba);

        }

        private void Button_Click_prawo(object sender, RoutedEventArgs e)
        {
            liczba++;
            if (liczba >= utwory.Count)
            {
                liczba = 0;
                wypiszAlbum(liczba);
            }
            wypiszAlbum(liczba);
        }
    }
}