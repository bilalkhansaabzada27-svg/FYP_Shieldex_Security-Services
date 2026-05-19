using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo.Model
{
    public class SystemMessagesWithName
    {
        public int CreatedByUserId { get; set; }
        public int Guards_ID { get; set; }
        public string AlertMessage { get; set; }
        public string FirstName { get; set; }
        public string GuardName { get; set; }
        public string AvatarClass { get; set; }
        public string UserName { get; set; }
        public long Clients_ID { get; set; }
        public void SetAvatarClass()
        {
            if (string.IsNullOrEmpty(UserName))
            {
                AvatarClass = "unique-avatar-default";
                return;
            }

            char firstLetter = char.ToUpper(UserName[0]);
            AvatarClass = GetAvatarClass(firstLetter);
        }

        private string GetAvatarClass(char firstLetter)
        {
            var avatarClasses = new Dictionary<char, string>
            {
                { 'A', "unique-avatar-a" },
                { 'B', "unique-avatar-b" },
                { 'C', "unique-avatar-c" },
                { 'D', "unique-avatar-d" },
                { 'E', "unique-avatar-e" },
                { 'F', "unique-avatar-f" },
                { 'G', "unique-avatar-g" },
                { 'H', "unique-avatar-h" },
                { 'I', "unique-avatar-i" },
                { 'J', "unique-avatar-j" },
                { 'K', "unique-avatar-k" },
                { 'L', "unique-avatar-l" },
                { 'M', "unique-avatar-m" },
                { 'N', "unique-avatar-n" },
                { 'O', "unique-avatar-o" },
                { 'P', "unique-avatar-p" },
                { 'Q', "unique-avatar-q" },
                { 'R', "unique-avatar-r" },
                { 'S', "unique-avatar-s" },
                { 'T', "unique-avatar-t" },
                { 'U', "unique-avatar-u" },
                { 'V', "unique-avatar-v" },
                { 'W', "unique-avatar-w" },
                { 'X', "unique-avatar-x" },
                { 'Y', "unique-avatar-y" },
                { 'Z', "unique-avatar-z" },
            };

            return avatarClasses.ContainsKey(firstLetter) ? avatarClasses[firstLetter] : "unique-avatar-default";
        }
    }
}
