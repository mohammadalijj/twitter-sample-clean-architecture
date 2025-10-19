public class EmailTemplate
{
    public string Title { get; }
    public string Body { get; }
    public string Destination { get; }

    public EmailTemplate(string title, string body, string destination)
    {
        Title = title;
        Body = body;
        Destination = destination;
    }
}