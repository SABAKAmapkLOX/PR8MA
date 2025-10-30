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

        private async void btAddPhoto_Clicked(object sender, EventArgs e)
        {
            var option = new PickOptions
            {
                PickerTitle = "Выбор фота",
                FileTypes = FilePickerFileType.Images
            };
            var result = await FilePicker.PickAsync(option);
            icImage.ImageSource = ImageSource.FromFile(result.FullPath);
        }

        StreamWriter _writer;

        private void btAddTxtItem_Clicked(object sender, EventArgs e)
        {
            _writer = new StreamWriter("InfoStudent.txt");
            _writer.WriteLine(fio.Text);
            _writer.WriteLine(name.Text);
            _writer.WriteLine(lastName.Text);
            _writer.WriteLine(dateBirth.Date);

            _writer.WriteLine(switchCellStarui.On);
            _writer.WriteLine(switchCellObjaga.On);

            _writer.WriteLine(pickerSex.SelectedItem);
            _writer.WriteLine(enOne.Text);
            _writer.Close();
        }

        private void ContentPage_Loaded(object sender, EventArgs e)
        {
            if (File.Exists("InfoStudent.txt") == true)
            {
                StreamReader outFile = new StreamReader("InfoStudent.txt");
                fio.Text = outFile.ReadLine();
                name.Text = outFile.ReadLine();
                lastName.Text = outFile.ReadLine();
                dateBirth.Date = Convert.ToDateTime(outFile.ReadLine());

                bool boolOutIndex = false;

                if (outFile.ReadLine() == "true") switchCellStarui.On = true;
                if (outFile.ReadLine() == "true") switchCellObjaga.On = true;
                boolOutIndex = outFile.ReadLine() == "Мужской";
                if (boolOutIndex == true) pickerSex.SelectedItem = "Мужской";
                else pickerSex.SelectedItem = "Женский";

                enOne.Text = outFile.ReadLine();
            }
        }
    }
}
