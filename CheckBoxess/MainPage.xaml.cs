namespace CheckBoxess
{
    public partial class MainPage : ContentPage
    {
       public  List<CheckBox> checkBoxes = new List<CheckBox>();

        public MainPage()
        {
            InitializeComponent();
        }

        private void btAddNewTask_Clicked(object sender, EventArgs e)
        {
            string textTask = inNewTask.Text;

            if (string.IsNullOrWhiteSpace(textTask)) return;

            Label lbTask = new Label
            {
                Text = textTask,
                FontSize = 16,
                VerticalOptions = LayoutOptions.Center
            };

            CheckBox checkboxTask = new CheckBox();

            checkboxTask.CheckedChanged += (s, args) =>
            {
                if (args.Value)
                {
                    lbTask.TextDecorations = TextDecorations.Strikethrough;
                    lbTask.TextColor = Colors.Gray;
                }

                else
                {
                    lbTask.TextDecorations = TextDecorations.None;
                    lbTask.TextColor = Colors.White;
                }

                UpdateCounter();
            };

            HorizontalStackLayout lineTask = new HorizontalStackLayout
            {
                Spacing = 10
            };

            lineTask.Children.Add(checkboxTask);
            lineTask.Children.Add(lbTask);

            TaskListStack.Children.Add(lineTask);
            checkBoxes.Add(checkboxTask);

            inNewTask.Text = string.Empty;

            UpdateCounter();
        }

        private void UpdateCounter()
        {
            int total = checkBoxes.Count;
            int completed = checkBoxes.Count(cb => cb.IsChecked);

            lbCounter.Text = $"{completed} of {total} completed tasks!";
        }

        private void btClearAll_Clicked(object sender, EventArgs e)
        {
            TaskListStack.Children.Clear();
            
            checkBoxes.Clear();

            UpdateCounter();
        }
    }
}