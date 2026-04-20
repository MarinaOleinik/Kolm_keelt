namespace Kolm_keelt
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            var savedLanguage = Preferences.Get("AppLanguage", "en");
            Services.LanguageService.ChangeLanguage(savedLanguage);
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}