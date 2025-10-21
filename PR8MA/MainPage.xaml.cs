namespace PR8MA
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            icImage.ImageSource = new Uri("https://doodoo.ru/smiles/flower/fl131.gif");
        }

        //List<int> phone = new List<int>();

        private void addPhone_Clicked(object sender, EventArgs e)
        {
            // Добавляем телефоны в секцию Телефоны
            EntryCell p = new EntryCell();
            p.Placeholder = "Введите телефон";
            p.Keyboard = Keyboard.Numeric;
            phone.Add(p);
        }

        private void dateBirth_DateSelected(object sender, DateChangedEventArgs e)
        {
            // Рассчитываем возраст
            int ag = DateTime.Now.Year - dateBirth.Date.Year;
            if (DateTime.Now.Month < dateBirth.Date.Month ||
                (DateTime.Now.Month == dateBirth.Date.Month &&
                 DateTime.Now.Day < dateBirth.Date.Day))
                ag--;
            age.Text = "Возраст - " + ag.ToString();
        }
    }
}
