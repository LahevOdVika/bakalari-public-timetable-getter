namespace bakalari_public.Functions;

public class SetBaseUrl
{
    private Base baseThing = Base.Instance();
    
    /// <summary>
    /// Prints a menu for setting base url and saves it into base.
    /// </summary>
    public void SetUrl()
    {
        Uri uriResult;

        while (true)
        {
            Console.WriteLine("Enter base url:");
            var input = Console.ReadLine();

            if (Uri.TryCreate(input, UriKind.Absolute, out uriResult) &&
                (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps))
            {
                Base.SetBaseUrl(input);
                break;
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Invalid URL!");
            Console.ResetColor();
        }
    }
}