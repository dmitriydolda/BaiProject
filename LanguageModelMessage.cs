namespace BaiProject;

public record LanguageModelMessage(string Model, List<Message> Messages, bool Stream = true)
{
    public void addMessage(Message message)
    {
        Messages.Add(message);
    }
}

public record LanguageModelImageAnalyzerMessage(string Model, List<Messages> Input)
{
}

public record Message(Role Role, string Content)
{
}

public record Messages(Role Role, List<Content> Content)
{
}

public record Content(string type, string text)
{
}

public enum Role
{
    Assistant,
    User
}

public enum Type
{
    Text,
    ImageUrl
}