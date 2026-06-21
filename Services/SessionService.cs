using NurseryPOS.Models;

namespace NurseryPOS.Services;

public class SessionService
{
    public Profile? CurrentUser { get; private set; }

    public bool IsLoggedIn => CurrentUser != null;
    public bool IsAdmin => CurrentUser?.IsAdmin == true;

    public event Action? Changed;

    public void SetUser(Profile profile)
    {
        CurrentUser = profile;
        Changed?.Invoke();
    }

    public void Clear()
    {
        CurrentUser = null;
        Changed?.Invoke();
    }
}
