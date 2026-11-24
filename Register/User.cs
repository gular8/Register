
namespace Register
{
    public abstract class User
    {
        private string _password;
        private string _fullname;
        private string _email;
        private string _username;

        public string Username
        {
            get
            {
                return _username;
            }
            set
            {
                ValidateUsername(value);
            }
        }

        public string FullName
        {
            get
            {
                return _fullname;
            }
            set
            {
                ValidateFullname(value);
            }
        }

        public string Email
        {
            get
            {
                return _email;
            }
            set
            {
                ValidateEmail(value);
            }
        }

        public string Password
        {
            get
            {
                return _password;
            }
            set
            {
                ValidatePassword(value);
            }
        }

        protected User(string userName, string fullName, string email, string password)
        {
            Username = userName;
            FullName = fullName;
            Email = email;
            Password = password;
        }

        public bool ValidatePassword(string value)
        {
            if (!string.IsNullOrWhiteSpace(value) && value.Length >= 6 && value.Any(char.IsUpper) && value.Any(c => "@!#%$".Contains(c)))
            {
                _password = value;
                return true;
            }
            else
            {
                Console.WriteLine("Parolu duzgun daxil edin");
                return false;
            }
        }

        public bool ValidateFullname(string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                string[] nameSurname = value.Split(' ');

                if (nameSurname.Length == 2 && nameSurname.All(name => char.IsUpper(name[0])))
                {
                    _fullname = value;
                    Console.WriteLine("FullName ugurla teyin edildi!");
                    return true;
                }
                else
                {
                    Console.WriteLine("Ad ve soyadi duzgun daxil edin!");
                    return false;
                }
            }
            else
            {
                Console.WriteLine("Ad soyad daxil edin...");
                return false;
            }
        }

        public bool ValidateEmail(string value)
        {
            if (!string.IsNullOrWhiteSpace(value) && value.Contains("@") && value.EndsWith(".com") && value.Length >= 6)
            {
                _email = value.ToLower();
                return true;
            }
            else
            {
                Console.WriteLine("Email-i duzgun daxil edin...");
                return false;
            }
        }

        public bool ValidateUsername(string value)
        {
            if (!string.IsNullOrWhiteSpace(value) && value.Length >= 5 && !value.Any(char.IsUpper))
            {
                _username = value.ToLower();
                return true;
            }
            else
            {
                Console.WriteLine("Duzgun username daxil edin...");
                return false;
            }
        }

        public virtual string DisplayInfo()
        {
            return $"User's full name: {FullName}\nUsername: {Username}\nEmail: {Email}";
        }

        public abstract string Register();
    }
}
