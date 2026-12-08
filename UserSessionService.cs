public class UserSessionService
{
    public User? CurrentUser {get; private set;}
    public bool IsLoggedIn => CurrentUser != null;
    private event Action? OnChange;

    public void RegisterUser(string name, string email)
    {
        CurrentUser = new User
        {
            Name = name,
            Email = email
        };
        NotifyStateChanged();
    }

    public void LogOut()
    {
        CurrentUser = null;
        NotifyStateChanged();
    }

    private void NotifyStateChanged()
    {
        OnChange?.Invoke();
    }
}