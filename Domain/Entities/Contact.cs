using Domain.Primitives;

namespace Domain.Entities;
public class Contact : Entity
{
    public Contact(string title,
        string email,
        string text)
    {
        Title = title;
        Email = email;
        Text = text;
    }

    public string Title { get; private set; }
    public string Email { get; private set; }
    public string Text { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public static Contact Create(string title,
        string email,
        string text)
    {
        var contact = new Contact(title,
            email,
            text);
        return contact;
    }

    //it don't has update or delete
}
