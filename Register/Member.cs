
namespace Register
{
    internal class Member : User
    {
        public Member(string userName, string fullName, string email, string password) : base(userName, fullName, email, password)
        {
        }

        public override string Register()
        {
            return $"Tebrikler {Username} adi ile qeydiyyatdan kecdiniz" ;
        }
    }
}
