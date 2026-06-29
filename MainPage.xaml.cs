namespace ANALISI4_3196324;

public partial class MainPage : ContentPage
{
    private static readonly Color DarkGreen = Color.FromArgb("#0B2F24");
    private static readonly Color Gold = Color.FromArgb("#D6B45A");
    private static readonly Color FlagBlue = Color.FromArgb("#0047AB");

    public MainPage()
    {
        InitializeComponent();
        Title = "BoxView y bandera";
        BackgroundColor = DarkGreen;

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = new Thickness(28),
                Spacing = 18,
                Children =
                {
                    new Label { Text = "Colores con BoxView", TextColor = Gold, FontSize = 30, FontAttributes = FontAttributes.Bold },
                    new Label { Text = "Cada franja y muestra de color se dibuja usando BoxView.", TextColor = Gold, FontSize = 16 },
                    ColorSamples(),
                    new Label { Text = "Bandera de El Salvador", TextColor = Gold, FontSize = 24, FontAttributes = FontAttributes.Bold, Margin = new Thickness(0, 10, 0, 0) },
                    Flag()
                }
            }
        };
    }

    private static Grid ColorSamples()
    {
        var grid = new Grid
        {
            ColumnSpacing = 12,
            RowSpacing = 10,
            ColumnDefinitions =
            {
                new ColumnDefinition(),
                new ColumnDefinition(),
                new ColumnDefinition()
            }
        };

        AddSample(grid, 0, Color.FromArgb("#0B2F24"), "Verde");
        AddSample(grid, 1, Gold, "Dorado");
        AddSample(grid, 2, FlagBlue, "Azul");
        return grid;
    }

    private static void AddSample(Grid grid, int column, Color color, string label)
    {
        var stack = new VerticalStackLayout { Spacing = 6 };
        stack.Children.Add(new BoxView { Color = color, HeightRequest = 54, CornerRadius = 4 });
        stack.Children.Add(new Label { Text = label, TextColor = Gold, HorizontalTextAlignment = TextAlignment.Center });
        grid.Add(stack, column, 0);
    }

    private static Border Flag()
    {
        var flag = new Grid
        {
            RowDefinitions =
            {
                new RowDefinition { Height = new GridLength(70) },
                new RowDefinition { Height = new GridLength(70) },
                new RowDefinition { Height = new GridLength(70) }
            }
        };
        flag.Add(new BoxView { Color = FlagBlue }, 0, 0);
        flag.Add(new BoxView { Color = Colors.White }, 0, 1);
        flag.Add(new BoxView { Color = FlagBlue }, 0, 2);
        flag.Add(new Label
        {
            Text = "DIOS  UNION  LIBERTAD",
            TextColor = Gold,
            FontAttributes = FontAttributes.Bold,
            HorizontalTextAlignment = TextAlignment.Center,
            VerticalTextAlignment = TextAlignment.Center
        }, 0, 1);

        return new Border
        {
            Stroke = Gold,
            StrokeThickness = 2,
            Content = flag
        };
    }
}
