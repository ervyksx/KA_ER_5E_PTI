using System.Collections.ObjectModel;

namespace NotatkiMobilne
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<string> Notes { get; set; }

        public MainPage()
        {
            InitializeComponent();

            Notes = new ObservableCollection<string>
            {
                "Kupić mleko i chleb",
                "Wymiana oleju w samochodzie",
                "Projekt z MAUI na uczelnię"
            };

            NotesListView.ItemsSource = Notes;
        }

        private void OnAddButtonClicked(object sender, EventArgs e)
        {
            string newNote = NoteEntry.Text?.Trim();

            if (!string.IsNullOrEmpty(newNote))
            {
                Notes.Add(newNote);
                NoteEntry.Text = string.Empty;
            }
        }
    }
}