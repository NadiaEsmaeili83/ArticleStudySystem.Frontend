using Wisej.Web;

namespace ArticleStudySystem.Frontend;

/// <summary>Wisej session startup. Called by Default.json for each browser session.</summary>
public static class App
{
    public static void Main()
    {
        Application.MainPage = new MainPage();
    }
}
