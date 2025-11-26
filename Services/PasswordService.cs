using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class PasswordService : IPasswordService
    {
        public PassWord GetStrengthByPassword(PassWord password)
        {

            var result = Zxcvbn.Core.EvaluatePassword(password.Password);
            password.Strength = result.Score;
            return password;
        }
    }
}
