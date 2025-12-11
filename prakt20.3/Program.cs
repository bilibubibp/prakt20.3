using System;
using System.Collections.Generic;

public class LoginAlreadyExistsException : Exception
{
    public string Login { get; }

    public LoginAlreadyExistsException(string login)
        : base($"Логин {login} уже занят!")
    {
        Login = login;
    }
}

public class WeakPasswordException : Exception
{
    public WeakPasswordException()
        : base("Слабый пароль! Минимум 6 символов")
    {
    }
}

public class UserService
{
    private HashSet<string> registeredLogins = new HashSet<string>();

    public void Register(string login, string password)
    {
        if (password.Length < 6)
        {
            throw new WeakPasswordException();
        }

        if (registeredLogins.Contains(login))
        {
            throw new LoginAlreadyExistsException(login);
        }

        registeredLogins.Add(login);
        Console.WriteLine($"Успешная регистрация: {login}");
    }
}