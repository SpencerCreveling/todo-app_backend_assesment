using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MayNghien.Infrastructures.CommonMessage
{
    public static class AuthResponseMessage
    {
        public const string ERR_MSG_UserNotFound = "Login credentials are incorrect";
        public const string ERR_MSG_UserNotConFirmed = "Account has not been activated";
        public const string ERR_MSG_UserExisted = "This email already exists";
        public const string ERR_MSG_EmailIsNullOrEmpty = "Email is required";
        public const string INFO_MSG_UserCreated = "Account created successfully, please wait for admin activation";
        public const string INFO_MSG_UserDeleted = "Account deleted successfully";
        public const string INFO_MSG_UserLogout = "Logged out";
    }
}
