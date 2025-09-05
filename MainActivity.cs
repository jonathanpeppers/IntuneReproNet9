namespace IntuneRepro;

[Activity(Label = "@string/app_name", MainLauncher = true)]
public class MainActivity : Activity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        var inflater = Android.Views.LayoutInflater.From(this);
        Console.WriteLine($"Inflater is null: {inflater is null}");
        Console.WriteLine($"Inflater: {inflater}");

        // Set our view from the "main" layout resource
        SetContentView(Resource.Layout.activity_main);
    }
}