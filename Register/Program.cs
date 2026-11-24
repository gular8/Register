
using Register;

RegistrationManager manager = new RegistrationManager();

Console.Write("FullName daxil edin: ");
string fullname = Console.ReadLine();

while (string.IsNullOrEmpty(fullname))
{
    Console.WriteLine("FullName bos ola bilmez!");
    Console.Write("FullName-i yeniden daxil edin: ");
    fullname = Console.ReadLine();
}


Console.Write("Email daxil edin: ");
string email = Console.ReadLine();

while (string.IsNullOrEmpty(email))
{
    Console.WriteLine("Email bos ola bilmez!");
    Console.Write("Email-i yeniden daxil edin: ");
    email = Console.ReadLine();
}


Console.Write("Username daxil edin: ");
string username = Console.ReadLine();

while (string.IsNullOrEmpty(username) || manager.IsUsernameTaken(username))
{
    Console.WriteLine("Username yanlisdir ve ya artiq istifade olunub!");
    Console.Write("Username-i yeniden daxil edin: ");
    username = Console.ReadLine();
}


Console.Write("Password daxil edin: ");
string password = Console.ReadLine();

while (string.IsNullOrEmpty(password))
{
    Console.WriteLine("Password bos ola bilmez!");
    Console.Write("Password-u yeniden daxil edin: ");
    password = Console.ReadLine();
}



Member member = new Member(username, fullname, email, password);
manager.RegisterMember(member);

Console.WriteLine("\nAll Members:");

manager.DisplayAllMembers();
