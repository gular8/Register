
namespace Register
{
    public class RegistrationManager
    {
        private Member[] _members;

        public RegistrationManager()
        {
            _members = new Member[0];
        }

        public bool IsUsernameTaken(string username)
        {
            foreach (Member member in _members)
            {
                if (member.Username == username)
                {
                    return true;
                }
            }

            return false;
        }

        private void AddMember(Member member)
        {
            Array.Resize(ref _members, _members.Length + 1);

            _members[_members.Length - 1] = member;
        }

        public void RegisterMember(Member member)
        {
            if (IsUsernameTaken(member.Username))
            {
                Console.WriteLine("Bu username artiq istifade olunub!");
                return;
            }

            AddMember(member);

            Console.WriteLine(member.Register());
        }

        public void DisplayAllMembers()
        {
            if (_members.Length == 0)
            {
                Console.WriteLine("Qeydiyyatdan kecmis istifadeci yoxdur.");
                return;
            }

            foreach (Member member in _members)
            {
                Console.WriteLine(member.DisplayInfo());
                Console.WriteLine("----------------------");
            }
        }
    }
}
