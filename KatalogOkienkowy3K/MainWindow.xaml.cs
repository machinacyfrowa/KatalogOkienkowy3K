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

namespace KatalogOkienkowy3K
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Produkt> produkty;
        public MainWindow()
        {
            InitializeComponent();

            //stwórz listę kilku produktów - części komputerowych
            //zamiast List<Produkt> produkty = new List<Produkt>
            //używamy pola klasy MainWindow, żeby można było z tej listy korzystać w
            //innych metodach klasy MainWindow
            produkty = new List<Produkt>
            {
                new Produkt("Procesor Intel Core i9", 1500.00, "Procesory", 10),
                new Produkt("Karta graficzna NVIDIA GeForce RTX 3080", 4000.00, "Karty graficzne", 5),
                new Produkt("Płyta główna ASUS ROG Strix Z590-E", 1200.00, "Płyty główne", 8),
                new Produkt("Pamięć RAM Corsair Vengeance LPX 16GB", 400.00, "Pamięci RAM", 20),
                new Produkt("Dysk SSD Samsung 970 EVO Plus 1TB", 600.00, "Dyski SSD", 15)
            };

            //EtykietaLiczbaProduktow.Text = produkty.Count.ToString();
            //EtykietaWartoscMagazynu.Text = $"{Produkt.ObliczWartoscMagazynu(produkty):f2} zł";
            //przeniesione do AktualizujStatystyki() żeby można było z niej korzystać w
            //innych metodach klasy MainWindow
            AktualizujStatystyki();
        }
        private void AktualizujStatystyki()
        {
            EtykietaLiczbaProduktow.Text = produkty.Count.ToString();
            EtykietaWartoscMagazynu.Text = $"{Produkt.ObliczWartoscMagazynu(produkty):f2} zł";
            PrzyciskUsun.IsEnabled = produkty.Count > 0; // Włącza lub wyłącza przycisk "Usuń produkt" w zależności od liczby produktów
        }
        private void ZamknijOkno(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void UsunProdukt(object sender, RoutedEventArgs e)
        {
            //ZAD1. jeżeli nie ma czego usuwac to wyświetl komunikat w postaci okna modalnego
            // z messageboximage.information i return z metody
            if(produkty.Count == 0)
            {
                MessageBox.Show("Brak produktów do usunięcia.", "Informacja", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (produkty.Count > 0)
            {
                //ZAD2. wyswietl nazwe produktu w oknie modalnym z zapytaniem czy na pewno usunąć produkt
                MessageBoxResult result = MessageBox.Show($"Czy na pewno chcesz usunąć produkt '{produkty[produkty.Count - 1].Nazwa}'?",
                                                          "Usuwanie produktu",
                                                          MessageBoxButton.YesNo,
                                                          MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    produkty.RemoveAt(produkty.Count - 1); // Usuwa ostatni produkt z listy
                    AktualizujStatystyki(); // Aktualizuje statystyki po usunięciu produktu
                }
            }
            //ZAD3. przy pustej liście wyłącz przycisk "Usuń produkt" (przycisk UsunProdukt) -
            //w tym celu ustaw właściwość IsEnabled na false
            if (produkty.Count == 0)
            {
                PrzyciskUsun.IsEnabled = false; // Wyłącza przycisk "Usuń produkt"
            }
        }

        private void ZamykanieOkna(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // to tylko wyświetli okienko ale nie zrobi nic z informacją zwrotną
            //MessageBox.Show("Zamknąć katalog?", "Zamykanie", MessageBoxButton.YesNo, MessageBoxImage.Question);
            //to samo ale odbieramy wynik
            MessageBoxResult result = MessageBox.Show("Zamknąć katalog?",
                                                    "Zamykanie",
                                                    MessageBoxButton.YesNo,
                                                    MessageBoxImage.Question);
            //jeśli kliknięto "Nie" to anulujemy zamykanie okna
            if (result == MessageBoxResult.No)
            {
                e.Cancel = true; //zdarzenie zamykania okna zostaje anulowane
            }
        }

        private void NowyProduktZmianaKategorii(object sender, SelectionChangedEventArgs e)
        {
            //ponieważ combobox zawiera obiekty typu ComboBoxItem,
            //a nie stringi, to trzeba pobrać właściwość Content z wybranego elementu
            //jeżeli w combobox nic nie wybrano to SelectedItem będzie null, więc trzeba to sprawdzić
            if (ComboBoxKategoriaProduktu.SelectedItem is ComboBoxItem wybranaPozycja)
            {
                string wybranaKategoria = wybranaPozycja.Content.ToString() ?? "Bez kategorii";
                EtykietaPodglad.Text= $"Wybrano kategorię: {wybranaKategoria}";
            }
        }
    }
}