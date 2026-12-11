using System;
using System.Windows;

namespace BookStore;

public partial class MainWindow : Window
{
    // эти аккаунты нужны для проверки обеих ролей
    private readonly User[] _users =
    {
        new Client("Иван", new Account("client", "1234")),
        new Employee("Анна", new Account("employee", "1234"),
                     new Department("Отдел продаж"))
    };

    // обе роли видят один и тот же набор книг
    private readonly Book[] _books =
    {
        new Book("Капитанская дочка", "А. С. Пушкин", 350m),
        new Book("Ревизор", "Н. В. Гоголь", 290m),
        new Book("Мастер и Маргарита", "М. А. Булгаков", 590m)
    };

    public MainWindow()
    {
        InitializeComponent();
        LoginBox.Focus();
    }

    private void Login_Click(object sender, RoutedEventArgs e)
    {
        string login = LoginBox.Text.Trim();
        string password = PasswordInput.Password;

        // ищем аккаунт по логину и паролю
        User? currentUser = Array.Find(_users, user =>
            user.Account.Matches(login, password));

        if (currentUser == null)
        {
            LoginError.Text = "Неверный логин или пароль.";
            return;
        }

        PasswordInput.Clear();
        LoginError.Text = "";
        LoginPanel.Visibility = Visibility.Collapsed;
        CatalogPanel.Visibility = Visibility.Visible;

        // сотрудник видит таблицу, а клиент видит список
        if (currentUser is Employee employee)
        {
            UserInfo.Text =
                $"Сотрудник: {employee.Name} ({employee.Department.Name})";
            EmployeeBooks.ItemsSource = _books;
            EmployeeBooks.Visibility = Visibility.Visible;
            ClientBooks.Visibility = Visibility.Collapsed;
        }
        else
        {
            UserInfo.Text = $"Клиент: {currentUser.Name}";
            ClientBooks.ItemsSource = _books;
            ClientBooks.Visibility = Visibility.Visible;
            EmployeeBooks.Visibility = Visibility.Collapsed;
        }
    }

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        // очищаем форму и возвращаемся ко входу
        ClientBooks.ItemsSource = null;
        EmployeeBooks.ItemsSource = null;
        CatalogPanel.Visibility = Visibility.Collapsed;
        LoginPanel.Visibility = Visibility.Visible;
        LoginBox.Clear();
        PasswordInput.Clear();
        LoginBox.Focus();
    }
}
